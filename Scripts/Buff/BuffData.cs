using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
namespace Buff
{
    [Serializable]
    [CreateAssetMenu(fileName = "New BuffData", menuName = "Buff/BuffData")]
    public class BuffData : ScriptableObject
    {
        [Header("基础属性")]
        public int buffID;                     
        public string buffName;
        public string iconpath;
        [TextArea] public string description;

        public float duration;                  // 持续时间，0 表示永久
        public float tickInterval;               // Tick 间隔，0 表示无 Tick
        public int maxStack = 1;
        public BuffType buffType;
        public BuffAddType addType;
        public BuffRemoveType removeType;

        [Header("触发效果")]
        public List<BuffTriggerEntry> triggerEffects;   // 可配置多个触发时机
    }
    [Serializable]
    public struct BuffTriggerEntry
    {
        public BuffTriggerType triggerType;
        public List<BaseBuffMoudle> moudles;
    }
    [Serializable]
    public enum BuffType
    {
        None,
        Buff,
        Debuff
    }
    [Serializable]
    public enum BuffAddType
    {
        None,        // 只叠加层数，不刷新时间
        Replace,     // 重置持续时间并叠加层数
        Extend       // 延长持续时间并叠加层数
    }
    [Serializable]
    public enum BuffRemoveType
    {
        RemoveOne,   // 减少一层
        RemoveAll    // 全部移除
    }
    [Serializable]
    public enum BuffTriggerType
    {
        None,
        OnApply,           // 施加时
        OnTick,            // 每 tick
        OnExpire,          // 消失时
        OnStack,           // 层数变化时
        OnAttack,          // 攻击前/后（可根据需要细分，如用 AttackStage 枚举）
        OnBeAttacked,      // 受到攻击前/后
        OnDealDamage,      // 造成伤害后
        OnTakeDamage,      // 受到伤害后
        OnKill,            // 击杀单位
        OnSkillCast,       // 施放技能时
        OnSkillHit,        // 技能命中时
        OnHeal,            // 治疗时
        OnBeHealed,        // 受到治疗时
        OnMove,            // 移动时
        OnDeath            // 死亡时
        // 可继续扩展...
    }
}