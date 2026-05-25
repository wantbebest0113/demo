using System;
using UnityEngine;

namespace Quest
{
    [Serializable]
    [CreateAssetMenu(fileName = "New QuestData", menuName = "Quest/QuestData")]
    public class QuestData : ScriptableObject
    {
        [Header("基础信息")]
        public int questID;
        public string questName;
        [TextArea] public string description;
        public QuestType questType;

        [Header("任务目标")]
        public TargetType targetType;       // 目标类型（Kill）
        public int targetID;                // 目标ID（怪物/NPC/物品/区域ID）
        public int targetCount;             // 目标数量
        

        [Header("任务奖励")]
        public RewardInfo reward;
    }

    [Serializable]
    public struct RewardInfo
    {
        public int exp;
        public int gold;
        public int[] items;     // 奖励物品ID数组，空表示无道具奖励
    }

    [Serializable]
    public enum QuestType
    {
        Main,       // 主线任务
    }

    [Serializable]
    public enum TargetType
    {
        Kill,       // 击杀指定怪物
    }
}
