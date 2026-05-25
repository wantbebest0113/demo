using System.Collections;
using System.Collections.Generic;
using Effect_Fight;
using UnityEngine;
namespace _Skill
{
    public abstract class BaseSkillMoudle : ScriptableObject
    {
        public abstract void ApplySkill(SkillExample skillExample);
        //一些持续技能的tick逻辑
        public abstract void ApplyTick(SkillExample skillExample);
    }
}
