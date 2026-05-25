using System.Collections;
using System.Collections.Generic;
using _Unit;
using UnityEngine;
namespace Effect_Fight
{
    public interface IEffect
    {
        public void Execute(EffectData effectData,GameObject target,GameObject caster);
    }
    /// <summary>
    /// 伤害表现效果 —— 负责播放受击特效、音效、屏幕震动等表现层逻辑。
    /// 注意：核心伤害数值计算由 DamageCalculator + CombatEntity 处理，不走此处。
    /// 如需扩展，可在 Execute 中根据 DamageEffectData 触发对应的视觉/听觉反馈。
    /// </summary>
    public class DamageEffect : IEffect
    {
        public void Execute(EffectData effectData,GameObject target,GameObject caster)
        {
            
                DamageEffectData data = effectData as DamageEffectData;
                CombatEntity targetCombat = target.GetComponent<CombatEntity>();
                if (targetCombat == null)
                {
                    Debug.LogError($"[DamageEffect] 目标 {target.name} 上没有 CombatEntity 组件");
                    return;
                }
               targetCombat.TakeDamage(new DamageInfo
                {
                    damageEffectData = data,
                    attacker = caster.GetComponent<Unit>(),
                    target = target.GetComponent<Unit>()
                });
        }
    }
 }


