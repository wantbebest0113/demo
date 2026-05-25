using System.Collections;
using System.Collections.Generic;
using Framework_Base;
using UnityEngine;
namespace Quest
{
    public class QuestManager : BaseManager<QuestManager>
    {
        private QuestManager() { }
        private List<QuestExample> activeQuests = new List<QuestExample>();
        private Dictionary<int, QuestExample> questDictionary = new Dictionary<int, QuestExample>();
        public IEnumerator TextLoad()
        {
            //仅用于测试展示，无任何逻辑
            QuestData questData=GameDataManager.Instance.GetQuestData(1002);
            AcceptQuest(questData);
            yield return null;
        }
        public void AcceptQuest(QuestData data)
        {
            //这里应该要做这个是否已经存在任务了的检查
            if(questDictionary.ContainsKey(data.questID))
            {
                Debug.LogWarning("已经接取过该任务了，不能重复接取，任务ID：" + data.questID);
                return;
            }
            //创建一个新的QuestExample并添加到activeQuests
            QuestExample newQuest = new QuestExample(data);
            activeQuests.Add(newQuest);
            //添加到字典以便快速查找
            questDictionary.Add(data.questID, newQuest);
        }
        public void CompleteQuest(int questID)
        {
            Debug.Log("完成任务，ID：" + questID);
            //先不发放奖励，先改变状态
            if (questDictionary.ContainsKey(questID))
            {
                QuestExample questExample= questDictionary[questID];
                questExample.questState=QuestState.Rewarded;
                questExample.Invoke();
            }
        }
        public List<QuestExample> GetQuestList()
        {
            return activeQuests;
        }
        public QuestExample GetQuestByID(int id)
        {
            if(questDictionary.ContainsKey(id))
            {
                return questDictionary[id];
            }
            else
            {
                Debug.Log("没有找到对应ID的任务，ID：" + id);
                return null;
            }
        }
    }
}