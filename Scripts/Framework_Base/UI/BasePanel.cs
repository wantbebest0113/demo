using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Framework_Base.UI
{
    //所有具体UI面板的基类，只能出现一个在UImanager中字典存储
    public abstract class BasePanel : MonoBehaviour
    {
        public abstract void Showme();//加载或打开面板会调用的方法
        public abstract void Hideme();//关闭面板会调用的方法
    }
}

