using System.Collections;
using System.Collections.Generic;
using _Skill;
using Framework_Base;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

/// <summary>
/// 技能槽 UI 组件 —— 负责显示单个技能的图标、冷却、施法进度
/// 使用时将本脚本挂在技能槽 prefab 上，并拖入对应的 UI 引用
/// </summary>
public class SkillItem : MonoBehaviour
{
    [Header("必备组件")]
    public Image skillIcon;         // 技能图标 Image
    public Image cooldownImage;     // 冷却遮罩（需在 Inspector 中将 Image Type 设为 Filled，并选好 Fill Method）
    public Text cooldownText;       // 冷却剩余时间文本

    [Header("可选组件")]
    public Image castProgressImage; // 施法进度条（Image Type 建议设为 Filled）
    public Text skillNameText;      // 技能名称文本

    [Header("配置")]
    [Tooltip("技能就绪时是否隐藏冷却文本")]
    public bool hideCooldownTextWhenReady = true;

    /// <summary>当前绑定的技能实例</summary>
    public SkillExample skillExample { get; private set; }

    private bool _isBound = false;

    /// <summary>
    /// 绑定技能数据并初始化显示
    /// </summary>
    public void SetUp(SkillExample skill)
    {
        Release(); // 先清理旧绑定，防止重复订阅

        if (skill == null || skill.skillData == null)
        {
            Debug.LogWarning("[SkillItem] SetUp: skill 或 skillData 为 null");
            gameObject.SetActive(false);
            return;
        }

        skillExample = skill;
        gameObject.SetActive(true);

        // 加载图标
        LoadSkillIcon();

        // 设置技能名称
        if (skillNameText != null)
        {
            skillNameText.text = skill.skillData.Name;
        }

        // 订阅技能事件（CD 变动 / 施法进度变动时自动刷新）
        skill.CDTimerUpdate += OnCDUpdate;
        skill.CastingTimerUpdate += OnCastUpdate;
        _isBound = true;

        // 立即刷新一次，避免事件间隔内显示错误
        OnCDUpdate();
        OnCastUpdate();
    }

    /// <summary>
    /// 解绑所有事件与引用，通常在面板关闭或切换技能时调用
    /// </summary>
    public void Release()
    {
        if (_isBound && skillExample != null)
        {
            skillExample.CDTimerUpdate -= OnCDUpdate;
            skillExample.CastingTimerUpdate -= OnCastUpdate;
            _isBound = false;
        }
        skillExample = null;
    }

    #region 事件回调

    /// <summary>
    /// CD 计时器更新回调 —— 由 SkillHandler 的 Update 驱动
    /// </summary>
    private void OnCDUpdate()
    {
        if (skillExample == null || skillExample.skillData == null) return;

        // 计算冷却比例（1 = 刚进入 CD，0 = CD 结束）
        float cdRatio = 0f;
        if (skillExample.skillData.CDTime > 0)
        {
            cdRatio = Mathf.Clamp01(skillExample.CDtimer / skillExample.skillData.CDTime);
        }

        // 更新冷却遮罩
        if (cooldownImage != null)
        {
            cooldownImage.fillAmount = cdRatio;
        }

        // 更新冷却文本
        if (cooldownText != null)
        {
            if (skillExample.CDtimer > 0.05f)
            {
                cooldownText.text = skillExample.CDtimer.ToString("F1");
                cooldownText.gameObject.SetActive(true);
            }
            else
            {
                cooldownText.text = "";
                if (hideCooldownTextWhenReady)
                {
                    cooldownText.gameObject.SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// 施法计时器更新回调 —— 由 SkillHandler 的 Update 驱动
    /// </summary>
    private void OnCastUpdate()
    {
        if (skillExample == null || skillExample.skillData == null) return;

        if (castProgressImage != null)
        {
            if (skillExample.IsCasting && skillExample.skillData.CastTime > 0)
            {
                castProgressImage.gameObject.SetActive(true);
                float progress = 1f - Mathf.Clamp01(skillExample.CastTimer / skillExample.skillData.CastTime);
                castProgressImage.fillAmount = progress;
            }
            else
            {
                castProgressImage.gameObject.SetActive(false);
            }
        }
    }

    #endregion

    #region 辅助

    private void LoadSkillIcon()
    {
        if (skillIcon == null) return;

        if (!string.IsNullOrEmpty(skillExample.skillData.Spritepath))
        {
            AssetBundleManager.Instance.LoadAssetsAsync<Sprite>(skillExample.skillData.Spritepath, (sprite) =>
            {
                if (sprite.Status == AsyncOperationStatus.Succeeded)
                {
                    skillIcon.sprite = sprite.Result;
                }
                else
                {
                    Debug.LogWarning($"[SkillItem] LoadSkillIcon: 无法加载技能图标，路径={skillExample.skillData.Spritepath}");
                }
            });
        }
    }

    private void OnDestroy()
    {
        Release();
    }

    #endregion
}
