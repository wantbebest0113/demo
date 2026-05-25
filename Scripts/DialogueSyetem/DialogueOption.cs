using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话选项 —— 分支对话中玩家可选择的一项，可创建为独立的 ScriptableObject 资产复用
    /// </summary>
    [CreateAssetMenu(fileName = "DialogueOption", menuName = "Dialogue/Option")]
    public class DialogueOption : ScriptableObject
    {
        [TextArea(1, 2)]
        public string optionText;       // 选项显示文本
        public bool isLastOption;       // 是否为最后一个选项（如果是，选择后对话结束）
        public int nextNodeIndex;   // 选择后跳转到的节点引用
        public int optionIndex;     // 选项在列表中的索引

        [Header("选择此选项时执行的行为")]
        public List<DialogueAction> actions;    // 选择该选项时依次执行的 DialogueAction
    }
}
