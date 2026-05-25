using System;
using System.Collections;
using System.Collections.Generic;
using JsonSubTypes;
using Newtonsoft.Json;
using UnityEngine;
namespace Item
{
    [Serializable]
    [JsonConverter(typeof(JsonSubtypes), nameof(type))] // 告诉 JsonSubtypes：用 ItemType 字段区分子类
    [JsonSubtypes.KnownSubType(typeof(EquipmentData), Itemtype.Equipment)] 
    [JsonSubtypes.KnownSubType(typeof(MaterialData), Itemtype.Material)]
    [JsonSubtypes.KnownSubType(typeof(ConsumableData), Itemtype.Consumable)]
    public class Itemdata : ScriptableObject
    {
        public Itemtype type;//物品类型
        public int id;//唯一id标识符
        public string m_name;//物品名称
        public string spritePath;//物品图标路径
        public string Description;//物品描述
        public int maxCount;//最大堆叠数量
        
    }
    public enum Itemtype
    {
        Equipment,//装备
        Material,//材料
        Consumable,
    }
}

