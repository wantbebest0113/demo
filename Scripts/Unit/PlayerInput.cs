using UnityEngine;
using Framework_Base;
using Framework_Base.Event;
using _Skill;

namespace _Unit
{
    public class PlayerInput : MonoBehaviour
    {
        void Awake()
        {
            DontDestroyOnLoad(this.gameObject);
        }
        public event System.Action<Vector2> OnMoveInput;//移动输入
        public event System.Action<SkillIndex> OnSkillInput;//技能按键输入
        private void OnEnable()
        {
            EventCenter.Instance.AddEventListener<Vector2>(EventName.OnKey_Move, HandleMove);
            EventCenter.Instance.AddEventListener<SkillIndex>(EventName.OnKey_SkillBase, HadnleSkillInput);
            EventCenter.Instance.AddEventListener<SkillIndex>(EventName.OnKey_SkillQ, HadnleSkillInput);
            
        }

        private void OnDisable()
        {
            EventCenter.Instance.RemoveEventListener<Vector2>(EventName.OnKey_Move, HandleMove);
            EventCenter.Instance.RemoveEventListener<SkillIndex>(EventName.OnKey_SkillBase, HadnleSkillInput);
            EventCenter.Instance.RemoveEventListener<SkillIndex>(EventName.OnKey_SkillQ, HadnleSkillInput);
        }

        private void HandleMove(Vector2 input)
        {
            if (input.sqrMagnitude < 0.01f)
                OnMoveInput?.Invoke(Vector2.zero);
            else
                OnMoveInput?.Invoke(input);
        }
        private void HadnleSkillInput(SkillIndex index)
        {
            OnSkillInput?.Invoke(index);
        }
    }
}
