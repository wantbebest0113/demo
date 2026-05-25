using System.Collections;
using System.Collections.Generic;
using Dialogue;
using Framework_Base;
using UnityEngine;
namespace Dialogue
{
    /// <summary>
    /// 结束对话的行为 —— 选择此选项后结束当前对话
    /// </summary>
[CreateAssetMenu(fileName = "EndAction", menuName = "Dialogue/Actions/End")]
public class EndAction : DialogueAction
{
    public override void Execute()
    {
        DialogueManager.Instance.EndDialogue();
    }
}
}