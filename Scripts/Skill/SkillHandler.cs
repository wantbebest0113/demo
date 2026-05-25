using System;
using System.Collections.Generic;
using UnityEngine;
using _Skill;
using _Unit;

namespace _Skill
{
    public class SkillHandler : MonoBehaviour
    {
        [SerializeField] public List<SkillExample> skillList = new List<SkillExample>();
        private Dictionary<SkillIndex, SkillExample> skillDict = new Dictionary<SkillIndex, SkillExample>();
        private SkillExample currentCastingSkill;//当前正在使用的技能
        public void ClearcurrentCastingSkill(){currentCastingSkill = null;}
        public event Action<SkillExample> OnSkillCast;
        public event Action<SkillExample> OnSkillReady;

        void Awake()
        {
            InitializeSkills();
        }

        private void Update()
        {
            for (int i = 0; i < skillList.Count; i++)
            {
                SkillExample skill = skillList[i];
                //CD计时器
                if (skill.CDtimer > 0)
                {
                    skill.CDtimer -= Time.deltaTime;
                    if (skill.CDtimer < 0) skill.CDtimer = 0;
                    skill.CDTimerUpdate?.Invoke();
                }
                //施法计时器
                if (skill.IsCasting)
                {
                    skill.CastTimer -= Time.deltaTime;
                    if (skill.CastTimer < 0) skill.CastTimer = 0;
                    skill.CastingTimerUpdate?.Invoke();
                    if (skill.CastTimer == 0)
                    {
                        Debug.Log($"[SkillHandler] 技能 {skill.skillData?.Name} 吟唱结束，自动调用 UseSkill");
                        skill.IsCasting = false;
                        skill.CastOver = true;
                        UseSkill(skill.index);
                    }
                }
                //使用计时器
                if (skill.IsUsing)
                {
                   //暂时不填
                }
            }
        }
        private void CastSkill(SkillIndex index)
        {
            Debug.Log($"[SkillHandler] CastSkill 被调用，目标技能索引: {index}");
            //检查是否有这个东西
            if (skillDict.ContainsKey(index))
            {
                SkillExample skill = skillDict[index];
                if(skill==null){Debug.LogError($"[SkillHandler] 技能索引 {index} 对应的技能实例为 null"); return;}
                Debug.Log($"[SkillHandler] 找到技能: {skill.skillData?.Name} (ID:{skill.skillData?.id}), 当前CD:{skill.CDtimer:F2}, 施法时间:{skill.skillData?.CastTime:F2}");
                //检查是否在CD
                if (skill.CDtimer > 0)
                {
                    Debug.Log($"[SkillHandler] 技能 {skill.skillData.Name} 仍在冷却中，剩余时间: {skill.CDtimer:F2} 秒");
                    return;
                }
                //判断该技能是否是瞬发
                if (skill.skillData.CastTime <= 0)
                {
                    Debug.Log($"[SkillHandler] 技能 {skill.skillData.Name} 是瞬发技能，直接调用 UseSkill");
                    //瞬发技能，直接使用
                    UseSkill(index);
                }
                else
                {
                    //检查有没有别的技能在使用
                    if (currentCastingSkill != null)
                    {
                        Debug.Log($"[SkillHandler] 不能施放技能 {skill.skillData.Name}，因为正在施放技能 {currentCastingSkill.skillData.Name}");
                        return;
                    }
                    //进入施法状态
                    Debug.Log($"[SkillHandler] 技能 {skill.skillData.Name} 开始吟唱，吟唱时间: {skill.skillData.CastTime:F2} 秒");
                    OnSkillCast?.Invoke(skill);
                    currentCastingSkill = skill;
                    skill.IsCasting = true;
                    skill.CastTimer = skill.skillData.CastTime;
                }
            }
            else
            {
                Debug.LogWarning($"[SkillHandler] 没有技能索引 {index}");
            }
        }
        private void UseSkill(SkillIndex index)
        {
            Debug.Log($"[SkillHandler] UseSkill 被调用，技能索引: {index}");
            if (!skillDict.ContainsKey(index))
            {
                Debug.LogError($"[SkillHandler] UseSkill 失败: skillDict 中不包含索引 {index}");
                return;
            }
            SkillExample skill = skillDict[index];
            if (skill == null)
            {
                Debug.LogError($"[SkillHandler] UseSkill 失败: skillDict[{index}] 为 null");
                return;
            }
            if (skill.skillData == null)
            {
                Debug.LogError($"[SkillHandler] UseSkill 失败: skill.skillData 为 null，索引 {index}");
                return;
            }
            if (skill.skillData.moudles == null)
            {
                Debug.LogError($"[SkillHandler] UseSkill 失败: skill.skillData.moudles 为 null，技能: {skill.skillData.Name}");
                return;
            }
            Debug.Log($"[SkillHandler] 准备执行技能: {skill.skillData.Name} (ID:{skill.skillData.id})，触发 OnSkillReady");
            //先全部规定为瞬发技能，直接进入使用状态
            OnSkillReady?.Invoke(skill);
            //执行
            Debug.Log($"[SkillHandler] 调用 ApplySkill: {skill.skillData.Name}");
            skill.skillData.moudles.ApplySkill(skill);
            Debug.Log($"[SkillHandler] ApplySkill 执行完毕: {skill.skillData.Name}");
            //进入CD
            skill.CDtimer = skill.skillData.CDTime;
            skill.IsUsing = false;//如果有持续时间的话，这里应该改成true
            currentCastingSkill = null;
            Debug.Log($"[SkillHandler] 技能 {skill.skillData.Name} 使用完成，进入CD: {skill.CDtimer:F2} 秒");
        }
        //加载初始技能
        private void InitializeSkills()
        {
           PlayerInput input = GetComponent<PlayerInput>();
           if(input==null){Debug.LogError("[SkillHandler] 没有找到 PlayerInput"); return;}
           input.OnSkillInput += CastSkill;
           //本来应该是在json读技能配置的
           //现在就是手动的创建
            SkillData skillbase=GameDataManager.Instance.GetSkillData(1001);
            SkillData skillQ=GameDataManager.Instance.GetSkillData(1002);
            AddSkill(skillbase,SkillIndex.Base);
            AddSkill(skillQ,SkillIndex.Q);
        }
        public SkillExample GetSkill(SkillIndex index)
        {
            if (skillDict.ContainsKey(index))
            {
                return skillDict[index];
            }
            else
            {
                Debug.LogWarning($"[SkillHandler] 没有技能索引 {index}");
                return null;
            }
        }
        public void AddSkill(SkillData skillData,SkillIndex index)
        {
            if (skillData == null)
            {
                Debug.LogError("[SkillHandler] AddSkill: skillData 为 null");
                return;
            }
            if(skillDict.ContainsKey(index))
            {
                Debug.LogWarning($"[SkillHandler] 已经有技能索引 {index}，无法添加覆盖");
                return;
            }
            SkillExample newSkill = new SkillExample(skillData, gameObject);
            skillList.Add(newSkill);
            skillDict[index] = newSkill;
        }
        public List<SkillExample> GetAllSkills()
        {
            return skillList;
        }
    }
}
