using UnityEngine;
using UnityEngine.UI;

namespace _Unit
{
    /// <summary>
    /// UGUI 世界空间跟随血条：挂载在血条预制体上。
    /// 通过 WorldToScreenPoint 将怪物头顶位置映射到 Canvas 的 UI 坐标。
    /// 只用一个 Image（Type = Filled）通过 fillAmount 控制血量显示。
    /// </summary>
    public class WorldHealthBar : MonoBehaviour
    {
        [Header("UI 引用")]
        [Tooltip("Image 类型必须设为 Filled，Fill Method = Horizontal")]
        [SerializeField] public Image fillImage;

        private Transform _target;
        private Vector3 _worldOffset;
        private Camera _mainCamera;
        private RectTransform _rectTransform;
        private Canvas _canvas;

        /// <summary>
        /// 初始化血条跟随目标
        /// </summary>
        /// <param name="followTarget">跟随的怪物 Transform</param>
        /// <param name="worldOffset">世界空间偏移（通常 Y 轴上方）</param>
        /// <param name="parentCanvas">UIManager 的 Canvas</param>
        public void Init(Transform followTarget, Vector3 worldOffset, Canvas parentCanvas)
        {
            _target = followTarget;
            _worldOffset = worldOffset;
            _canvas = parentCanvas;
            _rectTransform = GetComponent<RectTransform>();
            _mainCamera = Camera.main;

            if (fillImage == null)
                fillImage = GetComponent<Image>();
        }

        /// <summary>
        /// 供 Unit.OnHpChanged 事件订阅调用
        /// </summary>
        public void UpdateHealth(int current, int max)
        {
            if (fillImage != null && max > 0)
            {
                fillImage.fillAmount = Mathf.Clamp01((float)current / max);
            }

            // 血量为 0 时立即销毁自身（怪物死亡时血条同步消失）
            if (current <= 0)
            {
                Destroy(gameObject);
            }
        }

        void LateUpdate()
        {
            if (_target == null)
            {
                Destroy(gameObject);
                return;
            }

            UpdatePosition();
        }

        /// <summary>
        /// 将怪物世界坐标转换为 Canvas 下的 UI 坐标
        /// </summary>
        private void UpdatePosition()
        {
            Vector3 worldPos = _target.position + _worldOffset;
            Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);

            // 目标在摄像机后方时不显示
            if (screenPos.z < 0)
            {
                _rectTransform.gameObject.SetActive(false);
                return;
            }
            else
            {
                _rectTransform.gameObject.SetActive(true);
            }

            if (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                _rectTransform.position = screenPos;
            }
            else if (_canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Vector2 localPos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvas.GetComponent<RectTransform>(),
                    screenPos,
                    _canvas.worldCamera,
                    out localPos
                );
                _rectTransform.anchoredPosition = localPos;
            }
            else // World Space Canvas
            {
                _rectTransform.position = worldPos;
            }
        }
    }
}
