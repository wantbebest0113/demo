using System.Collections;
using System.Collections.Generic;
using Framework_Base.UI;
using UnityEngine;
using UnityEngine.UI;
namespace Bag
{
    //显示物品信息的面板
    public class TipPanel : BasePanel
    {
        public ItemCell itemCell;
        public Image itemIcon;
        public Text itemName;
        public Text itemDescription;
        public Text textNum;
        public override void Hideme()
        {
            
        }
        public override void Showme()
        {
            
        }
        public void Setup(ItemCell itemCell)
        {
            this.itemCell=itemCell;
            //根据itemCell的数据来设置TipPanel的显示内容
            if(itemIcon!=null)itemIcon.sprite=itemCell.itemIcon.sprite;
            if(itemName!=null)itemName.text=itemCell.bagData.itemdata.m_name;
            if(itemDescription!=null)itemDescription.text=itemCell.bagData.itemdata.Description;
            if(textNum!=null)textNum.text="数量:"+itemCell.bagData.num.ToString();
        }
    }
}
