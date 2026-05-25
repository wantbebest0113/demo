using UnityEngine;
using UnityEngine.UI;
using Item;
using Framework_Base;
using UnityEngine.EventSystems;
using Framework_Base.Event;
using System;

namespace Bag
{
    /// <summary>
    /// 背包格子数据载体，挂载在背包格子预制体上
    /// </summary>
    public class ItemCell : MonoBehaviour
    {
        [Header("UI References")]
        public Image itemIcon;        // 物品图标
        public Text countText;        // 堆叠数量文本
        public Image highlightImage;  // 选中高亮框
        public EventTrigger eventTrigger; // 事件触发器组件

        [Header("Data")]
        public BagData bagData;          // 背包数据载体
        public ItemCellType cellType=ItemCellType.Bag; // 格子类型
        public void Awake()
        {
            OpenEventTrigger();
        }
        /// <summary>
        /// 设置格子显示的物品并刷新UI
        /// </summary>
        public void Init(BagData bagData)
        {
            this.bagData = bagData;
            RefreshUI();
        }
        public void Init(EquipmentData equipmentData)
        {
            this.bagData = new BagData();
            this.bagData.itemdata = equipmentData;
            this.bagData.num = 1; // 装备默认数量为1
            switch (equipmentData.Equipmenttype)
            {
                case EquipmentType.Weapon:
                    // 处理武器装备
                    this.bagData.index = 0; // 假设武器格子索引为0
                     break;
                case EquipmentType.Head:
                    this.bagData.index = 1; // 假设头盔格子索引为1
                     break;
                    // 处理头盔装备
                case EquipmentType.Body:
                    // 处理身体装备
                    this.bagData.index = 2; // 假设身体格子索引为2
                     break;
            }
            RefreshUI();
        }
        /// <summary>
        /// 刷新UI
        /// </summary>
        public void RefreshUI()
        {
            if(bagData == null || bagData.itemdata == null)
            {
                // 没有物品，清空显示
                itemIcon.sprite = null;
                countText.text = "";
                highlightImage.enabled = false;
                return;
            }
            //异步加载物品图标
            AssetBundleManager.Instance.LoadAssetsAsync<Sprite>(bagData.itemdata.spritePath, (sprite) =>
            {
                itemIcon.sprite = sprite.Result;
            });
            //加载物品数量
            countText.text = bagData.num.ToString();
        }
        private void OpenEventTrigger()
    {
        if (eventTrigger != null)
        {
            eventTrigger.triggers.Clear();
            //初始化进入和离开的逻辑
            EventTrigger.Entry enter=new EventTrigger.Entry();
            enter.eventID=EventTriggerType.PointerEnter;
            enter.callback.AddListener(EnterItemCell);
            eventTrigger.triggers.Add(enter);

            EventTrigger.Entry exit = new EventTrigger.Entry();
            exit.eventID = EventTriggerType.PointerExit;
            exit.callback.AddListener(ExitItemCell);
            eventTrigger.triggers.Add(exit);

            //通过事件触发器
            EventTrigger.Entry beginDrag = new EventTrigger.Entry();
            beginDrag.eventID = EventTriggerType.BeginDrag;
            beginDrag.callback.AddListener(BeginDragItemCell);
            eventTrigger.triggers.Add(beginDrag);

            EventTrigger.Entry drag = new EventTrigger.Entry();
            drag.eventID = EventTriggerType.Drag;
            drag.callback.AddListener(DragItemCell);

             eventTrigger.triggers.Add(drag);

            EventTrigger.Entry endDrag = new EventTrigger.Entry();
            endDrag.eventID = EventTriggerType.EndDrag;
            endDrag.callback.AddListener(EndDragItemCell);

            eventTrigger.triggers.Add(endDrag);
        }
        else
        {
            Debug.LogError("没有找到EventTrigger");
        }
    }
        private void EnterItemCell(BaseEventData eventData)
        {
            //Debug.Log("进入物品");
            EventCenter.Instance.EventTrigger<ItemCell>(EventName.ItemCellEnter, this);
        }
        private void ExitItemCell(BaseEventData eventData)
        {
            //Debug.Log("离开物品");
            EventCenter.Instance.EventTrigger<ItemCell>(EventName.ItemCellExit, this);
        }
        private void BeginDragItemCell(BaseEventData eventData)
        {
            //Debug.Log("开始拖拽物品");
            EventCenter.Instance.EventTrigger<ItemCell>(EventName.ItemCellBeginDrag, this);
        }
        private void DragItemCell(BaseEventData eventData)
        {
            //Debug.Log("拖拽物品");
            EventCenter.Instance.EventTrigger<BaseEventData>(EventName.ItemCellDrag, eventData);
        }
        private void EndDragItemCell(BaseEventData eventData)
        {
            //Debug.Log("结束拖拽物品");
            EventCenter.Instance.EventTrigger<ItemCell>(EventName.ItemCellEndDrag, this);
        }
        }
        [Serializable]
        public class BagData
        {
            public int index;
            public Itemdata itemdata;
            public int num;
        }
        public enum ItemCellType
        {
            Bag,
            Equipment
         }
}
