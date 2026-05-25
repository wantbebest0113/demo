using _Unit;
using Effect_Fight;
using UnityEngine;
namespace Buff
{
    [CreateAssetMenu(fileName = "BaseBuffMoudle_Damage", menuName = "Buff/BaseBuffMoudle_Damage")]
    /// <summary>
    /// Buff 伤害模块：对 buff 拥有者造成伤害。
    /// 调用链：BuffExample.Tick → Apply → DamageCalculator.Calculate → CombatEntity.TakeDamage → Unit.TakeDamage
    /// </summary>
    public class BaseBuffMoudle_Damage : BaseBuffMoudle
    {
        [Tooltip("伤害配置数据（ScriptableObject），包含伤害值、伤害类型等")]
        public DamageEffectData damageEffectData;

        public override void Apply(BuffExample buffExample,GameObject Target=null)
        {
            if (buffExample == null || buffExample.Owner == null)
            {
                Debug.LogError("[BaseBuffMoudle_Damage] buffExample 或 Owner 为 null");
                return;
            }

            if (damageEffectData == null)
            {
                Debug.LogError("[BaseBuffMoudle_Damage] damageEffectData 未配置！请在 ScriptableObject 中指定伤害数据。");
                return;
            }

            // 1. 获取目标的 CombatEntity
            CombatEntity targetCombat = buffExample.Owner.GetComponent<CombatEntity>();
            if (targetCombat == null)
            {
                Debug.LogError($"[BaseBuffMoudle_Damage] {buffExample.Owner.name} 上没有 CombatEntity 组件");
                return;
            }

            Effects_Static.damageEffect.Execute(damageEffectData, buffExample.Owner, buffExample.Caster);
        }
    }
}

