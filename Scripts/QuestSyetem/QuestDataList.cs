using System.Collections.Generic;
using UnityEngine;

namespace Quest
{
    [CreateAssetMenu(fileName = "QuestDataList", menuName = "GameData/QuestDataList")]
    public class QuestDataList : ScriptableObject
    {
        public List<QuestData> questDataList = new List<QuestData>();
    }
}
