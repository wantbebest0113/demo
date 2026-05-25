using System.Collections;
using System.Collections.Generic;
using Item;
using UnityEngine;
using UnityEngine.UI;

public class FumoCell : MonoBehaviour
{
   public EquipmentData equipmentData;
   public void Init(EquipmentData data)
    {
        equipmentData = data;
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        
    }
}
