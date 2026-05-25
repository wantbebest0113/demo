using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using Framework_Base.UI;
using Framework_Base.Event;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Framework_Base
{
    /// <summary>
    /// 关卡管理器 —— 负责场景切换、初始人物加载、关卡生命周期管理
    /// </summary>
    public class LevelManager : SingletonBase<LevelManager>
    {
        [Header("角色配置")]
        [SerializeField] private string playerAssetKey = "Player";  // Addressables / AB包中人物资源的 Key

        private bool _isLoading = false;      // 是否正在加载中（防止重复调用）
        private bool _isPlayerInit = false;   // 当前关卡是否已完成初始化（就是主角准备就绪）
        private GameObject _currentPlayer;    // 当前关卡中实例化的主角对象

        public bool IsPlayerInitialized => _isPlayerInit;
        public bool IsLoading => _isLoading;
        public GameObject CurrentPlayer => _currentPlayer;

        /// <summary>
        /// 加载关卡（包含场景 + 人物初始化）
        /// </summary>
        public void LoadLevel(string levelName,bool isAdditive=true)
        {
            if (_isLoading)
            {
                Debug.LogWarning("[LevelManager] 正在加载关卡中，请勿重复调用");
                return;
            }
            StartCoroutine(LoadLevelAsync(levelName,isAdditive));
        }

        public IEnumerator LoadLevelAsync(string levelName,bool isAdditive=true)
        {
            _isLoading = true;
            _isPlayerInit = false;

            // ---------- 步骤1：加载场景（进度 0% ~ 60%）----------
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0f, "正在准备加载场景"));
            yield return new WaitForSeconds(0.5f); // 模拟一些前置准备时间
            yield return LoadSceneAsync(levelName,isAdditive);
            yield return new WaitForSeconds(0.5f); // 场景加载完成后稍作停顿
            // ---------- 步骤3：初始化关卡内容（进度 90% ~ 100%）----------
            InitLevelContent();
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(1f, "加载完成"));
            _isLoading = false;
            _isPlayerInit = true;
        }

        #region 加载步骤

        /// <summary>
        /// 异步加载场景（AB包）
        /// </summary>
        private IEnumerator LoadSceneAsync(string sceneName,bool isAdditive)
        {
            EventCenter.Instance.EventTrigger(EventName.LoadingProgress, new LoadingProgress(0f, "正在加载场景..."));
            AsyncOperationHandle<SceneInstance> handle;
            // Addressables 异步加载场景（Additive：保留常驻场景，只添加新场景）
            if (isAdditive)
            {
                 handle = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            }
            else
            {
                 handle = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            }
            

            while (!handle.IsDone)
            {
                // PercentComplete 返回的是 Addressables 加载进度（0~1）
                float progress = handle.PercentComplete;
                EventCenter.Instance.EventTrigger(EventName.LoadingProgress,
                    new LoadingProgress(progress * 0.6f, "正在加载场景..."));
                yield return null;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[LevelManager] 场景加载失败: {sceneName}");
                yield break;
            }

            // 把新加载的场景设为活跃场景（这样后续 Instantiate 默认会创建在这个场景里）
            SceneManager.SetActiveScene(handle.Result.Scene);
        }

        /// <summary>
        /// 异步加载初始人物并实例化
        /// </summary>
        public IEnumerator LoadPlayerAsync()
        {
           AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(playerAssetKey);
            yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                GameObject playerPrefab = handle.Result;
                _currentPlayer = Instantiate(playerPrefab);
                _currentPlayer.name = playerPrefab.name; // 去掉 "(Clone)" 后缀
                Debug.Log("[LevelManager] 人物加载并实例化完成");
                //对玩家的包括hero，装备的数值以及buffhadnle装备的buff进行初始化
                _currentPlayer.GetComponent<Hero>().InitPlayer();
            }
            else
            {
                Debug.LogError($"[LevelManager] 人物资源加载失败: {playerAssetKey}");
            }
        }
        private void InitLevelContent()
        {
            
        }
        #endregion
    }
}
