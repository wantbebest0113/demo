using System;
using Dialogue;
using Framework_Base.UI;
using UnityEngine;

namespace Framework_Base
{
    /// <summary>
    /// 对话管理器 —— 全局单例，控制对话的启动、节点跳转、选项选择和结束
    /// </summary>
    public class DialogueManager : BaseManager<DialogueManager>
    {
        private DialogueData currentDialogue;   // 当前正在进行的对话数据
        private DialogueNode currentNode;       // 当前所在的对话节点
        private bool isDialoguing;              // 是否正在对话中（可以表示为DialoguePanel是否打开）

        public bool IsDialoguing => isDialoguing;

        // 事件
        public event Action<DialogueNode> OnNodeChanged;        // 节点切换时触发

        private DialogueManager() { }

        /// <summary>开始一段对话</summary>
        public void StartDialogue(DialogueData data)
        {
           if(UIManager.Instance.GetPanel<DialoguePanel>()!=null)
            {
                Debug.LogWarning("已有对话正在进行，无法开始新对话！");
                return;
            }
            if (data == null || data.nodes == null || data.nodes.Count == 0)
            {
                Debug.LogError("无效的对话数据，无法开始对话！");
                return;
            }
            currentDialogue = data;
            currentNode = data.nodes[0]; // 默认从第一个节点开始
            isDialoguing = true;
            UIManager.Instance.ShowPanel<DialoguePanel>(UI_Layer.One, (panel) =>
            {
                
            });
            OnNodeChanged?.Invoke(currentNode);
        }

        /// <summary>
        /// 跳转到指定节点 —— 供 DialogueAction 调用（如 BranchByQuestAction 根据任务状态跳转）
        /// </summary>
        public void JumpToNode(int nodeID)
        {
            if(currentDialogue == null || currentDialogue.nodes == null)
            {
                Debug.LogError("当前对话数据无效，无法跳转节点！");
                return;
            }
            foreach (var node in currentDialogue.nodes)
            {
                if (node.nodeID == nodeID)
                {
                    currentNode = node;
                    OnNodeChanged?.Invoke(currentNode);
                    return;
                }
            }
            Debug.LogError($"未找到节点ID {nodeID}，无法跳转！");
        }

        /// <summary>进入下一个节点（线性对话时调用,目前没有）</summary>
        public void Next()
        {
           
        }

        /// <summary>
        /// 选择选项（分支对话时调用）—— 
        /// 先执行 Option 的 actions，若 Action 已跳转则不再走默认 nextNode
        /// </summary>
        public void SelectOption(DialogueOption option)
        {
            if (!isDialoguing || currentNode == null || currentNode.options == null)
                return;

            DialogueNode nodeBeforeAction = currentNode;

            // 执行选项绑定的行为
            if (option.actions != null)
            {
                foreach (var action in option.actions)
                {
                    action?.Execute();
                }
            }

            // 如果 Action 已经跳转到其他节点，不再执行默认流程
            if (currentNode != nodeBeforeAction)
                return;

            // 最后一个选项直接结束对话
            if (option.isLastOption)
            {
                EndDialogue();
                return;
            }
            //再去跳转，目前没有这个跳转逻辑，都在 Action 里实现了
            
        }

        /// <summary>结束当前对话</summary>
        public void EndDialogue()
        {
            if (!isDialoguing) return;

            isDialoguing = false;
            currentNode = null;
            currentDialogue = null;
            UIManager.Instance.HidePanel<DialoguePanel>();
        }

        /// <summary>获取当前所在节点</summary>
        public DialogueNode GetCurrentNode()
        {
            return currentNode;
        }
    }
}
