using System.Collections.Generic;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Dialogue
{
    /// <summary>
    /// 对话面板 —— 继承 BasePanel，显示当前节点的说话者、文本和选项按钮
    /// </summary>
    public class DialoguePanel : BasePanel
    {
        [Header("UI引用")]
        public Image speakerImage;             // 说话者头像
        public Text speakerNameText;            // 说话者名称文本
        public Text dialogueText;               // 对话内容文本
        public Transform optionsParent;         // 选项按钮父物体
        public GameObject optionButtonPrefab;   // 选项按钮预制体
        public List<DialogueOption> currentOptions=new List<DialogueOption>();   // 当前节点的选项列表
        public DialogueNode currentNode;           // 当前节点数据

        public override void Showme()
        {
            currentNode = DialogueManager.Instance.GetCurrentNode();
            Setup();
            //订阅改变节点
            DialogueManager.Instance.OnNodeChanged += OnNodeChanged;
        }

        public override void Hideme()
        {
            // TODO: 隐藏面板，取消订阅事件
            DialogueManager.Instance.OnNodeChanged -= OnNodeChanged;
        }

        public void Setup()
        {
            //重新换头像（异步）
            AssetBundleManager.Instance.LoadAssetsAsync<Sprite>(currentNode.speakerSpritePath, (sprite) =>
            {
                if (speakerImage != null)
                {
                    speakerImage.sprite = sprite.Result;
                }
            });
            //重新换文本
            if (dialogueText != null)
            {
                dialogueText.text = currentNode.text;
            }
            //重新生成选项按钮
            foreach (Transform child in optionsParent)
            {
                Destroy(child.gameObject);
            }
            //生成按钮实例化
            if (optionButtonPrefab != null)
            {
                for (int i = 0; i < currentNode.options.Count; i++)
                {
                    var optionData = currentNode.options[i];
                    var optionGO = Instantiate(optionButtonPrefab, optionsParent);
                    var optionButton = optionGO.GetComponent<DialogueOptionButton>();
                    if (optionButton != null)
                    {
                        optionButton.Setup(optionData);
                    }
                }
            }
            
        }
        //改变节点函数
        public void OnNodeChanged(DialogueNode newNode)
        {
            if(currentNode==newNode) return; //如果节点没有改变则不刷新
            currentNode = newNode;
            Setup();
        }
    }
}
