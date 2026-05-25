using Quest;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话行为：完成任务并领奖 —— 选择/进入节点时调用 QuestManager 发放奖励
    /// </summary>
    [CreateAssetMenu(fileName = "CompleteQuestAction", menuName = "Dialogue/Action/CompleteQuest")]
    public class CompleteQuestAction : DialogueAction
    {
        public int questID;     // 要完成的任务ID

        public override void Execute()
        {
            //这里无需二次检查了吧
            QuestManager.Instance.CompleteQuest(questID);
        }
    }
}
