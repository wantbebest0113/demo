using UnityEngine;
using TMPro;
using Effect_Fight;
using _Unit;

namespace Tool
{
    /// <summary>
    /// 伤害飘字动画 —— 挂在 UGUI 预制体上（需包含 TextMeshProUGUI 组件）
    /// 效果：随机偏移 → 上浮 → 淡出 → 销毁
    /// </summary>
    public class DamagePopup : MonoBehaviour
    {
        [Header("动画参数")]
        [Tooltip("存活时间（秒）")]
        public float FadeTime = 1f;
        [Tooltip("上浮速度（像素/秒）")]
        public float UpSpeed = 60f;

        // 组件缓存
        private TextMeshProUGUI _tmpText;
        private RectTransform _rectTransform;

        // 动画状态
        private float _timer;
        private Vector2 _startPos;
        private Color _baseColor;

        void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _tmpText = GetComponent<TextMeshProUGUI>();

            // 确保 anchor 与 Canvas pivot 对齐（默认中心），这样 anchoredPosition 就是局部坐标
            if (_rectTransform != null)
            {
                _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                _rectTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }

        /// <summary>
        /// 初始化飘字内容和位置
        /// </summary>
        /// <param name="anchoredPos">Canvas 下的 anchoredPosition</param>
        /// <param name="info">伤害信息</param>
        public void Init(Vector2 anchoredPos, DamageInfo info)
        {
            if (_tmpText == null) return;

            // 随机偏移（像素），让同一次多段伤害不重叠
            float offsetX = Random.Range(-20f, 20f);
            float offsetY = Random.Range(-10f, 10f);
            _startPos = anchoredPos + new Vector2(offsetX, offsetY);
            _rectTransform.anchoredPosition = _startPos;

            // 伤害数值
            _tmpText.text = info.finalDamage.ToString();

            // 颜色（根据伤害类型）
            _baseColor = GetDamageColor(info.damageEffectData);
            _tmpText.color = _baseColor;

            // 启动计时
            _timer = FadeTime;
        }

        void Update()
        {
            // 上浮：修改 anchoredPosition（Canvas 局部坐标）
            _rectTransform.anchoredPosition += Vector2.up * UpSpeed * Time.deltaTime;

            // 淡出：线性递减 alpha
            _timer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(_timer / FadeTime);
            _tmpText.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, alpha * _baseColor.a);

            // 时间到，销毁
            if (_timer <= 0f)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 根据伤害类型返回颜色
        /// </summary>
        private Color GetDamageColor(DamageEffectData data)
        {
            if (data == null) return new Color(1f, 0.25f, 0.25f); // 默认红色

            switch (data.damageType)
            {
                case DamageType.Physical: return new Color(1f, 0.25f, 0.25f); // 红
                case DamageType.Magic: return new Color(0.3f, 0.6f, 1f);     // 蓝
                case DamageType.True: return new Color(1f, 0.85f, 0f);       // 金
                default: return Color.white;
            }
        }
    }
}
