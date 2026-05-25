using System;
using System.Collections;
using System.Collections.Generic;
using Bag;
using Framework_Base;
using Framework_Base.UI;
using Item;
using UnityEngine;
using UnityEngine.UI;

public class BagPanel : BasePanel
{
    public List<ItemCell> itemCells= new List<ItemCell>();
    public GameObject itemCellPrefab;
    public Transform Bagcontent;
    public ItemCell WeaponCell;
    public ItemCell HeadCell;
    public ItemCell BodyCell;
    //角色属性
    public Text Health;
    public Text defense;
    public Text attack;
    public Text magicAttack;
    public Text magicDefense;
    public override void Hideme()
    {
        
    }

    public override void Showme()
    {
        //初始化
        InitBag();
        InitEquipment();
        //对主角的事件添加
    }
    public void InitBag()
    {
        if(itemCellPrefab==null || Bagcontent == null)
        {
            Debug.LogError("请在编辑器中为BagPanel设置itemCellPrefab和Bagcontent");
            return;
        }
        // 清理已有的格子
        foreach(var cell in itemCells)
        {
            if(cell != null) Destroy(cell.gameObject);
        }
        itemCells.Clear();
        // 默认创建20个空格子
        for(int i = 0; i < 20; i++)
        {
            GameObject cellObj = Instantiate(itemCellPrefab, Bagcontent);
            ItemCell itemCell = cellObj.GetComponent<ItemCell>();
            if(itemCell != null)
            {
                BagData emptyData = new BagData();
                emptyData.index = i;
                emptyData.itemdata = null;
                emptyData.num = 0;
                itemCell.Init(emptyData);
                itemCells.Add(itemCell);
            }
            else
            {
                Debug.LogError("itemCellPrefab上缺少ItemCell组件");
            }
        }
        // 从管理器获取背包数据，按 index 赋值到对应格子
        List<BagData> bagDataList = SaveManager.Instance.GetBagDataList();
        foreach(var bagData in bagDataList)
        {
            if(bagData.index >= 0 && bagData.index < itemCells.Count)
            {
                itemCells[bagData.index].Init(bagData);
            }
            else
            {
                Debug.LogWarning($"BagData index {bagData.index} 超出格子范围");
            }
        }
    }
    public void InitEquipment()
    {
        //先从管理器获取装备的数据
        var equipmentDataList = SaveManager.Instance.GetEquipmentDataList();
        //根据数据创建装备中的物体
        if(equipmentDataList == null || equipmentDataList.Count == 0)
        {
            Debug.Log("没有装备数据，跳过装备初始化");
            return;
        }
        foreach(EquipmentData equipmentData in equipmentDataList)
        {
            switch(equipmentData.Equipmenttype)
            {
                case EquipmentType.Weapon:
                    if(WeaponCell != null)
                        WeaponCell.Init(equipmentData);
                    else
                        Debug.LogWarning("WeaponCell 未在编辑器中赋值");
                    break;
                case EquipmentType.Head:
                    if(HeadCell != null)
                        HeadCell.Init(equipmentData);
                    else
                        Debug.LogWarning("HeadCell 未在编辑器中赋值");
                    break;
                case EquipmentType.Body:
                    if(BodyCell != null)
                        BodyCell.Init(equipmentData);
                    else
                        Debug.LogWarning("BodyCell 未在编辑器中赋值");
                    break;
            }
        }
    }
    public void UpdateAtt(_Unit.Attribute attribute)
    {
        if (Health != null)
        {
            Health.text=attribute.currentHp.ToString();
        }
        if (defense!= null){
            defense.text=attribute.defense.ToString();
        }
        if (attack!= null){
            attack.text=attribute.attack.ToString();
        }
        if (magicAttack!= null){
            magicAttack.text=attribute.magicAttack.ToString();
        }
        if (magicDefense!= null){
            magicDefense.text=attribute.magicDefense.ToString();
        }
    }
}
