using System.Collections.Generic;
using _Skill;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Quest
{
    public class QuestPanel : BasePanel
    {
        [Header("UI引用")]
        public Transform content;           // 任务列表父物体
        public Text questTitleText;        // 任务详情描述
        public Text questProgressText;     // 任务详情进度
        public GameObject questItemPrefab;  // 任务项预制体（需挂载QuestCell）

        private List<QuestCell> questCells = new List<QuestCell>();

        public override void Showme()
        {
            RefreshPanel();
        }

        public override void Hideme()
        {
            
        }

        // 刷新面板：根据QuestManager重新生成
        public void RefreshPanel()
        {
           List<QuestExample> quests = QuestManager.Instance.GetQuestList();
           if(quests==null || quests.Count==0)
           {
               Debug.Log("没有任何任务被触发");
               return;
           }
           if(questItemPrefab == null || content == null)
           {
               Debug.LogError("QuestPanel RefreshPanel failed: missing questItemPrefab or content reference");
               return;
           }
           foreach (var quest in quests)
           {
               GameObject cellObj = Instantiate(questItemPrefab, content);
               QuestCell cell = cellObj.GetComponent<QuestCell>();
               if (cell != null)
               {
                   cell.Setup(quest);
                   questCells.Add(cell);
                   //加入改变的事件
                    cell.onClick += RefreshSelectedQuest;
               }
               else
               {
                   Debug.LogError("QuestPanel RefreshPanel failed: questItemPrefab does not have a QuestCell component");
                   Destroy(cellObj);
               }
           }
           
        }
        // 刷新选择的任务详情
        public void RefreshSelectedQuest(QuestExample quest)
        {
            if (quest == null) return;
            if(questTitleText != null)
            {
                questTitleText.text = quest.questData.description;
            }
            if(questProgressText != null)
            {
                questProgressText.text = $"进度: {quest.currentCount}/{quest.questData.targetCount}";
            }
        }
       
    }
}
