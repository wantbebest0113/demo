using System.Collections.Generic;

namespace BehaviorTree
{
    /// <summary>
    /// 节点运行状态
    /// </summary>
    public enum NodeState
    {
        Success,    // 节点执行成功
        Failure,    // 节点执行失败
        Running     // 节点仍在执行中，下一帧继续
    }

    /// <summary>
    /// 行为树节点基类，所有节点（组合、装饰、行为）均继承此类
    /// </summary>
    public abstract class BTNode
    {
        /// <summary>
        /// 当前节点运行状态
        /// </summary>
        protected NodeState state = NodeState.Running;

        /// <summary>
        /// 父节点引用（根节点为 null）
        /// </summary>
        public BTNode Parent { get; set; }

        /// <summary>
        /// 子节点列表（仅组合节点与装饰器使用）
        /// </summary>
        protected List<BTNode> children = new List<BTNode>();

        /// <summary>
        /// 黑板引用，用于节点间共享数据
        /// </summary>
        protected Blackboard blackboard;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="bb">所属黑板实例</param>
        public BTNode(Blackboard bb)
        {
            blackboard = bb;
        }

        /// <summary>
        /// 节点核心逻辑，每帧由 BehaviorTree.Tick() 驱动调用
        /// </summary>
        /// <returns>返回当前节点运行状态</returns>
        public abstract NodeState Tick();

        /// <summary>
        /// 添加子节点，由组合节点调用以构建树结构
        /// </summary>
        public virtual void AddChild(BTNode child)
        {
            children.Add(child);
            child.Parent = this;
        }

        /// <summary>
        /// 移除子节点
        /// </summary>
        public virtual void RemoveChild(BTNode child)
        {
            children.Remove(child);
            child.Parent = null;
        }

        /// <summary>
        /// 重置节点及其所有子节点的运行状态
        /// </summary>
        public virtual void Reset()
        {
            state = NodeState.Running;
            foreach (var child in children)
            {
                child.Reset();
            }
        }
    }
}
