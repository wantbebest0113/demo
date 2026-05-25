using System.Collections;
using System.Collections.Generic;
using Dialogue;
using Framework_Base;
using UnityEngine;
using UnityEngine.UI;

public class DialogueOptionButton : MonoBehaviour
{
    public DialogueOption option;
    public Button button;
    public Text optionText;
    public void Setup(DialogueOption option)
    {
        this.option = option;
        button.onClick.AddListener(() =>
        {
            DialogueManager.Instance.SelectOption(option);
        });
        if (optionText != null)
        {
            optionText.text = option.optionText;
        }
        
    }
}
