using System;
using System.Collections;
using System.Collections.Generic;
using _Skill;
using Framework_Base.Event;
using Framework_Base.UI;
using Quest;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Framework_Base.Input
{
    //输入管理模块，负责处理玩家的输入
    public class InputManager : SingletonBase<InputManager>
    {
        private InputManager(){}
        [SerializeField] private bool CanInput = true; // 是否允许输入（例如在对话、UI界面等场景中可能需要禁用输入）
        private void OnMove(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger<Vector2>(EventName.OnKey_Move, value.Get<Vector2>());
        }
        private void OnAttack(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger(EventName.OnKey_Attack);
        }
        private void OnSkillBase(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger(EventName.OnKey_SkillBase,SkillIndex.Base);
        }
        private void OnSkillQ(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger(EventName.OnKey_SkillQ,SkillIndex.Q);
        }
         private void OnQuest(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger(EventName.OnKey_Quest);
        }
        private void OnF(InputValue value)
        {
            if(CanInput)EventCenter.Instance.EventTrigger(EventName.OnKey_F);
        }
        private void OnTab(InputValue value)
        {
            if(CanInput)
            {
                if(UIManager.Instance.GetPanel<QuestPanel>() != null)
                {
                    UIManager.Instance.HidePanel<QuestPanel>();
                }
                else
                {
                    UIManager.Instance.ShowPanel<QuestPanel>(UI_Layer.Two);
                }
                
            }
        }
        private void OnBag(InputValue value)
        {
            if(CanInput)
            {
                if(UIManager.Instance.GetPanel<BagPanel>() != null)
                {
                    UIManager.Instance.HidePanel<BagPanel>();
                }
                else
                {
                    UIManager.Instance.ShowPanel<BagPanel>(UI_Layer.Two);
                }
                
            }
        }
    }
}   
