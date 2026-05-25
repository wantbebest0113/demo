using UnityEngine;
using _Unit;
using Effect_Fight;

/// <summary>
/// 伤害计算器 —— 根据伤害效果数据、攻击者属性、目标属性计算最终伤害
/// </summary>
public static class DamageCalculator
{
    /// <summary>
    /// 计算单次伤害
    /// </summary>
    public static int Calculate(DamageEffectData data, Unit attacker, Unit target)
    {
        if (data == null) return 0;

        var attackerAttr = attacker?.CurrentAttribute;
        var targetAttr = target?.CurrentAttribute;

        // 1. 基础伤害
        float damage = data.damageValue;

        // 2. 根据伤害类型计算攻防差
        switch (data.damageType)
        {
            case DamageType.Physical:
                damage += (attackerAttr?.attack ?? 0) - (targetAttr?.defense ?? 0);
                break;
            case DamageType.Magic:
                damage += (attackerAttr?.magicAttack ?? 0) - (targetAttr?.magicDefense ?? 0);
                break;
            case DamageType.True:
                // 真实伤害无视防御
                break;
        }

        // 3. 暴击判定
        if (attackerAttr != null && Random.value < attackerAttr.critRate)
        {
            damage *= (1f + attackerAttr.critDamage);
        }

        // 4. 伤害加成
        if (attackerAttr != null)
        {
            damage *= (1f + attackerAttr.damageBonus);
        }

        // 保底 1 点伤害
        return Mathf.Max(1, Mathf.RoundToInt(damage));
    }
}
