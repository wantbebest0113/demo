using System.Collections.Generic;
using UnityEngine;

namespace Buff
{
    [CreateAssetMenu(fileName = "BuffDataList", menuName = "GameData/BuffDataList")]
    public class BuffDataList : ScriptableObject
    {
        public List<BuffData> buffDataList = new List<BuffData>();
    }
}
