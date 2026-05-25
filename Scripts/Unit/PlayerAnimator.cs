using UnityEngine;
using _Skill;

namespace _Unit
{
    public class PlayerAnimator : MonoBehaviour
    {
        private Animator _animator;
        private static readonly int MovingHash = Animator.StringToHash("Moving");
        private static readonly int SkillHash = Animator.StringToHash("Skill");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int DeadHash = Animator.StringToHash("Dead");

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            // 订阅移动状态变化
            var stateMachine = GetComponent<PlayerStateMachine>();
            if (stateMachine == null)
            {
                Debug.LogError("[PlayerAnimator] 没有找到 PlayerStateMachine");
            }
            else
                stateMachine.OnMoveStateChanged += HandleMoveStateChanged;
            // 订阅技能释放事件
            var skillHandler = GetComponent<SkillHandler>();
            if (skillHandler == null)
            {
                Debug.LogError("[PlayerAnimator] 没有找到 SkillHandler");
            }
            else
                skillHandler.OnSkillCast += HandleSkillCast;
                skillHandler.OnSkillReady += HandleSkillReady; // CD结束后也播放技能动画（如果有）
         }
        

        private void OnDisable()
        {
            var stateMachine = GetComponent<PlayerStateMachine>();
            if (stateMachine != null)
                stateMachine.OnMoveStateChanged -= HandleMoveStateChanged;
        }

        private void Update()
        {
            if (_animator == null) return;
            // TODO: 根据 Velocity 更新 BlendTree 参数
        }

        private void HandleMoveStateChanged(MoveState newState, MoveState oldState)
        {
            // TODO: 根据移动状态切换动画（Idle / Run ）
            if (_animator == null) return;
            _animator.SetInteger(MovingHash, (int)newState);
        }

        private void HandleSkillCast(SkillExample skill)
        {
            if (_animator == null) return;
            _animator.SetTrigger(skill.index==SkillIndex.Base ? "BaseSkillCast" : "QSkillCast");
            Debug.Log($"[PlayerAnimator] HandleSkillCast 被调用，技能: {skill.skillData?.Name} (ID:{skill.skillData?.id})");
            // TODO: 根据 skill.skillData.id 播放对应技能动画
        }
        private void HandleSkillReady(SkillExample skill)
        {
            if (_animator == null) return;
            _animator.SetTrigger(skill.index==SkillIndex.Base ? "BaseSkillReady" : "QSkillReady");
            Debug.Log($"[PlayerAnimator] HandleSkillReady 被调用，技能: {skill.skillData?.Name} (ID:{skill.skillData?.id})");
        }
        public void PlayHitAnimation(DamageInfo info)
        {
            if (_animator == null) return;
            _animator.SetTrigger(HitHash);
        }

        public void PlayDeathAnimation()
        {
            if (_animator == null) return;
            _animator.SetTrigger(DeadHash);
        }

        public AnimatorStateInfo GetCurrentStateInfo(int layerIndex = 0)
        {
            return _animator?.GetCurrentAnimatorStateInfo(layerIndex) ?? default;
        }

        public bool IsInState(string stateName, int layerIndex = 0)
        {
            if (_animator == null) return false;
            return _animator.GetCurrentAnimatorStateInfo(layerIndex).IsName(stateName);
        }
    }
}
