using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using _Unit;

namespace Item
{
    [CreateAssetMenu(fileName = "EquipmentData", menuName = "GameData/EquipmentData")]
    public class EquipmentData : Itemdata
    {
        //武器类型
        public EquipmentType Equipmenttype;
        //所带的附魔(目前只存一个，之后可以扩展)
        public int FumoId;
        //装备携带的属性加成
        public Attribute attribute;
    }
    public enum EquipmentType
    {
        Head,
        Body,
        Weapon,
    }
}
