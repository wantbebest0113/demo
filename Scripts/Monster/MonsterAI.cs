using UnityEngine;
using _Unit;
using Effect_Fight;
using Framework_Base;
using Framework_Base.Event;

namespace Monster
{
    public enum MonsterState
    {
        Idle = 0,   // 待机
        Chase = 1,  // 追逐
        Attack = 2, // 攻击
        Dead = 3    // 死亡
    }

    /// <summary>
    /// 怪物 AI 状态机 —— 基于 Unit + CombatEntity + BuffHandler + Collider2D
    /// 移动逻辑：Update 做状态决策与方向计算，FixedUpdate 执行实际位移（支持 Rigidbody2D 或纯 Transform）
    /// 攻击由 Animator Animation Event 调用 OnAttackHit() 触发实际伤害
    /// </summary>
    public class MonsterAI : MonoBehaviour
    {
        [Header("感知")]
        [Tooltip("玩家所在 Layer，用于 OverlapCircle 检测")]
        public LayerMask playerLayer;
        [Tooltip("视野半径：进入此范围开始追逐")]
        public float viewRadius = 8f;
        [Tooltip("攻击范围：进入此范围开始攻击")]
        public float attackRange = 1.5f;
        [Tooltip("放弃追逐距离：玩家超出此距离后回到 Idle")]
        public float chaseStopDistance = 12f;

        [Header("攻击")]
        [Tooltip("攻击伤害配置（ScriptableObject）")]
        public DamageEffectData attackDamageData;
        [Tooltip("两次攻击之间的最小间隔（秒）")]
        public float attackInterval = 1.5f;

        [Header("移动")]
        [Tooltip("移动速度，会覆盖 Unit 属性中的 moveSpeed")]
        public float moveSpeed = 2f;

        [Header("组件引用")]
        [Tooltip("Animator 通常在子物体上，留空则自动 GetComponentInChildren")]
        public Animator animator;

        [Header("事件")]
        [Tooltip("怪物唯一标识，用于 EventCenter.OnMonsterDead 事件分发（任务系统/掉落等可据此判断怪物类型）")]
        public int monsterId = 0;

        // ========== 内部状态 ==========
        private MonsterState _currentState = MonsterState.Idle;
        private Transform _target;
        private float _attackTimer;
        private float _deadTimer;
        private bool _hasDied;

        private Vector2 _moveVelocity; // 每帧由状态机计算，FixedUpdate 执行

        // 组件缓存
        private Unit _unit;
        private CombatEntity _combatEntity;
        private Rigidbody2D _rb2d;

        // Animator 参数哈希
        private static readonly int StateHash = Animator.StringToHash("State");
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

        // ========== 生命周期 ==========

        void Awake()
        {
            _unit = GetComponent<Unit>();
            _combatEntity = GetComponent<CombatEntity>();
            _rb2d = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponentInChildren<Animator>();

            if (_unit == null)
                Debug.LogError($"[{nameof(MonsterAI)}] {gameObject.name} 缺少 Unit 组件，请在同物体上挂载。");
            if (_combatEntity == null)
                Debug.LogError($"[{nameof(MonsterAI)}] {gameObject.name} 缺少 CombatEntity 组件，请在同物体上挂载。");

            // 放弃距离必须大于视野距离，否则会在边界来回抖动
            if (chaseStopDistance < viewRadius)
            {
                Debug.LogWarning($"[{nameof(MonsterAI)}] {gameObject.name} chaseStopDistance({chaseStopDistance}) < viewRadius({viewRadius})，已自动修正。");
                chaseStopDistance = viewRadius + 2f;
            }
        }

        void OnEnable()
        {
            if (_unit != null)
                _unit.OnDied += HandleUnitDied;
        }

        void OnDisable()
        {
            if (_unit != null)
                _unit.OnDied -= HandleUnitDied;
        }

        // ========== 主循环 ==========

        void Update()
        {
            // 死亡检测：Unit.IsDead 触发但尚未进入 Dead 状态时，强制切换
            if (_unit != null && _unit.IsDead && !_hasDied)
            {
                ChangeState(MonsterState.Dead);
                return;
            }

            if (_currentState == MonsterState.Dead)
            {
                UpdateDead();
                return;
            }

            switch (_currentState)
            {
                case MonsterState.Idle:
                    UpdateIdle();
                    break;
                case MonsterState.Chase:
                    UpdateChase();
                    break;
                case MonsterState.Attack:
                    UpdateAttack();
                    break;
            }
        }

        /// <summary>
        /// 物理移动在这里执行，与 Update 中的状态决策分离。
        /// 有 Rigidbody2D 时用 MovePosition，没有时直接改 transform。
        /// </summary>
        void FixedUpdate()
        {
            if (_moveVelocity == Vector2.zero) return;

            if (_rb2d != null)
            {
                _rb2d.MovePosition(_rb2d.position + _moveVelocity * Time.fixedDeltaTime);
            }
            else
            {
                transform.position += (Vector3)(_moveVelocity * Time.fixedDeltaTime);
            }
        }

        // ========== 各状态 Update ==========

        private void UpdateIdle()
        {
            // 已有有效目标且在放弃距离内，直接切 Chase（避免频繁重新搜索）
            if (IsTargetValid() && GetDistanceToTarget() <= chaseStopDistance)
            {
                ChangeState(MonsterState.Chase);
                return;
            }

            FindTargetInView();
            if (_target != null)
                ChangeState(MonsterState.Chase);
        }

        private void UpdateChase()
        {
            if (!IsTargetValid())
            {
                _target = null;
                ChangeState(MonsterState.Idle);
                return;
            }

            float distance = GetDistanceToTarget();

            // 超出放弃距离
            if (distance > chaseStopDistance)
            {
                _target = null;
                ChangeState(MonsterState.Idle);
                return;
            }

            // 进入攻击范围
            if (distance <= attackRange)
            {
                ChangeState(MonsterState.Attack);
                return;
            }

            // 计算移动方向与朝向
            MoveToward(_target.position);
            FaceToward(_target.position);
        }

        private void UpdateAttack()
        {
            if (!IsTargetValid())
            {
                _target = null;
                ChangeState(MonsterState.Idle);
                return;
            }

            float distance = GetDistanceToTarget();

            // 目标跑出攻击范围
            if (distance > attackRange)
            {
                ChangeState(MonsterState.Chase);
                return;
            }

            // 始终面向目标
            FaceToward(_target.position);

            // 攻击冷却
            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                animator?.SetTrigger(AttackTriggerHash);
                _attackTimer = attackInterval;
            }
        }

        private void UpdateDead()
        {
            _deadTimer -= Time.deltaTime;
            if (_deadTimer <= 0f)
            {
                Destroy(gameObject);
            }
        }

        // ========== 状态切换 ==========

        private void ChangeState(MonsterState newState)
        {
            if (_currentState == newState) return;

            OnExitState(_currentState);
            _currentState = newState;
            animator?.SetInteger(StateHash, (int)_currentState);
            OnEnterState(newState);
        }

        private void OnEnterState(MonsterState state)
        {
            switch (state)
            {
                case MonsterState.Idle:
                    _target = null;
                    StopMovement();
                    break;

                case MonsterState.Chase:
                    break;

                case MonsterState.Attack:
                    _attackTimer = 0f; // 进入攻击状态立刻可以打一次
                    StopMovement();
                    break;

                case MonsterState.Dead:
                    _hasDied = true;
                    _target = null;
                    StopMovement();
                    _deadTimer = 2f;
                    DisableCollider();
                    // 触发怪物死亡事件（任务系统、掉落等可监听）
                    EventCenter.Instance.EventTrigger(EventName.OnMonsterDead, monsterId);
                    break;
            }
        }

        private void OnExitState(MonsterState state)
        {
            switch (state)
            {
                case MonsterState.Chase:
                    StopMovement();
                    break;
            }
        }

        private void HandleUnitDied()
        {
            if (!_hasDied)
                ChangeState(MonsterState.Dead);
        }

        // ========== 移动 & 转向 ==========

        /// <summary>
        /// 计算移动速度向量（实际位移在 FixedUpdate 中执行）
        /// </summary>
        private void MoveToward(Vector3 destination)
        {
            Vector3 direction = (destination - transform.position).normalized;
            direction.z = 0f;

            float speed = (_unit?.CurrentAttribute?.moveSpeed ?? 0f) > 0
                ? _unit.CurrentAttribute.moveSpeed
                : moveSpeed;

            if (speed <= 0f)
            {
                _moveVelocity = Vector2.zero;
                return;
            }

            _moveVelocity = (Vector2)direction * speed;
        }

        private void StopMovement()
        {
            _moveVelocity = Vector2.zero;

            // 如果有 Rigidbody2D，顺便清零 velocity，防止惯性漂移
            if (_rb2d != null)
            {
                _rb2d.velocity = Vector2.zero;
                if (_rb2d.bodyType == RigidbodyType2D.Dynamic)
                    _rb2d.angularVelocity = 0f;
            }
        }

        private void FaceToward(Vector3 position)
        {
            float dirX = position.x - transform.position.x;
            if (Mathf.Abs(dirX) < 0.01f) return;

            Vector3 scale = transform.localScale;
            scale.x = dirX > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        // ========== 目标检测 ==========

        private void FindTargetInView()
        {
            Transform found = null;

            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, viewRadius, playerLayer);
            foreach (var col in cols)
            {
                if (col == null) continue;
                var root = col.transform.root;
                var rootUnit = root.GetComponent<Unit>();
                if (rootUnit != null && !rootUnit.IsDead)
                {
                    found = root;
                    break;
                }
            }

            if (found != null)
                _target = found;
        }

        private bool IsTargetValid()
        {
            if (_target == null) return false;
            if (!_target.gameObject.activeInHierarchy) return false;

            var targetUnit = _target.GetComponent<Unit>();
            if (targetUnit != null && targetUnit.IsDead) return false;

            return true;
        }

        private float GetDistanceToTarget()
        {
            if (_target == null) return float.MaxValue;
            return Vector2.Distance(transform.position, _target.position);
        }

        // ========== 动画事件回调 ==========

        /// <summary>
        /// 由攻击动画的 Animation Event 调用：执行实际伤害判定与结算。
        /// </summary>
        public void OnAttackHit()
        {
            if (!IsTargetValid()) return;
            if (_unit != null && _unit.IsDead) return;
            if (attackDamageData == null)
            {
                Debug.LogWarning($"[{nameof(MonsterAI)}] {gameObject.name} 的 attackDamageData 未配置。");
                return;
            }

            // 动画播放期间目标可能已跑开，再次确认范围
            if (GetDistanceToTarget() > attackRange * 1.2f) return;

            var targetUnit = _target.GetComponent<Unit>();
            if (targetUnit == null) return;

            var damageInfo = new DamageInfo
            {
                damageEffectData = attackDamageData,
                attacker = _unit,
                target = targetUnit
            };

            _combatEntity?.DealDamage(targetUnit, damageInfo);
        }

        // ========== 辅助 ==========

        private void DisableCollider()
        {
            var col2d = GetComponent<Collider2D>();
            if (col2d != null) col2d.enabled = false;

            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }

        private void DisableBuffHandler()
        {
            var buffHandler = GetComponent<Buff.BuffHandler>();
            if (buffHandler != null)
                buffHandler.enabled = false;
        }

        // ========== Gizmos ==========

        void OnDrawGizmosSelected()
        {
            // 视野范围（黄色）
            Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            // 攻击范围（红色）
            Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // 放弃追逐范围（灰色）
            Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, chaseStopDistance);

            // 朝向目标的连线
            if (_target != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, _target.position);
            }
        }
    }
}
