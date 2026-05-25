using System.Collections.Generic;
using UnityEngine;

namespace Item
{
    [CreateAssetMenu(fileName = "ItemDataList", menuName = "GameData/ItemDataList")]
    public class ItemDataList : ScriptableObject
    {
        public List<Itemdata> itemDataList = new List<Itemdata>();
    }
}
