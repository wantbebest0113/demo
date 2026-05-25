namespace BehaviorTree
{
    /// <summary>
    /// 行为树入口类：持有根节点与黑板，负责驱动整棵树的 Tick 运行
    /// 使用时先调用 SetRoot 构建树结构，然后在 Update 中每帧调用 Tick()
    /// </summary>
    public class BehaviorTree
    {
        /// <summary>
        /// 根节点
        /// </summary>
        public BTNode Root { get; private set; }

        /// <summary>
        /// 黑板数据，整棵树共享的公共存储区
        /// </summary>
        public Blackboard Blackboard { get; private set; }

        /// <summary>
        /// 构造函数：自动实例化黑板
        /// </summary>
        public BehaviorTree()
        {
            Blackboard = new Blackboard();
        }

        /// <summary>
        /// 设置根节点，构建行为树拓扑
        /// </summary>
        /// <param name="root">根节点实例</param>
        public void SetRoot(BTNode root)
        {
            Root = root;
        }

        /// <summary>
        /// 每帧驱动行为树，由外部 MonoBehaviour 的 Update 调用
        /// </summary>
        public void Tick()
        {
            if (Root != null)
            {
                Root.Tick();
            }
        }

        /// <summary>
        /// 重置整棵树，通常在树执行完毕或需要重新评估时调用
        /// </summary>
        public void Reset()
        {
            Root?.Reset();
        }
    }
}
