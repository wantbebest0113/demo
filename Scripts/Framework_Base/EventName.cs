using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework_Base
{
    public static class EventName
    {
        public const string OnSkillCast = "OnSkillCast";

        // 通用事件 —— 可被任务系统复用
        public const string OnMonsterDead = "OnMonsterDead";         // int: 怪物ID
        

        // ========================
        // 背包系统事件 —— ItemCell 相关
        // ========================
        public const string ItemCellEnter = "ItemCellEnter";           // ItemCell: 鼠标进入格子
        public const string ItemCellExit = "ItemCellExit";             // ItemCell: 鼠标离开格子
        public const string ItemCellBeginDrag = "ItemCellBeginDrag";   // ItemCell: 开始拖拽格子
        public const string ItemCellDrag = "ItemCellDrag";             // BaseEventData: 拖拽中
        public const string ItemCellEndDrag = "ItemCellEndDrag";       // ItemCell: 结束拖拽格子
        
        //初始化包括场景切换与LoadingPanel的显示，LoadingPanel的隐藏与场景切换完成
        public const string LoadingProgress = "LoadingProgress";       // LoadingProgress: 加载进度

        //按键事件
        public const string OnKey_Move = "OnKey_Move";                   // Vector2: 移动输入
        public const string OnKey_Bag = "OnKey_Bag";                   // 无参数：背包输入
        public const string OnKey_Attack = "OnKey_Attack";               // 无参数：普通攻击输入
        public const string OnKey_SkillBase = "OnKey_SkillBase";               // 无参数：技能1输入
        public const string OnKey_SkillQ = "OnKey_SkillQ";               // 无参数：技能2输入
        public const string OnKey_Quest = "OnKey_Quest";               // 无参数：任务输入
        public const string OnKey_F = "OnKey_F";               // 无参数：交互输入
        public const string OnKey_Tab = "OnKey_Tab";               // 无参数：Tab输入

    }
}
