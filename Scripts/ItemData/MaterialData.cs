using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Item
{
    [CreateAssetMenu(fileName = "MaterialData", menuName = "GameData/MaterialData")]
    public class MaterialData : Itemdata
    {
        //材料类型
        public MaterialType Materialtype;
    }
    public enum MaterialType
    {
        Common
    }
}
