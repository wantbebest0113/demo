namespace BehaviorTree
{
    /// <summary>
    /// 顺序节点（Sequence）：从左到右依次执行子节点
    /// - 任一子节点返回 Failure，则本节点立即返回 Failure；
    /// - 任一子节点返回 Running，则本节点返回 Running，下一帧从此子节点继续；
    /// - 所有子节点都返回 Success，则本节点返回 Success。
    /// </summary>
    public class BTSequence : BTComposite
    {
        /// <summary>
        /// 当前正在执行的子节点索引
        /// </summary>
        private int currentIndex = 0;

        public BTSequence(Blackboard bb) : base(bb) { }

        public override NodeState Tick()
        {
            // TODO: 实现 Sequence 执行逻辑
            return NodeState.Running;
        }

        public override void Reset()
        {
            base.Reset();
            currentIndex = 0;
        }
    }
}
