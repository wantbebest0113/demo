using System.Collections;
using System.Collections.Generic;
using Framework_Base;
using Framework_Base.Event;
using UnityEngine;
namespace Quest
{
    /// <summary>
    /// 任务行为：击杀怪物
    /// </summary>
    public class QuestAction_Kill : QuestAction
    {
        public override void Execute(QuestExample quest)
        {
            EventCenter.Instance.AddEventListener<int>(EventName.OnMonsterDead,quest.UpdateProgress);
        }

        public override void Remove(QuestExample quest)
        {
            EventCenter.Instance.RemoveEventListener<int>(EventName.OnMonsterDead, quest.UpdateProgress);
        }
    }
}
