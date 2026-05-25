using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话节点 —— 对话树中的单句对话，可创建为独立的 ScriptableObject 资产复用
    /// </summary>
    [CreateAssetMenu(fileName = "DialogueNode", menuName = "Dialogue/Node")]
    public class DialogueNode : ScriptableObject
    {
        public int nodeID;              // 节点唯一标识（在 DialogueData.nodes 中唯一）
        public string speakerName;      // 说话者名称
        public string speakerSpritePath;  // 说话者头像资源路径（AB路径）
        [TextArea(3, 5)]
        public string text;             // 对话文本内容

        [Header("分支选项")]
        public List<DialogueOption> options;    // 分支选项（ScriptableObject 引用），为空表示线性对话
    }
}
