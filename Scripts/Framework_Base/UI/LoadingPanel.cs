using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Framework_Base;
using Framework_Base.Event;
using Framework_Base.UI;

namespace Framework_Base
{
    /// <summary>
    /// 加载面板 —— 场景切换时的全屏过渡界面
    /// </summary>
    public class LoadingPanel : BasePanel
    {
        [Header("UI 组件")]
        [SerializeField] private Image progress;           // 进度条
        [SerializeField] private Text progressText;    // 说明在加载什么

        public override void Showme()
        {
           EventCenter.Instance.AddEventListener<LoadingProgress>(EventName.LoadingProgress, UpdateProgress);
        }

        public override void Hideme()
        {
           EventCenter.Instance.RemoveEventListener<LoadingProgress>(EventName.LoadingProgress, UpdateProgress);
        }

        /// <summary>
        /// 更新加载进度与提示文本
        /// </summary>
        /// <param name="progress">0~1 的进度值</param>
        /// <param name="tip">提示语，为 null 时不更新</param>
        public void UpdateProgress(LoadingProgress loadingProgress)
        {
           if(loadingProgress.Progress < 0f || loadingProgress.Progress > 1f)
           {
               Debug.LogError($"无效的加载进度值: {loadingProgress.Progress}");
               return;
           }
           if(loadingProgress.Progress >= 1)
           {
               //说明加载完成了直接退出
               UIManager.Instance.HidePanel<LoadingPanel>();
               return;
           }
           //改变值
            progress.fillAmount = loadingProgress.Progress;
            if (progressText != null)
            {
                progressText.text = loadingProgress.Tip ?? string.Empty;
            }
        }
    }
}
