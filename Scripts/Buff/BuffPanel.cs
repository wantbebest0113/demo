using System.Collections;
using System.Collections.Generic;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;
namespace Buff
{
    public class BuffPanel : BasePanel
    {
        public Transform content;//存放buff图标的父物体
        public GameObject buffIconPrefab;//buff图标预制体
        public GameObject _player;//主角游戏对象
        public List<BuffItemCell> currentBuffs = new List<BuffItemCell>();//当前显示的buff列表
        private BuffHandler _buffHandler; // 缓存 BuffHandler，避免 Hideme 时依赖 _player
        public override void Hideme()
        {
            //找到主角色的BuffHandler组件，取消订阅OnBuffAdded、OnBuffRemoved事件
            if (_buffHandler != null)
            {
                _buffHandler.AddBuffEvent -= OnBuffAdded;
                _buffHandler.RemoveBuffEvent -= OnBuffRemoved;
                _buffHandler = null;
            }
            else
            {
                Debug.LogWarning("BuffPanel.Hideme: _buffHandler 为 null，可能是 _player 已被销毁或未正确初始化");
            }
            //销毁content下所有的buff图标预制体
            ClearCells();
        }

        public override void Showme()
        {
            _player = LevelManager.Instance.CurrentPlayer;
            if (_player == null)
            {
                Debug.LogError("BuffPanel: 当前没有主角对象，无法显示Buff信息");
                return;
            }

            _buffHandler = _player.GetComponent<BuffHandler>();
            if (_buffHandler == null)
            {
                Debug.LogError("BuffPanel: 主角对象上没有BuffHandler组件，无法显示Buff信息");
                return;
            }

            int buffCount = _buffHandler.GetBuffs()?.Count ?? 0;
            Debug.Log($"[BuffPanel] Showme: 主角={_player.name}, 已有buff数量={buffCount}");

            // 防御性先取消再订阅，防止重复注册
            _buffHandler.AddBuffEvent -= OnBuffAdded;
            _buffHandler.AddBuffEvent += OnBuffAdded;
            _buffHandler.RemoveBuffEvent -= OnBuffRemoved;
            _buffHandler.RemoveBuffEvent += OnBuffRemoved;

            // 如果已经加载过，直接初始化，避免重复异步加载
            if (buffIconPrefab != null)
            {
                Debug.Log("[BuffPanel] buffIconPrefab 已缓存，直接 Init");
                Init();
                return;
            }

            AssetBundleManager.Instance.LoadAssetsAsync<GameObject>("BuffItemCell", (prefab) =>
            {
                if (prefab.Result == null)
                {
                    Debug.LogError("[BuffPanel] AssetBundleManager 返回的 prefab 回调为 null！");
                    return;
                }
                buffIconPrefab = prefab.Result;
                if (buffIconPrefab == null)
                {
                    Debug.LogError("[BuffPanel] buffIconPrefab 加载结果为 null，请检查 AB 包 key 'BuffItemCell' 是否存在！");
                    return;
                }
                int currentBuffCount = _buffHandler != null ? _buffHandler.GetBuffs().Count : 0;
                Debug.Log($"[BuffPanel] buffIconPrefab 加载成功，开始 Init，当前已有 {currentBuffCount} 个buff");
                Init();
            });
        }
        //做一个初始化，万一角色身上存在buff了，打开界面时也能显示出来
        public void Init()
        {
            if (_buffHandler == null)
            {
                Debug.LogWarning("[BuffPanel] Init: _buffHandler 为 null，跳过初始化");
                return;
            }

            var buffs = _buffHandler.GetBuffs();
            Debug.Log($"[BuffPanel] Init: 开始遍历已有buff，数量={buffs.Count}");
            int validCount = 0;
            foreach (var buff in buffs)
            {
                if (buff == null)
                {
                    Debug.LogWarning("[BuffPanel] Init: 遇到一个 null buff，跳过");
                    continue;
                }
                if (buff.IsExpired)
                {
                    Debug.Log($"[BuffPanel] Init: buff {buff.buffData?.buffName} 已过期，跳过");
                    continue;
                }
                OnBuffAdded(buff);
                validCount++;
            }
        }
        public void OnBuffAdded(BuffExample buff)
        {
            if (buffIconPrefab == null)
            {
                Debug.LogWarning($"[BuffPanel] OnBuffAdded: buffIconPrefab 为 null，跳过创建 (buff={(buff?.buffData?.buffName ?? "null")})");
                return;
            }
            if (buff == null || buff.buffData == null)
            {
                Debug.LogWarning("[BuffPanel] OnBuffAdded: 收到无效的 buff 数据");
                return;
            }

            Debug.Log($"[BuffPanel] OnBuffAdded: 实例化 {buff.buffData.buffName}(ID:{buff.buffData.buffID}) 的图标");

            GameObject iconObj = Instantiate(buffIconPrefab, content);
            BuffItemCell cell = iconObj.GetComponent<BuffItemCell>();
            if (cell != null)
            {
                cell.Setup(buff);
                currentBuffs.Add(cell);
                Debug.Log($"[BuffPanel] OnBuffAdded: {buff.buffData.buffName} 图标创建完成，currentBuffs.Count={currentBuffs.Count}");
            }
            else
            {
                Debug.LogError("[BuffPanel] OnBuffAdded: buffIconPrefab 上没有 BuffItemCell 组件");
            }
        }
        public void OnBuffRemoved(BuffExample buff)
        {
            //找到content下所有的buff图标预制体，找到那个图标对应的buffData.buffID与传入的buffData.buffID相同的预制体，销毁它
            if (buff == null || buff.buffData == null) return;

            for (int i = currentBuffs.Count - 1; i >= 0; i--)
            {
                var cell = currentBuffs[i];
                if (cell == null) continue;
                if (cell.Buff != null && cell.Buff.buffData != null
                    && cell.Buff.buffData.buffID == buff.buffData.buffID)
                {
                    Destroy(cell.gameObject);
                    currentBuffs.RemoveAt(i);
                }
            }
        }
        /// <summary>
        /// 清空所有已创建的 Buff 图标
        /// </summary>
        private void ClearCells()
        {
            foreach (var cell in currentBuffs)
            {
                if (cell != null)
                {
                    Destroy(cell.gameObject);
                }
            }
            currentBuffs.Clear();
        }
    }
}

