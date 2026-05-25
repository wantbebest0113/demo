using Framework_Base;
using UnityEngine;
using UnityEngine.UI;

namespace Buff
{
    public class BuffItemCell : MonoBehaviour
    {
        public BuffExample Buff { get; private set; }

        [Header("UI 组件")]
        public Image iconImage;           // Buff 图标
        public Image cooldownMask;        // 圆形冷却遮罩（Image Type 需设为 Filled / Radial 360）
        public Text stackText;            // 层数文本（大于1时显示）
        public Text timerText;            // 倒计时文本

        /// <summary>
        /// 绑定一个 Buff 数据并初始化显示
        /// </summary>
        public void Setup(BuffExample buff)
        {
            if (buff == null) return;
            Buff = buff;

            LoadIcon();
            RefreshStack();
            RefreshTimer();

            // 订阅数据变化事件，层数或时间变化时自动刷新
            Buff.UpdateCurrentStack += OnStackChanged;
            Buff.UpdateCDtimer += OnTimerChanged;
        }

        /// <summary>
        /// 根据 buffData.iconpath 加载图标
        /// </summary>
        private void LoadIcon()
        {
            if (iconImage == null || Buff == null || Buff.buffData == null) return;

            if (!string.IsNullOrEmpty(Buff.buffData.iconpath))
            {
               AssetBundleManager.Instance.LoadAssetsAsync<Sprite>(Buff.buffData.iconpath, (result) =>
                {
                    if (result.Result != null)
                    {
                        iconImage.sprite = result.Result;
                    }
                    else
                    {
                        Debug.LogWarning($"BuffItemCell: 无法加载图标，路径: {Buff.buffData.iconpath}");
                    }
                });
            }
        }

        private void OnStackChanged()
        {
            RefreshStack();
        }

        private void OnTimerChanged()
        {
            RefreshTimer();
        }

        /// <summary>
        /// 刷新层数显示
        /// </summary>
        private void RefreshStack()
        {
            if (stackText == null) return;

            if (Buff != null && Buff.CurrentStacks > 1)
            {
                stackText.gameObject.SetActive(true);
                stackText.text = Buff.CurrentStacks.ToString();
            }
            else
            {
                stackText.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 刷新圆形冷却遮罩和倒计时文本
        /// </summary>
        private void RefreshTimer()
        {
            // 永久 Buff 不显示冷却
            if (Buff == null || Buff.buffData == null || Buff.buffData.duration <= 0)
            {
                if (cooldownMask != null) cooldownMask.fillAmount = 0f;
                if (timerText != null) timerText.gameObject.SetActive(false);
                return;
            }

            if (cooldownMask != null)
            {
                cooldownMask.fillAmount = 1-(Buff.CDTimer / Buff.buffData.duration);
            }

            if (timerText != null)
            {
                timerText.gameObject.SetActive(true);
                timerText.text = Mathf.CeilToInt(Buff.CDTimer).ToString();
            }
        }

        /// <summary>
        /// 取消订阅并清理引用
        /// </summary>
        public void Release()
        {
            if (Buff != null)
            {
                Buff.UpdateCurrentStack -= OnStackChanged;
                Buff.UpdateCDtimer -= OnTimerChanged;
                Buff = null;
            }
        }

        private void OnDestroy()
        {
            Release();
        }
    }
}
