namespace BehaviorTree
{
    /// <summary>
    /// 选择节点（Selector）：从左到右依次执行子节点
    /// - 任一子节点返回 Success，则本节点立即返回 Success；
    /// - 任一子节点返回 Running，则本节点返回 Running，下一帧从此子节点继续；
    /// - 所有子节点都返回 Failure，则本节点返回 Failure。
    /// 通俗理解："或"逻辑，优先尝试让某个子节点成功
    /// </summary>
    public class BTSelector : BTComposite
    {
        /// <summary>
        /// 当前正在执行的子节点索引
        /// </summary>
        private int currentIndex = 0;

        public BTSelector(Blackboard bb) : base(bb) { }

        public override NodeState Tick()
        {
            // TODO: 实现 Selector 执行逻辑
            return NodeState.Running;
        }

        public override void Reset()
        {
            base.Reset();
            currentIndex = 0;
        }
    }
}
