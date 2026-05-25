using System.Collections;
using System.Collections.Generic;
using _Unit;
using Buff;
using Framework_Base;
using Item;
using UnityEngine;

public class Hero : Unit
{
    public override void Awake()
    {
        //大概率是找配置读取或者说通过别的函数
        // 不调用 base.Awake()，因此不会执行 Unit 的默认血条创建
    }

    /// <summary>
    /// 主角不使用头顶血条，血条由 HUD 等其他系统管理。
    /// </summary>
    protected override void InitHealthUI()
    {
        // 空实现：阻止怪物默认的头顶血条创建
    }

    public void InitPlayer()
    {
        // 1. 确保属性已初始化
        if (CurrentAttribute == null)
        {
            if (BaseAttribute != null)
                InitAttribute(BaseAttribute);
            else
            {
                Debug.LogError($"[{nameof(Hero)}] BaseAttribute 未配置，无法初始化玩家属性。");
                return;
            }
        }

        // 2. 重置当前属性为基础属性（防止重复累加）
        BaseAttribute.CopyTo(CurrentAttribute);

        // 3. 获取 BuffHandler
        BuffHandler buffHandler = GetComponent<BuffHandler>();

        // 4. 读取装备数据并叠加
        List<EquipmentData> equipmentDatas = SaveManager.Instance.GetEquipmentDataList();
        if (equipmentDatas == null || equipmentDatas.Count == 0) return;

        foreach (var data in equipmentDatas)
        {
            if (data == null) continue;

            // ---- 叠加装备属性 ----
            if (data.attribute != null)
            {
                CurrentAttribute.maxHp        += data.attribute.maxHp;
                CurrentAttribute.maxMp        += data.attribute.maxMp;
                CurrentAttribute.currentHp    += data.attribute.currentHp;
                CurrentAttribute.currentMp    += data.attribute.currentMp;
                CurrentAttribute.attack       += data.attribute.attack;
                CurrentAttribute.defense      += data.attribute.defense;
                CurrentAttribute.magicAttack  += data.attribute.magicAttack;
                CurrentAttribute.magicDefense += data.attribute.magicDefense;
                CurrentAttribute.critRate     += data.attribute.critRate;
                CurrentAttribute.critDamage   += data.attribute.critDamage;
                CurrentAttribute.damageBonus  += data.attribute.damageBonus;
                CurrentAttribute.moveSpeed    += data.attribute.moveSpeed;
                CurrentAttribute.attackSpeed  += data.attribute.attackSpeed;
            }

            // ---- 附魔 Buff（FumoId > 0 才添加）----
            if (data.FumoId > 0)
            {
                BuffData buffData = GameDataManager.Instance?.GetBuffData(data.FumoId);
                if (buffData != null && buffHandler != null)
                {
                    buffHandler.AddBuff(buffData, gameObject, 1);
                }
                else if (buffData == null)
                {
                    Debug.LogWarning($"[{nameof(Hero)}] 未找到 FumoId={data.FumoId} 对应的 BuffData，请检查 GameDataManager 配置。");
                }
            }
        }

        // 5. 叠加后限制 currentHp / currentMp 不超过上限
        CurrentAttribute.currentHp = Mathf.Min(CurrentAttribute.currentHp, CurrentAttribute.maxHp);
        CurrentAttribute.currentMp = Mathf.Min(CurrentAttribute.currentMp, CurrentAttribute.maxMp);

        // 6. 触发事件更新 UI
        TriggerHpChanged(CurrentAttribute.currentHp, CurrentAttribute.maxHp);
        TriggerMpChanged(CurrentAttribute.currentMp, CurrentAttribute.maxMp);
    }
}
