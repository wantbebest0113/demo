using System.Collections.Generic;
using UnityEngine;

namespace _Skill
{
    [CreateAssetMenu(fileName = "SkillDataList", menuName = "GameData/SkillDataList")]
    public class SkillDataList : ScriptableObject
    {
        public List<SkillData> skillDataList = new List<SkillData>();
    }
}
