using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    [CreateAssetMenu(fileName = "DialogueDataList", menuName = "GameData/DialogueDataList")]
    public class DialogueDataList : ScriptableObject
    {
        public List<DialogueData> dialogueDataList = new List<DialogueData>();
    }
}
