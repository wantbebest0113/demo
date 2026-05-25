using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话行为策略基类 —— 继承 ScriptableObject，子类可创建为独立 .asset 文件复用
    /// 挂在 DialogueNode 或 DialogueOption 的 actions 中，进入节点或选择选项时执行
    /// </summary>
    public abstract class DialogueAction : ScriptableObject
    {
        public abstract void Execute();
    }
}
