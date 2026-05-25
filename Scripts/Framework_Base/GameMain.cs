using UnityEngine;
using UnityEngine.SceneManagement;
using Framework_Base.Event;
using Framework_Base.Input;
using Framework_Base.UI;
using System.Collections;
using Begin;
using Quest;
using Bag;
public struct LoadingProgress
    {
        public float Progress;  // 0~1 的进度值
        public string Tip;      // 提示语
        public LoadingProgress(float progress, string tip)
        {
            Progress = progress;
            Tip = tip;
        }
    }
namespace Framework_Base
{
    
    /// <summary>
    /// 游戏主入口 —— 挂在 Persistent 场景上，负责全局初始化与首场景加载
    /// </summary>
    public class GameMain : MonoBehaviour
    {
        [Header("首场景配置")]
        [SerializeField] private string firstSceneName = "Begin";   // 游戏启动后加载的第一个场景

        private bool _isInitialized = false;

        void Start()
        {
            // 防止重复初始化（例如从其他场景返回 Persistent）
            if (_isInitialized)
            {
                Debug.Log("[GameMain] 已经初始化过，跳过。");
                return;
            }

            StartCoroutine(InitCore());
        }

        /// <summary>
        /// 核心初始化流程
        /// </summary>
        private IEnumerator InitCore()
        {
            Debug.Log("[GameMain] 开始初始化...");
            bool LoadingPanelShowed = false;
            // 1. 先显示Loadingpanel
            UIManager.Instance.ShowPanel<LoadingPanel>(UI_Layer.Four, (panel) =>
            {
                LoadingPanelShowed = true;
            });
            Debug.Log("[GameMain] 显示加载界面...");
            while(LoadingPanelShowed == false)
            {
                yield return null;
            }
            Debug.Log("[GameMain] 加载界面显示完成，开始加载系统...");
            // 2. 初始化 MonoBehaviour 单例管理器（会自动创建 DontDestroyOnLoad 物体）
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0f, "正在初始化系统..."));
            yield return new WaitForSeconds(0.5f); 
            // 4. TODO：加载配置表，基于GameDataManager实现，加载完成后会触发事件通知其他系统
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0.2f, "正在初始化系统..."));
            yield return GameDataManager.Instance.LoadBuffData();
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0.3f, "正在初始化系统..."));
            yield return GameDataManager.Instance.LoadSkillData();
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0.5f, "正在初始化系统..."));
            yield return GameDataManager.Instance.LoadItemData();
            yield return GameDataManager.Instance.LoadDialogueData();
            yield return GameDataManager.Instance.LoadQuestData();
            yield return QuestManager.Instance.TextLoad();
            // 5. 加载玩家存档，基于SaveManager实现，加载完成后会触发事件通知其他系统
            yield return SaveManager.Instance.LoadData_Bag();
            yield return SaveManager.Instance.LoadData_Equipment();
            yield return BagManager.Instance.Init();
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0.8f, "正在初始化系统..."));
             yield return new WaitForSeconds(0.5f); 
            // 6. 加载首场景BeginScense
            LevelManager.Instance.LoadLevel("BeginScene");
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(1f, "正在初始化系统..."));
            UIManager.Instance.ShowPanel<BeginPanel>(UI_Layer.Three, (panel) =>
            {
                
            });
        }

        /// <summary>
        /// 供外部查询是否已完成初始化
        /// </summary>
        public bool IsInitialized => _isInitialized;
    }
}