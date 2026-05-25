using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.ResourceManagement.AsyncOperations;
using Framework_Base.UI;
using Framework_Base;
using Buff;
using Framework_Base.Event;

namespace Begin
{
    /// <summary>
    /// 开始界面面板 —— 游戏主菜单，提供新游戏、继续游戏、设置、退出
    /// </summary>
    public class BeginPanel : BasePanel
    {
        [Header("按钮引用")]
        [SerializeField] private Button BeginButton;   // 开始游戏
        [SerializeField] private Button settingButton;    // 设置（预留）
        [SerializeField] private Button quitButton;       // 退出游戏

        [Header("场景配置")]
        [SerializeField] private string gameSceneName = "GameScene";  // 进入游戏的场景名

        public override void Showme()
        {
             // 先清掉旧的，再添加新的，防止重复绑定
            BeginButton.onClick.RemoveAllListeners();
            BeginButton.onClick.AddListener(OnGame);
            
            settingButton.onClick.RemoveAllListeners();
            settingButton.onClick.AddListener(OnSetting);
            
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(OnQuit);
        }

        public override void Hideme()
        {
            // 面板关闭时的清理（如有需要）
            BeginButton.onClick.RemoveListener(OnGame);
            settingButton.onClick.RemoveListener(OnSetting);
            quitButton.onClick.RemoveListener(OnQuit);
        }

        /// <summary>
        /// 检查本地是否存在唯一存档
        /// </summary>
        private bool HasSaveFile()
        {
            return true; // TODO：实现实际的存档检查逻辑，例如 File.Exists(GetSaveFilePath())
        }

        #region 按钮回调

        /// <summary>
        /// 开始新游戏
        /// </summary>
        private void OnGame()
        {
           StartCoroutine(OnGameCoroutine());
        }
        public IEnumerator OnGameCoroutine()
        {
            yield return ShowPanelAsync<LoadingPanel>(UI_Layer.Four);
            yield return LevelManager.Instance.LoadPlayerAsync();
            yield return ShowPanelAsync<BuffPanel>(UI_Layer.System);
            yield return ShowPanelAsync<SkillPanel>(UI_Layer.System);
            yield return LevelManager.Instance.LoadLevelAsync("GameScene");
            UIManager.Instance.HidePanel<BeginPanel>();
        }

        /// <summary>
        /// 等待 ShowPanel 异步加载完成（包装 UIManager 的 callback 机制）
        /// </summary>
        private IEnumerator ShowPanelAsync<T>(UI_Layer layer) where T : BasePanel
        {
            bool isDone = false;
            UIManager.Instance.ShowPanel<T>(layer, (panel) => isDone = true);
            while (!isDone) yield return null;
        }
        /// <summary>
        /// 设置（预留入口）
        /// </summary>
        private void OnSetting()
        {
            Debug.Log("[BeginPanel] 设置功能暂未实现");
            // TODO：打开设置面板
        }

        /// <summary>
        /// 退出游戏
        /// </summary>
        private void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        #endregion

        private void OnDestroy()
        {
          
        }
    }
}
