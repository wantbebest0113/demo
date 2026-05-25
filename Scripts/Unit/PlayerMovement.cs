using UnityEngine;

namespace _Unit
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("组件引用")]
        [SerializeField] private Rigidbody2D rb;

        [Header("移动参数")]
        [SerializeField] private float moveSpeed = 5f;

        // 对外暴露
        public Vector2 Velocity { get; private set; }
        public bool IsMoving => Velocity.sqrMagnitude > 0.01f;

        // 输入缓存
        private Vector2 _moveVector;

        // 外部强制移动开关
        private bool _canMove = true;

        // 状态机引用
        private PlayerStateMachine _stateMachine;

        // 最终能否移动 = 外部开关 && 状态机允许
        private bool CanMoveNow => _canMove && (_stateMachine == null || _stateMachine.CanMove);

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                Debug.LogError("[PlayerMovement] 没有找到 Rigidbody2D");
            }
            else
            {
                rb.freezeRotation = true;
            }

            _stateMachine = GetComponent<PlayerStateMachine>();

            // 尝试从 Unit 属性表读取速度
            var unit = GetComponent<Unit>();
            if (unit != null && unit.CurrentAttribute != null)
            {
                moveSpeed = unit.CurrentAttribute.moveSpeed;
            }
        }

        private void OnEnable()
        {
            var input = GetComponent<PlayerInput>();
            if (input != null)
                input.OnMoveInput += HandleMoveInput;

            if (_stateMachine != null)
            {
                _stateMachine.OnCombatStateChanged += HandleCombatStateChanged;
                _stateMachine.OnLifeStateChanged += HandleLifeStateChanged;
            }
        }

        private void OnDisable()
        {
            var input = GetComponent<PlayerInput>();
            if (input != null)
                input.OnMoveInput -= HandleMoveInput;

            if (_stateMachine != null)
            {
                _stateMachine.OnCombatStateChanged -= HandleCombatStateChanged;
                _stateMachine.OnLifeStateChanged -= HandleLifeStateChanged;
            }
        }

        /// <summary>
        /// 外部调用：强制设置是否允许移动（如释放技能、剧情演出）
        /// </summary>
        public void SetCanMove(bool canMove)
        {
            _canMove = canMove;
            if (!_canMove)
            {
                Stop();
            }
        }

        public bool GetCanMove() => _canMove;

        private void HandleMoveInput(Vector2 direction)
        {
            _moveVector = direction;
        }

        private void FixedUpdate()
        {
            MovementHandle();
        }

        private void MovementHandle()
        {
            if (rb == null) return;

            if (!CanMoveNow)
            {
                rb.velocity = Vector2.zero;
                Velocity = Vector2.zero;
                return;
            }

            Vector2 moveDir = Vector2.zero;
            if (_moveVector.sqrMagnitude > 0.01f)
            {
                moveDir = _moveVector.normalized;
                _stateMachine?.ChangeMoveState(MoveState.Run);
                FlipSprite(moveDir);
            }
            else
            {
                _stateMachine?.ChangeMoveState(MoveState.Idle);
            }

            rb.velocity = moveDir * moveSpeed;
            Velocity = rb.velocity;
        }

        /// <summary>
        /// 当战斗状态变化时，如果进入限制移动的状态，自动停止
        /// </summary>
        private void HandleCombatStateChanged(CombatState newState, CombatState oldState)
        {
            if (_stateMachine != null && !_stateMachine.CanMove)
                Stop();
        }

        /// <summary>
        /// 当生命状态变化时，如果死亡，自动停止
        /// </summary>
        private void HandleLifeStateChanged(LifeState newState, LifeState oldState)
        {
            if (newState == LifeState.Dead)
                Stop();
        }

        private void FlipSprite(Vector2 direction)
        {
            if (direction.x > 0.01f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if (direction.x < -0.01f)
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }

        public void Teleport(Vector2 position)
        {
            rb.position = position;
            Stop();
        }

        public void Dash(Vector2 direction, float distance, float duration)
        {
            // TODO
        }

        public void Stop()
        {
            _moveVector = Vector2.zero;
            if (rb != null)
                rb.velocity = Vector2.zero;
            Velocity = Vector2.zero;
            _stateMachine?.ChangeMoveState(MoveState.Idle);
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (rb != null)
            {
                Debug.DrawRay(transform.position, rb.velocity, Color.red);
            }
        }
#endif
    }
}
