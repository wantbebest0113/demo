using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话段落/对话树配置 —— 一个人的完整对话内容，引用若干个 DialogueNode 组成树
    /// </summary>
    [CreateAssetMenu(fileName = "New DialogueData", menuName = "Dialogue/DialogueData")]
    public class DialogueData : ScriptableObject
    {
        [Header("基础信息")]
        public int dialogueID;          // 对话唯一标识
        public string dialogueName;     // 对话名称（用于辨识）
        [TextArea(1, 2)]
        public string description;      // 对话描述/备注

        [Header("对话节点")]
        public List<DialogueNode> nodes;    // 该对话的所有节点（ScriptableObject 引用）
        public DialogueNode startNode;      // 对话开始的起始节点
    }
}
