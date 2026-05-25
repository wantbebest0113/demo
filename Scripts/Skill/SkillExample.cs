using System;
using System.Collections;
using System.Collections.Generic;
using _Unit;
using UnityEngine;
using UnityEngine.Events;

namespace _Skill
{
    [Serializable]
    public class SkillExample
    {
        //index感觉可以是枚举类
        public SkillIndex index;
        public SkillData skillData;
        public GameObject Owner;
        public UnityAction CDTimerUpdate; // CD计时器更新事件
        public UnityAction UsingTimerUpdate; // 技能持续时间计时器更新事件
        public UnityAction CastingTimerUpdate;// 施法时间计时器更新事件
        public UnityAction OnSkillReady; // 新增：CD结束，技能就绪可再次释放

        //-----------计时器相关------------------
        public float CDtimer;
        public float CastTimer;
        public float UsingTimer;
        public float UsingTickTimer;
        public bool IsCasting=false;
        public bool IsUsing=false;
        public bool CastOver=false;//用于标记技能施法是否结束，
        public bool UsingOver=false;//用于标记技能使用是否结束
        //构造函数
        public SkillExample(SkillData skillData, GameObject owner)
        {
            this.skillData = skillData;
            this.Owner = owner;
            this.CDtimer = 0;
            this.CastTimer = 0;
            this.UsingTimer = 0;
            this.UsingTickTimer = 0;
            this.IsCasting = false;
            this.IsUsing = false;
            this.CastOver = false;
            this.UsingOver = false;
        }
    }
    public enum SkillIndex
    {
        Base,
        Q,
    }
}
