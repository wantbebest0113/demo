using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Effect_Fight
{
    [Serializable]
    public class EffectData : ScriptableObject
    {
        public int effectId;
        public EffectType effectType;
    }
    [Serializable]
    public enum EffectType
    {
        Damage,
        Heal,
        AddBuff,
        RemoveBuff,
        Attribute,//属性的叠加
    }
}

