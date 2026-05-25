using UnityEngine;
using _Unit;
using Effect_Fight;
using Framework_Base;
using Framework_Base.UI;

namespace Tool
{
    /// <summary>
    /// 伤害飘字管理器 —— 2D UGUI 版本
    /// 参考风格：简单直接，预制体由 Resources/UI/DamagePopup 加载，用户自行组装
    /// </summary>
    public static class DamagePopupManager
    {
        public static GameObject TextPrefab;

        /// <summary>
        /// 显示伤害飘字（通过目标 Transform）
        /// </summary>
        public static void ShowDamage(Transform target, DamageInfo info)
        {
            if (target == null || info == null) return;
            if (info.finalDamage <= 0) return;

            // 在目标头顶略上方生成
            Vector3 worldPos = target.position + Vector3.up * 0.3f;
            ShowDamage(worldPos, info);
        }

        /// <summary>
        /// 显示伤害飘字（通过世界坐标）
        /// </summary>
        public static void ShowDamage(Vector3 worldPos, DamageInfo info)
        {
            if (info == null || info.finalDamage <= 0) return;

            // 懒加载预制体
            if (TextPrefab == null)
            {
                TextPrefab = Resources.Load<GameObject>("UI/DamagePopup");
            }
            if (TextPrefab == null)
            {
                Debug.LogError("[DamagePopupManager] 预制体未找到，请在 Resources/UI/ 目录下放置名为 'DamagePopup' 的预制体。");
                return;
            }

            // 世界坐标 → Canvas 局部坐标
            Vector2? canvasPos = WorldToCanvasLocalPosition(worldPos);
            if (!canvasPos.HasValue) return;

            // 实例化到 Canvas 下
            GameObject go = Object.Instantiate(TextPrefab, UIManager.Instance.GetCanvas().transform);
            var popup = go.GetComponent<DamagePopup>();
            if (popup != null)
            {
                popup.Init(canvasPos.Value, info);
            }
        }

        #region 坐标转换

        /// <summary>
        /// 世界坐标 → Canvas 下的 anchoredPosition（局部坐标）
        /// </summary>
        private static Vector2? WorldToCanvasLocalPosition(Vector3 worldPos)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("[DamagePopupManager] Camera.main 为 null");
                return null;
            }

            Canvas canvas = UIManager.Instance?.GetCanvas();
            if (canvas == null)
            {
                Debug.LogError("[DamagePopupManager] Canvas 未初始化");
                return null;
            }

            if (!canvas.TryGetComponent<RectTransform>(out var canvasRect))
                return null;

            // 世界坐标 → 屏幕坐标
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
            if (screenPos.z < 0f) return null; // 在相机后方，丢弃

            switch (canvas.renderMode)
            {
                case RenderMode.ScreenSpaceOverlay:
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                            canvasRect, screenPos, null, out Vector2 p1))
                        return p1;
                    break;

                case RenderMode.ScreenSpaceCamera:
                    if (canvas.worldCamera != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                            canvasRect, screenPos, canvas.worldCamera, out Vector2 p2))
                        return p2;
                    break;

                case RenderMode.WorldSpace:
                    return canvasRect.InverseTransformPoint(worldPos);
            }

            return null;
        }

        #endregion
    }
}
