using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Quest
{
    /// <summary>
    /// 任务行为基类，定义所有任务行为的接口
    /// </summary>
    public abstract class QuestAction : ScriptableObject
    {
        public abstract void Execute(QuestExample quest);
        public abstract void Remove(QuestExample quest);
         
    }
}
