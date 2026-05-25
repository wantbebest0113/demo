using System.Collections;
using System.Collections.Generic;
using _Skill;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 技能面板 —— 负责显示角色技能槽
/// 通过 SkillHandler 读取技能数据并绑定到 SkillItem
/// </summary>
public class SkillPanel : BasePanel
{
    [Header("技能槽")]
    public SkillItem skillItem1;    // Base 技能槽
    public SkillItem skillItem2;    // Q 技能槽
    [Header("玩家属性")]
    public Text Health;
    public Text Mana;
    public Text Def;

    [Header("运行时引用")]
    public GameObject Player;

    private SkillHandler _skillHandler;

    public override void Showme()
    {
        Player = LevelManager.Instance.CurrentPlayer;
        if (Player == null)
        {
            Debug.LogError("[SkillPanel] 当前关卡没有主角对象！");
            return;
        }

        // 绑定技能
        _skillHandler = Player.GetComponent<SkillHandler>();
        if (_skillHandler == null)
        {
            Debug.LogError("[SkillPanel] 主角对象没有 SkillHandler 组件！");
            return;
        }

        SkillExample skillBase = _skillHandler.GetSkill(SkillIndex.Base);
        if (skillBase != null && skillItem1 != null)
        {
            skillItem1.SetUp(skillBase);
        }
        else
        {
            Debug.LogWarning("[SkillPanel] Base 技能或 skillItem1 为 null");
            if (skillItem1 != null) skillItem1.gameObject.SetActive(false);
        }

        SkillExample skillQ = _skillHandler.GetSkill(SkillIndex.Q);
        if (skillQ != null && skillItem2 != null)
        {
            skillItem2.SetUp(skillQ);
        }
        else
        {
            Debug.LogWarning("[SkillPanel] Q 技能或 skillItem2 为 null");
            if (skillItem2 != null) skillItem2.gameObject.SetActive(false);
        }
    }

    public override void Hideme()
    {
        // 释放技能槽绑定（防止内存泄漏或事件重复）
        if (skillItem1 != null) skillItem1.Release();
        if (skillItem2 != null) skillItem2.Release();

        _skillHandler = null;
    }

    private void OnDestroy()
    {
        Hideme();
    }
}
