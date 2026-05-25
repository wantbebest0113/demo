using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Effect_Fight
{
    [Serializable]
    //伤害效果数据类
    [CreateAssetMenu(fileName = "New DamageEffectData", menuName = "Effect/DamageEffectData")]
    public class DamageEffectData : EffectData
    {
        [Header("伤害数值")]
        public float damageValue;       // 伤害值（固定值或百分比基数）

        [Header("伤害类型")]
        public DamageType damageType;   // 物理 / 魔法 / 真实
    }

    [Serializable]
    public enum DamageType
    {
        Physical,   // 物理伤害
        Magic,      // 魔法伤害
        True        // 真实伤害（无视防御）
    }
}
