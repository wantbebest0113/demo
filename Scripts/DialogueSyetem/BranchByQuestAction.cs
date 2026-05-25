using System;
using System.Collections.Generic;
using Framework_Base;
using Quest;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话行为：根据任务状态分支跳转 —— 挂在 Option 的 actions 中，
    /// 选择后检查任务状态，调用 DialogueManager.JumpToNode() 跳转到对应节点
    /// </summary>
    [CreateAssetMenu(fileName = "BranchByQuestAction", menuName = "Dialogue/Action/BranchByQuest")]
    public class BranchByQuestAction : DialogueAction
    {

        public int questID;                     // 要检查的任务ID
        public int defaultNodeID;                // 默认跳转节点ID（未接取）
        public int inProgressNodeID;             // 任务进行中跳转节点ID
        public int completedNodeID;              // 任务完成跳转节点ID
        public int rewardedNodeID;               // 任务已领奖跳转节点ID
        public override void Execute()
        {
            //检查该任务的状态,这里的实施状态有点问题，其实应该是在DialogueData、node中做一个状态跳转的一个枚举或者表示
            QuestExample questExample = QuestManager.Instance.GetQuestByID(questID);
            if(questExample==null)
            {
                DialogueManager.Instance.JumpToNode(defaultNodeID); //如果没有这个任务（未接取），
                
            }
            else if(questExample.questState==QuestState.InProgress)
            {
                //跳转到任务进行中分支
                DialogueManager.Instance.JumpToNode(inProgressNodeID);
            }
            else if(questExample.questState==QuestState.Completed)
            {
                //跳转到任务完成分支
                DialogueManager.Instance.JumpToNode(completedNodeID);
            }
            else if(questExample.questState==QuestState.Rewarded)
            {
                //跳转到任务失败分支
                DialogueManager.Instance.JumpToNode(rewardedNodeID);
            }
        }
    }
}
