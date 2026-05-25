using Quest;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话行为：接取任务 —— 选择/进入节点时调用 QuestManager 接取指定任务
    /// </summary>
    [CreateAssetMenu(fileName = "AcceptQuestAction", menuName = "Dialogue/Action/AcceptQuest")]
    public class AcceptQuestAction : DialogueAction
    {
        public int questID;     // 要接取的任务ID

        public override void Execute()
        {
            QuestData questData = GameDataManager.Instance.GetQuestData(questID);
            QuestManager.Instance.AcceptQuest(questData);
        }
    }
}
