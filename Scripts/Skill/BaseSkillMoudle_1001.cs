using System.Collections;
using System.Collections.Generic;
using _Skill;
using _Unit;
using Effect_Fight;
using UnityEngine;

[CreateAssetMenu(fileName = "New BaseSkillMoudle_1001", menuName = "Skill/BaseSkillMoudle_1001")]
public class BaseSkillMoudle_1001 : BaseSkillMoudle
{
    [Header("范围检测")]
    [Tooltip("技能释放中心偏移（相对于释放者 transform.position）")]
    public Vector3 offset = Vector3.zero;
    [Tooltip("伤害检测半径")]
    public float radius = 3f;
    [Tooltip("目标层级（例如 Monster）")]
    public LayerMask targetLayer;

    [Header("伤害")]
    [Tooltip("伤害效果配置（ScriptableObject）")]
    public DamageEffectData damageEffectData;

    public override void ApplySkill(SkillExample skillExample)
    {
        if (skillExample?.Owner == null)
        {
            Debug.LogError("[BaseSkillMoudle_1001] skillExample 或 Owner 为 null");
            return;
        }

        if (damageEffectData == null)
        {
            Debug.LogError("[BaseSkillMoudle_1001] damageEffectData 未配置，请在 Inspector 中赋值。");
            return;
        }

        // 获取释放者的 Unit
        Unit attacker = skillExample.Owner.GetComponent<Unit>();
        if (attacker == null)
        {
            Debug.LogError($"[BaseSkillMoudle_1001] {skillExample.Owner.name} 缺少 Unit 组件");
            return;
        }

        // 检测中心
        Vector3 center = skillExample.Owner.transform.position + offset;

        // 范围检测（2D 物理）
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, targetLayer);
        if (hits.Length == 0)
        {
            Debug.Log($"[BaseSkillMoudle_1001] {skillExample.skillData?.Name} 未命中任何目标");
            return;
        }

        foreach (var hit in hits)
        {
            if (hit == null) continue;

            // 获取目标的 CombatEntity
            CombatEntity targetCombat = hit.GetComponent<CombatEntity>();
            if (targetCombat == null) continue;

            Unit targetUnit = targetCombat.Unit;
            if (targetUnit == null || targetUnit.IsDead) continue;

            // 构造伤害信息
            DamageInfo damageInfo = new DamageInfo
            {
                damageEffectData = damageEffectData,
                attacker = attacker,
                target = targetUnit
            };

            // 执行受伤逻辑（走完整的 Buff → 计算 → 扣血 → 事件 → 飘字流程）
            targetCombat.TakeDamage(damageInfo);

            Debug.Log($"[BaseSkillMoudle_1001] {skillExample.Owner.name} 的技能 [{skillExample.skillData?.Name}] 命中 {hit.name}，造成最终伤害");
        }
    }

    public override void ApplyTick(SkillExample skillExample)
    {
        // 本技能模块不需要 tick 逻辑
    }
}
