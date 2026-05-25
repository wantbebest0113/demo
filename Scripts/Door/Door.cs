using System.Collections;
using System.Collections.Generic;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;

public class Door : MonoBehaviour
{
    public string targetLevelName; // 目标关卡名称
    private void OnTriggerEnter2D(Collider2D other)
    {
       if (other.CompareTag("Player"))
        {
            //将Player置换与重生点
                var player = other.gameObject;
                player.transform.position = new Vector3(-7, 0, 0); // 重置位置到重生点（示例坐标）
            // 触发关卡切换
            UIManager.Instance.ShowPanel<LoadingPanel>(UI_Layer.Four);
            LevelManager.Instance.LoadLevel(targetLevelName,false);
            
        }
    }
}
