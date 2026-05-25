using Framework_Base.UI;
using UnityEngine;

namespace Dialogue
{
    /// <summary>
    /// 对话行为：打开面板 —— 选择/进入节点时打开指定UI面板
    /// </summary>
    [CreateAssetMenu(fileName = "OpenPanelAction", menuName = "Dialogue/Action/OpenPanel")]
    public class OpenPanelAction : DialogueAction
    {
        public string panelName;    // 要打开的面板名称

        public override void Execute()
        {
            UIManager.Instance.ShowPanel<FumoPanel>(UI_Layer.Two);
        }
    }
}
