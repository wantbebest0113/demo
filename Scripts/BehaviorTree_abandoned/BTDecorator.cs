using System;

namespace BehaviorTree
{
    /// <summary>
    /// 装饰器节点基类：只能拥有一个子节点，用于对子节点的返回结果进行包装或中断控制
    /// 例如 Inverter（取反）、Repeater（重复执行）均继承此类
    /// </summary>
    public abstract class BTDecorator : BTNode
    {
        public BTDecorator(Blackboard bb) : base(bb) { }

        /// <summary>
        /// 装饰器仅能挂载单个子节点，重复添加将抛出异常
        /// </summary>
        public override void AddChild(BTNode child)
        {
            if (children.Count > 0)
            {
                throw new InvalidOperationException("装饰器节点只能拥有一个子节点");
            }
            base.AddChild(child);
        }
    }
}
