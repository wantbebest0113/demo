using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Quest
{
    // 单个任务项UI，挂载在 questItemPrefab 上
    public class QuestCell : MonoBehaviour
    {
        [Header("UI引用")]
        public Text questNameText;
        public Text stateText;
        public Button interactButton; //查看详情

        private QuestExample quest;
        public UnityAction<QuestExample> onClick; 

        /// <summary>
        /// 初始化加载：由 QuestPanel 在生成此 Cell 时调用，传入对应任务实例
        /// </summary>
        public void Setup(QuestExample questExample)
        {
           if(questExample == null)
           {
               Debug.LogError("QuestCell Setup failed: questExample is null");
               return;
           }
           quest = questExample;
           UpdateUI();
           quest.OnQuestProgressUpdate += UpdateUI;
           if(interactButton != null)
           {
               interactButton.onClick.AddListener(() =>
               {
                     onClick?.Invoke(quest);
               });
           }
        }
        private void UpdateUI()
        {
            if (quest == null)
            {
                Debug.LogError("QuestCell UpdateUI failed: quest is null");
                return;
            }
            // 防御性检查：自身已被销毁时不操作 UI
            if (questNameText == null || stateText == null || interactButton == null)
            {
                return;
            }
            //只修改自身的显示
            questNameText.text = quest.questData.questName;
            switch (quest.questState)
            {
                case QuestState.InProgress:
                    stateText.text = "进行中";
                    interactButton.interactable = true;
                    break;
                case QuestState.Completed:
                    stateText.text = "已完成";
                    interactButton.interactable = true;
                    break;
                case QuestState.Rewarded:
                    stateText.text = "已领奖";
                    interactButton.interactable = false;
                    break;
            }
        }

        private void OnDestroy()
        {
            if (quest != null)
                quest.OnQuestProgressUpdate -= UpdateUI;
        }
    }
       
}
