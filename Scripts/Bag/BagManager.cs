using System.Collections;
using System.Collections.Generic;
using Buff;
using Framework_Base;
using Framework_Base.Event;
using Framework_Base.UI;
using Item;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bag
{
    //拖拽与装备交换逻辑相关
    public class BagManager : BaseManager<BagManager>
    {
        private BagManager(){}
        public ItemCell NowSelItemCell;
        public ItemCell NowInItemCell;
        private Image DragSprite;
        private bool IsDraging;
        private GameObject DragSpritePreFab;
        public override IEnumerator Init()
        {
            EventCenter.Instance.AddEventListener<ItemCell>(EventName.ItemCellEnter, OnItemCellEnter);
            EventCenter.Instance.AddEventListener<ItemCell>(EventName.ItemCellExit, OnItemCellExit);
            EventCenter.Instance.AddEventListener<ItemCell>(EventName.ItemCellBeginDrag, OnItemCellBeginDrag);
            EventCenter.Instance.AddEventListener<BaseEventData>(EventName.ItemCellDrag, OnItemCellDrag);
            EventCenter.Instance.AddEventListener<ItemCell>(EventName.ItemCellEndDrag, OnItemCellEndDrag);
            DragSpritePreFab =Resources.Load<GameObject>("UI/DragImage");
            if(DragSpritePreFab==null)Debug.LogError("DragSpritePreFab is null");
            yield return null;  
        }
        void OnDestroy()
        {
            EventCenter.Instance.RemoveEventListener<ItemCell>(EventName.ItemCellEnter, OnItemCellEnter);
            EventCenter.Instance.RemoveEventListener<ItemCell>(EventName.ItemCellExit, OnItemCellExit);
            EventCenter.Instance.RemoveEventListener<ItemCell>(EventName.ItemCellBeginDrag, OnItemCellBeginDrag);
            EventCenter.Instance.RemoveEventListener<BaseEventData>(EventName.ItemCellDrag, OnItemCellDrag);
        }
        public void Change()
        {
            //检测交换
            if (NowSelItemCell == null)
            {
                Debug.Log("NowSelItemCell is null");
                return;
            }

            // 没有目标，或者目标就是源本身，不处理
            if (NowInItemCell == null)
            {
                Debug.Log("Change 取消：没有悬停的目标格子");
                return;
            }
            if (NowInItemCell == NowSelItemCell)
            {
                Debug.Log("Change 取消：目标就是源格子");
                return;
            }

            // 源格子必须是有物品的
            if (NowSelItemCell.bagData == null || NowSelItemCell.bagData.itemdata == null || NowSelItemCell.bagData.num <= 0)
            {
                return;
            }

            // 记录交换前装备栏的附魔 ID 集合（用于对比 Buff 变化）
            HashSet<int> preFumoIds = GetEquippedFumoIds();

            var srcType = NowSelItemCell.cellType;
            var dstType = NowInItemCell.cellType;
            bool changed = false;

            // 情况1：背包 -> 背包
            if (srcType == ItemCellType.Bag && dstType == ItemCellType.Bag)
            {
                // 先尝试堆叠，堆叠失败再交换
                if (!TryStack(NowSelItemCell, NowInItemCell))
                {
                    SwapItemData(NowSelItemCell, NowInItemCell);
                }
                changed = true;
            }
            // 情况2：背包 -> 装备（穿戴）
            else if (srcType == ItemCellType.Bag && dstType == ItemCellType.Equipment)
            {
                if (NowSelItemCell.bagData.itemdata is EquipmentData srcEquip)
                {
                    EquipmentType requiredType = GetRequiredEquipType(NowInItemCell);
                    if (srcEquip.Equipmenttype == requiredType)
                    {
                        SwapItemData(NowSelItemCell, NowInItemCell);
                        changed = true;
                    }
                    else
                    {
                        Debug.Log($"装备类型不匹配，目标格子需要 {requiredType}，但物品是 {srcEquip.Equipmenttype}");
                        return;
                    }
                }
                else
                {
                    Debug.Log("只有装备类型的物品可以放入装备栏");
                    return;
                }
            }
            // 情况3：装备 -> 背包（卸下）
            else if (srcType == ItemCellType.Equipment && dstType == ItemCellType.Bag)
            {
                // 如果目标背包格子里有物品，需确保该物品能放回当前装备栏，否则拒绝
                if (NowInItemCell.bagData != null && NowInItemCell.bagData.itemdata != null && NowInItemCell.bagData.num > 0)
                {
                    if (NowInItemCell.bagData.itemdata is EquipmentData dstEquip)
                    {
                        EquipmentType srcRequiredType = GetRequiredEquipType(NowSelItemCell);
                        if (dstEquip.Equipmenttype == srcRequiredType)
                        {
                            SwapItemData(NowSelItemCell, NowInItemCell);
                            changed = true;
                        }
                        else
                        {
                            Debug.Log($"无法卸下：目标背包中的装备 {dstEquip.Equipmenttype} 无法放回当前装备栏 {srcRequiredType}");
                            return;
                        }
                    }
                    else
                    {
                        Debug.Log("无法卸下：只能卸到空背包格或装有同类型装备的背包格");
                        return;
                    }
                }
                else
                {
                    // 目标为空，直接卸下
                    SwapItemData(NowSelItemCell, NowInItemCell);
                    changed = true;
                }
            }
            // 情况4：装备 -> 装备（替换）
            else if (srcType == ItemCellType.Equipment && dstType == ItemCellType.Equipment)
            {
                if (NowSelItemCell.bagData.itemdata is EquipmentData srcEquip)
                {
                    EquipmentType requiredType = GetRequiredEquipType(NowInItemCell);
                    if (srcEquip.Equipmenttype == requiredType)
                    {
                        SwapItemData(NowSelItemCell, NowInItemCell);
                        changed = true;
                    }
                    else
                    {
                        Debug.Log($"装备类型不匹配，目标格子需要 {requiredType}，但物品是 {srcEquip.Equipmenttype}");
                        return;
                    }
                }
                else
                {
                    // 源装备栏理论上一定存的是装备，若出现异常情况直接阻止
                    Debug.Log("装备栏源数据异常，取消交换");
                    return;
                }
            }

            if (changed)
            {
                // 对比交换前后的附魔 Buff 变化（装备栏上新增/移除的 FumoId）
                HashSet<int> postFumoIds = GetEquippedFumoIds();
                SyncBuffChanges(preFumoIds, postFumoIds);

                // 同步数据到 SaveManager 并即时保存
                SyncToSaveManager();
                Debug.Log($"Change 完成：{NowSelItemCell.name} -> {NowInItemCell.name}");
            }
        }

        /// <summary>
        /// 获取装备格子要求的装备类型
        /// </summary>
        private EquipmentType GetRequiredEquipType(ItemCell equipmentCell)
        {
            BagPanel bagPanel = UIManager.Instance.GetPanel<BagPanel>();
            if (bagPanel != null)
            {
                if (equipmentCell == bagPanel.WeaponCell) return EquipmentType.Weapon;
                if (equipmentCell == bagPanel.HeadCell) return EquipmentType.Head;
                if (equipmentCell == bagPanel.BodyCell) return EquipmentType.Body;
            }

            // 兜底：从已有数据推断
            if (equipmentCell.bagData != null)
            {
                switch (equipmentCell.bagData.index)
                {
                    case 0: return EquipmentType.Weapon;
                    case 1: return EquipmentType.Head;
                    case 2: return EquipmentType.Body;
                }
            }

            return EquipmentType.Weapon;
        }

        /// <summary>
        /// 尝试堆叠：仅适用于背包->背包，相同 ID 且目标未满时合并
        /// </summary>
        private bool TryStack(ItemCell src, ItemCell dst)
        {
            // 只处理背包格子之间的堆叠
            if (src.cellType != ItemCellType.Bag || dst.cellType != ItemCellType.Bag)
                return false;

            BagData srcData = src.bagData;
            BagData dstData = dst.bagData;

            // 源必须有效；目标为空时不堆叠，走 Swap 移动逻辑
            if (srcData == null || srcData.itemdata == null || srcData.num <= 0)
                return false;
            if (dstData == null || dstData.itemdata == null || dstData.num <= 0)
                return false;

            // ID 不同无法堆叠
            if (srcData.itemdata.id != dstData.itemdata.id)
                return false;

            int maxCount = srcData.itemdata.maxCount;
            if (maxCount <= 0) maxCount = 99;

            // 目标已满，无法堆叠
            if (dstData.num >= maxCount)
                return false;

            int canAdd = maxCount - dstData.num;   // 目标还能容纳多少
            int addCount = Mathf.Min(canAdd, srcData.num); // 实际能合并过去多少

            dstData.num += addCount;
            srcData.num -= addCount;

            // 若源被完全转移，需彻底清空物品引用，否则 RefreshUI 不会清理图标
            if (srcData.num <= 0)
            {
                srcData.num = 0;
                srcData.itemdata = null;
            }

            src.RefreshUI();
            dst.RefreshUI();

            Debug.Log($"堆叠完成：向 {dst.name} 转移了 {addCount} 个，源剩余 {srcData.num}，目标现有 {dstData.num}（上限 {maxCount}）");
            return true;
        }

        /// <summary>
        /// 交换两个格子的物品数据（保持各自 index 不变）
        /// </summary>
        private void SwapItemData(ItemCell src, ItemCell dst)
        {
            EnsureBagData(src);
            EnsureBagData(dst);

            BagData srcData = src.bagData;
            BagData dstData = dst.bagData;

            // 只交换 itemdata 和 num，index 保持不变
            Itemdata tempItem = srcData.itemdata;
            int tempNum = srcData.num;

            srcData.itemdata = dstData.itemdata;
            srcData.num = dstData.num;

            dstData.itemdata = tempItem;
            dstData.num = tempNum;

            src.RefreshUI();
            dst.RefreshUI();
            Debug.Log($"SwapItemData 完成：{src.name} <-> {dst.name}");
        }

        /// <summary>
        /// 确保格子有 BagData，如果没有则创建空数据并分配正确 index
        /// </summary>
        private void EnsureBagData(ItemCell cell)
        {
            if (cell.bagData == null)
            {
                cell.bagData = new BagData();
                cell.bagData.index = GetCellIndex(cell);
                cell.bagData.itemdata = null;
                cell.bagData.num = 0;
            }
        }

        /// <summary>
        /// 获取格子对应的索引（背包按列表位置，装备按固定规则）
        /// </summary>
        private int GetCellIndex(ItemCell cell)
        {
            BagPanel bagPanel = UIManager.Instance.GetPanel<BagPanel>();
            if (bagPanel != null)
            {
                // 背包格子
                for (int i = 0; i < bagPanel.itemCells.Count; i++)
                {
                    if (bagPanel.itemCells[i] == cell)
                        return i;
                }

                // 装备格子
                if (cell == bagPanel.WeaponCell) return 0;
                if (cell == bagPanel.HeadCell) return 1;
                if (cell == bagPanel.BodyCell) return 2;
            }

            // 保底
            if (cell.bagData != null) return cell.bagData.index;
            return 0;
        }

        /// <summary>
        /// 将当前 UI 状态同步到 SaveManager 并触发即时保存
        /// </summary>
        private void SyncToSaveManager()
        {
            BagPanel bagPanel = UIManager.Instance.GetPanel<BagPanel>();
            if (bagPanel == null)
            {
                Debug.LogError("BagPanel is null, cannot sync data to SaveManager");
                return;
            }

            // ---- 同步背包数据 ----
            List<BagData> newBagList = new List<BagData>();
            for (int i = 0; i < bagPanel.itemCells.Count; i++)
            {
                ItemCell cell = bagPanel.itemCells[i];
                if (cell != null && cell.bagData != null && cell.bagData.itemdata != null && cell.bagData.num > 0)
                {
                    BagData data = new BagData();
                    data.index = i;
                    data.itemdata = cell.bagData.itemdata;
                    data.num = cell.bagData.num;
                    newBagList.Add(data);
                }
            }

            SaveManager.Instance.GetBagDataList().Clear();
            SaveManager.Instance.GetBagDataList().AddRange(newBagList);

            // ---- 同步装备数据 ----
            List<EquipmentData> newEquipList = new List<EquipmentData>();
            TryAddEquipmentData(bagPanel.WeaponCell, newEquipList);
            TryAddEquipmentData(bagPanel.HeadCell, newEquipList);
            TryAddEquipmentData(bagPanel.BodyCell, newEquipList);

            SaveManager.Instance.GetEquipmentDataList().Clear();
            SaveManager.Instance.GetEquipmentDataList().AddRange(newEquipList);

            // ---- 即时保存到本地 ----
            SaveManager.Instance.SaveData_Bag();
            SaveManager.Instance.SaveData_Equipment();
        }

        /// <summary>
        /// 尝试将格子中的装备数据加入列表（带类型校验，防止脏数据进入存档）
        /// </summary>
        private void TryAddEquipmentData(ItemCell cell, List<EquipmentData> list)
        {
            if (cell != null && cell.bagData != null && cell.bagData.itemdata != null && cell.bagData.num > 0)
            {
                if (cell.bagData.itemdata is EquipmentData equip)
                {
                    EquipmentType requiredType = GetRequiredEquipType(cell);
                    if (equip.Equipmenttype == requiredType)
                    {
                        list.Add(equip);
                    }
                    else
                    {
                        Debug.LogWarning($"装备类型与格子不匹配：{equip.Equipmenttype} 位于 {requiredType} 格子，已跳过保存");
                    }
                }
            }
        }

        // ==================== 装备附魔 Buff 同步 ====================

        /// <summary>
        /// 获取当前装备栏上所有装备的 FumoId 集合
        /// </summary>
        private HashSet<int> GetEquippedFumoIds()
        {
            HashSet<int> ids = new HashSet<int>();
            BagPanel bagPanel = UIManager.Instance.GetPanel<BagPanel>();
            if (bagPanel == null) return ids;

            TryAddFumoId(bagPanel.WeaponCell, ids);
            TryAddFumoId(bagPanel.HeadCell, ids);
            TryAddFumoId(bagPanel.BodyCell, ids);

            return ids;
        }

        private void TryAddFumoId(ItemCell cell, HashSet<int> ids)
        {
            if (cell != null && cell.bagData != null && cell.bagData.itemdata is EquipmentData equip && equip.FumoId > 0)
            {
                ids.Add(equip.FumoId);
            }
        }

        /// <summary>
        /// 对比交换前后装备栏的 FumoId 变化，对主角 BuffHandler 进行添加/移除
        /// </summary>
        private void SyncBuffChanges(HashSet<int> pre, HashSet<int> post)
        {
            BuffHandler buffHandler = GetPlayerBuffHandler();
            if (buffHandler == null)
            {
                Debug.LogWarning("[BagManager] 未找到主角的 BuffHandler，跳过附魔 Buff 同步");
                return;
            }

            // 新增的 FumoId → 添加 Buff
            foreach (int id in post)
            {
                if (!pre.Contains(id))
                {
                    BuffData buffData = GameDataManager.Instance?.GetBuffData(id);
                    if (buffData != null)
                    {
                        buffHandler.AddBuff(buffData, buffHandler.gameObject, 1);
                        Debug.Log($"[BagManager] 装备附魔激活：{buffData.buffName} (ID:{id})");
                    }
                    else
                    {
                        Debug.LogWarning($"[BagManager] FumoId={id} 对应的 BuffData 未找到，无法添加附魔");
                    }
                }
            }

            // 移除的 FumoId → 移除 Buff
            foreach (int id in pre)
            {
                if (!post.Contains(id))
                {
                    BuffData buffData = GameDataManager.Instance?.GetBuffData(id);
                    if (buffData != null)
                    {
                        buffHandler.RemoveBuff(buffData, buffHandler.gameObject, 1);
                        Debug.Log($"[BagManager] 装备附魔移除：{buffData.buffName} (ID:{id})");
                    }
                    else
                    {
                        Debug.LogWarning($"[BagManager] FumoId={id} 对应的 BuffData 未找到，无法移除附魔");
                    }
                }
            }
        }

        /// <summary>
        /// 获取主角的 BuffHandler（通过 Hero 类型或 Player Tag）
        /// </summary>
        private BuffHandler GetPlayerBuffHandler()
        {
            Hero hero = Object.FindObjectOfType<Hero>();
            if (hero != null)
                return hero.GetComponent<BuffHandler>();

            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                return player.GetComponent<BuffHandler>();

            return null;
        }

        public void OnItemCellEnter(ItemCell itemCell)
        {
            if(itemCell==null)
            {
              Debug.Log("ItemCell is null");
              return;
            }
            NowInItemCell=itemCell;
            if (!IsDraging && itemCell.bagData != null && itemCell.bagData.itemdata != null && itemCell.bagData.num > 0)
            {
                //显示一个TipPanel
                UIManager.Instance.ShowPanel<TipPanel>(UI_Layer.Two, (panel) =>
                {
                    panel.Setup(itemCell);
                    panel.gameObject.transform.position = itemCell.transform.position;
                });
            }
        }
        public void OnItemCellExit(ItemCell itemCell)
        {
            if(itemCell==null)
            {
              Debug.Log("ItemCell is null");
              return;
            }
            NowInItemCell=null;
            //隐藏TipPanel（只对真正有物品的格子才显示过TipPanel）
            if(itemCell.bagData!=null && itemCell.bagData.itemdata!=null && itemCell.bagData.num>0)
            {
                UIManager.Instance.HidePanel<TipPanel>();
            }
        }
        public void OnItemCellBeginDrag(ItemCell itemCell)
        {
            if(itemCell==null || itemCell.bagData==null || itemCell.bagData.itemdata==null || itemCell.bagData.num<=0)
             {
              Debug.Log("ItemCell is null");
              return;
             }
            NowSelItemCell = itemCell;
            IsDraging=true;
            //点击的一瞬间其实要去隐藏TipPanel
            UIManager.Instance.HidePanel<TipPanel>();
            //异步加载一个拖拽的图片预制体，设置它的图片为当前物品的图片，并让它跟随鼠标移动
            AssetBundleManager.Instance.LoadAssetsAsync<Sprite>(itemCell.bagData.itemdata.spritePath, (sprite) =>
            {
                GameObject obj=GameObject.Instantiate(DragSpritePreFab,UIManager.Instance.GetLayer(UI_Layer.Two));
                DragSprite=obj.GetComponent<Image>();
                if(DragSprite==null)
                {
                    Debug.LogError("DragSprite is null");
                    return;
                }
                DragSprite.raycastTarget = false; // 关键：避免遮挡下方格子的射线检测
                DragSprite.sprite=sprite.Result;
            });
        }
        public void OnItemCellDrag(BaseEventData eventdata)
        {
            //跟随
            if(DragSprite == null) return;
            PointerEventData pointerData = eventdata as PointerEventData;
            RectTransform canvasRect = (RectTransform)UIManager.Instance.GetCanvas().transform;
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                pointerData.position,
                pointerData.pressEventCamera,
                out local
                );
            // 将 Canvas 本地坐标转为世界坐标直接赋值，避免 Two 层级的坐标/缩放影响
            DragSprite.transform.position = canvasRect.TransformPoint(local);
        }
        public void OnItemCellEndDrag(ItemCell itemCell)
        {
           Change();
            IsDraging=false;
            NowInItemCell=null;
            NowSelItemCell=null;
            //销毁Image
            if(DragSprite!=null)
            {
                GameObject.Destroy(DragSprite.gameObject);
            }
            DragSprite=null;
        }
        
    }
}
