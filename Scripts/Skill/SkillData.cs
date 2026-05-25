using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _Skill
{
    [CreateAssetMenu(fileName = "New SkillData", menuName = "Skill/SkillData")]
    public class SkillData : ScriptableObject
    {
        public int id;
        public string Name;
        public string Spritepath;
        public string Description;
        public float CDTime;
        public float CastMana;
        public float CastTime;//施法消耗的事件，如果为0就是瞬发
        public float UseTime;//使用施法的事件，如果为0就是瞬发
        public float UseTick;//正在施法的一个tick，如果是瞬发的就不用管。
        //关于技能外部按键影响（如果是瞬间施法，不会影响）
        public bool CanMoveInCast;//在施法状态下能否进行移动
        public bool CanMoveInUse;//在施使用技能下能否进行移动
        public bool IsDoing;//是否是持续释放的技能

        public bool CanbeDownInCast;//是否能被打断
        public bool CanbeDownInUse;
        //逻辑
        public BaseSkillMoudle moudles;
    }
}
