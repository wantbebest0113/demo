using Framework_Base;
using Framework_Base.Event;
using Framework_Base.UI;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// NPC 对话入口 —— 挂载到 NPC 上，配置该 NPC 的对话数据，玩家交互时启动对话
    /// </summary>
    public class NPCDialogue : MonoBehaviour
    {
        public DialogueData dialogueData;   // 该 NPC 的对话配置
        public void StartDialogue()
        {
            //根据自己的节点启动对话
            Debug.Log("开始对话");
            DialogueManager.Instance.StartDialogue(dialogueData);
        }
        /// <summary>玩家与 NPC 交互时调用</summary>
        public void Awake()
        {
            //这里因该是多一个配置关于dataid的
            //现在因为只是一个就直接加载了
            dialogueData = GameDataManager.Instance.GetDialogueData(1001); // 假设默认对话ID为1001
            if (dialogueData == null)
            {
                Debug.LogError("未找到对话数据，无法启动对话！");
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            // 过滤：只有主角标签才响应（避免其他触发器干扰）
            if (!other.CompareTag("Player"))
                return;

            Debug.Log("玩家进入NPC范围");
            // 显示交互提示，打开交互面板
            UIManager.Instance.ShowPanel<F_Panel>(UI_Layer.Top, (panel) =>
            {
                // 将 NPC 头顶的世界坐标转换为屏幕坐标，再赋值给 UI 面板
                Vector3 worldPos = transform.position + Vector3.up * 1f;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
                panel.GetComponent<RectTransform>().position = screenPos;
            });
            EventCenter.Instance.AddEventListener(EventName.OnKey_F, StartDialogue);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            // 隐藏交互提示
            UIManager.Instance.HidePanel<F_Panel>();
            EventCenter.Instance.RemoveEventListener(EventName.OnKey_F, StartDialogue);
        }
    }
}
