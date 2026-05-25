using System;
using UnityEngine;

namespace Quest
{
    // 任务运行时实例，管理单个任务的接取、进度、完成状态
    [Serializable]
    public class QuestExample
    {
        public QuestData questData;
        public QuestState questState;
        public int currentCount;
        public QuestAction questAction=null; // 任务行为实例，根据QuestData的目标类型生成对应的行为实例

        // 事件
        public event Action OnQuestProgressUpdate;//直接更新UI的事件

        public QuestExample(QuestData data)
        {
            questData = data;
            questState = QuestState.InProgress;
            currentCount = 0;
            //根据目标类型去生成一个
            switch (questData.targetType)
            {
                case TargetType.Kill:
                    questAction = ScriptableObject.CreateInstance<QuestAction_Kill>();
                    break;
                //其他类型的任务监听其他事件
            }
            questAction.Execute(this);
        }
        public void UpdateProgress(int id)
        {
            //这里不管id是否正确，本身就是一个示例且怪物就一个，直接增加进度
            currentCount++;
            if (currentCount >= questData.targetCount)
            {
                currentCount = questData.targetCount;
                questState = QuestState.Completed;
                OnQuestProgressUpdate?.Invoke();
            }
        }
        private void OnDestroy()
        {
            questAction.Remove(this);
        }
        public void Invoke()
        {
            OnQuestProgressUpdate?.Invoke();
        }
    }

    [Serializable]
    public enum QuestState
    {
        InProgress,     // 进行中
        Completed,      // 已完成
        Rewarded        // 已领奖
    }
}
