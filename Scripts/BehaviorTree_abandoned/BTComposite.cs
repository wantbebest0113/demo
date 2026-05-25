namespace BehaviorTree
{
    /// <summary>
    /// 组合节点基类：可拥有多个子节点，按特定策略依次或选择执行
    /// 例如 Sequence（顺序执行）、Selector（选择执行）均继承此类
    /// </summary>
    public abstract class BTComposite : BTNode
    {
        public BTComposite(Blackboard bb) : base(bb) { }
    }
}
