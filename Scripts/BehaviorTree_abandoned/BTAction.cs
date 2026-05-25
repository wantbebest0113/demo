using System;

namespace BehaviorTree
{
    /// <summary>
    /// 行为节点（叶子节点）基类：无子节点，负责执行具体的游戏业务逻辑
    /// 例如移动、攻击、待机、释放技能等具体行为均继承此类
    /// </summary>
    public abstract class BTAction : BTNode
    {
        public BTAction(Blackboard bb) : base(bb) { }

        /// <summary>
        /// 行为节点为叶子节点，不允许添加子节点
        /// </summary>
        public override void AddChild(BTNode child)
        {
            throw new InvalidOperationException("行为节点不能拥有子节点");
        }
    }
}
