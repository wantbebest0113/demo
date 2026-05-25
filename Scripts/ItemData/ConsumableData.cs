using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Item
{
    [CreateAssetMenu(fileName = "ConsumableData", menuName = "GameData/ConsumableData")]
    public class ConsumableData : Itemdata
    {
        //消耗品类型
        public ConsumableType consumabletype;
    }
    public enum ConsumableType
    {
        Upgrade
    }
}
