using System;
using UnityEngine;
using Buff;
using Effect_Fight;
using Tool;
using _Skill;
using System.Collections.Generic;

namespace _Unit
{
    //这个组件是使角色拥有参与战斗的能力主要组件，负责处理伤害、治疗、死亡等事件，并提供相关事件接口供外部订阅。
    public class CombatEntity : MonoBehaviour
    {
        [SerializeField] private Unit unit;

        public event Action<DamageInfo> OnBeforeTakeDamage;//供buffhandler订阅
        public event Action<DamageInfo> OnAfterTakeDamage;//供buffhandler订阅
        public event Action<DamageInfo> OnDamaged;//供buffhandler订阅
        public event Action OnDied;//供buffhandler订阅
        public event Action<int> OnHealed;//供buffhandler订阅
        public event Action<BuffTriggerType> OnBuffTriggerRequested;

        public Unit Unit => unit;

        private void Awake()
        {
            unit = GetComponent<Unit>();
            if (unit == null)
            {
                Debug.LogError("CombatEntity requires a Unit component on the same GameObject.");
            }
        }

        private void OnEnable()
        {
            if (unit != null)
                unit.OnDied += HandleUnitDied;
        }

        private void OnDisable()
        {
            if (unit != null)
                unit.OnDied -= HandleUnitDied;
        }

        private void HandleUnitDied()
        {
            Die();
        }

        /// <summary>
        /// 核心受伤入口：完整流程 = Buff触发 → 伤害计算 → 事件广播 → 扣血 → 死亡判定
        /// </summary>
        public void TakeDamage(DamageInfo info)
        {
            // 1. 参数校验
            if (info == null)
            {
                Debug.LogError("[CombatEntity] TakeDamage: DamageInfo 为 null");
                return;
            }
            if (info.damageEffectData == null || info.attacker == null || info.target == null)
            {
                Debug.LogError("[CombatEntity] TakeDamage: DamageInfo 必要成员为 null");
                return;
            }

            // 2. 已死亡不再受伤
            if (unit != null && unit.IsDead)
            {
                Debug.Log($"[CombatEntity] {gameObject.name} 已死亡，忽略本次伤害");
                return;
            }

            // 3. 受击前 Buff 触发（如闪避、反伤等）
            OnBuffTriggerRequested?.Invoke(BuffTriggerType.OnBeAttacked);
            BuffHandler Handler=info.attacker.GetComponent<BuffHandler>();
            if (Handler != null)
            {
                foreach(var buff in Handler.GetBuffs())
                {
                    if (buff.triggerDict.ContainsKey(BuffTriggerType.OnAttack))
                    {
                        List<BaseBuffMoudle> buffmoudles= buff.triggerDict[BuffTriggerType.OnAttack];
                        for(int i = 0; i < buffmoudles.Count; i++)
                        {
                            buffmoudles[i].Apply(buff,info.target.gameObject);
                        }
                    }
                }
            }

            // 4. 计算最终伤害（基础值 + 攻防差 + 暴击 + 伤害加成）
            info.finalDamage = DamageCalculator.Calculate(info.damageEffectData, info.attacker, info.target);
            info.finalDamage = Mathf.Max(0, info.finalDamage);

            // 5. 触发 Before 事件（外部可修改 info.finalDamage，如护盾、减伤等）
            OnBeforeTakeDamage?.Invoke(info);

            // 6. 应用伤害到 Unit
            if (unit != null)
            {
                unit.TakeDamage(info.finalDamage);
            }

            // 7. 触发受伤后事件
            OnAfterTakeDamage?.Invoke(info);
            OnDamaged?.Invoke(info);

            // 8. 伤害飘字表现
            DamagePopupManager.ShowDamage(transform, info);

            // 9. 受击后 Buff 触发
            OnBuffTriggerRequested?.Invoke(BuffTriggerType.OnTakeDamage);

            // 10. 死亡判定：Unit.TakeDamage 内部若致死会触发 OnDied → HandleUnitDied → Die()
        }

        public void Die()
        {
            // 确保 Unit 血量归零（防止外部直接调用 Die 但 Unit 还没死的情况）
            if (unit != null && !unit.IsDead)
            {
                unit.TakeDamage(unit.CurrentAttribute?.currentHp ?? 999999);
            }

            OnBuffTriggerRequested?.Invoke(BuffTriggerType.OnDeath);
            OnDied?.Invoke();
        }

        public void Heal(int amount)
        {
            unit?.Heal(amount);
            OnHealed?.Invoke(amount);
        }

        /// <summary>
        /// 发起攻击：先触发攻击者自身的 OnAttack Buff，再让目标执行受伤流程
        /// </summary>
        public void DealDamage(Unit target, DamageInfo info)
        {
            // 攻击前触发自身 Buff（如攻击增伤、吸血等）
            OnBuffTriggerRequested?.Invoke(BuffTriggerType.OnAttack);

            var targetCombat = target?.GetComponent<CombatEntity>();
            targetCombat?.TakeDamage(info);
        }
    }

    public class DamageInfo
    {
        public DamageEffectData damageEffectData; // 伤害配置数据，包含伤害值、伤害类型等
        public Unit attacker;           // 攻击者
        public Unit target;             // 目标
        public int finalDamage;         // 最终伤害值（计算后填入，供事件订阅者读取）
    }
}
