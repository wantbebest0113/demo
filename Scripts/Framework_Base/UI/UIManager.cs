using System.Collections;
using System.Collections.Generic;
using Framework_Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
namespace Framework_Base.UI
{
    public enum UI_Layer
    {
        Top,
        Middle,
        System,
        One,
        Two,
        Three,
        Four,
    }
    public class UIManager : BaseManager<UIManager>
    {
        private Canvas UIcanvas;
        private EventSystem eventSystem;
        private Transform Top;
        private Transform Middle;
        private Transform System;
        private Transform One;
        private Transform Two;
        private Transform Three;
        private Transform Four;
        private Dictionary<string, BasePanel> PanelDic = new Dictionary<string, BasePanel>();
        private UIManager()
        {
            //初始化 Canvas 和各层级的 Transform 引用
            //用Resources.Load加载Canvas预设，预设中包含各层级的空物体
            var canvasObj = GameObject.Instantiate(Resources.Load<GameObject>("UI_Base/UICanvas"));
            if (canvasObj == null)
            {
                Debug.LogError("无法加载UICanvas预设，请确保路径和名称正确");
                return;
            }
            UIcanvas = canvasObj.GetComponent<Canvas>();
            if (UIcanvas == null)
            {
                Debug.LogError("Canvas预设上没有Canvas组件");
                GameObject.Destroy(canvasObj);
                return;
            }
            Top = canvasObj.transform.Find("Top");
            Middle = canvasObj.transform.Find("Middle");
            System = canvasObj.transform.Find("System");
            One = canvasObj.transform.Find("One");
            Two = canvasObj.transform.Find("Two");
            Three = canvasObj.transform.Find("Three");
            Four = canvasObj.transform.Find("Four");
            GameObject.DontDestroyOnLoad(canvasObj);
            // 初始化 EventSystem
            var eventSystemObj = GameObject.Instantiate(Resources.Load<GameObject>("UI_Base/EventSystem"));
            if (eventSystemObj == null)
            {
                Debug.LogError("无法加载EventSystem预设，请确保路径和名称正确");
                return;
            }
            eventSystem = eventSystemObj.GetComponent<EventSystem>();
            if (eventSystem == null)
            {
                Debug.LogError("EventSystem预设上没有EventSystem组件");
                GameObject.Destroy(eventSystemObj);
                return;
            }
            GameObject.DontDestroyOnLoad(eventSystemObj);
        }
        //返回Canvas的层级
        public Transform GetLayer(UI_Layer layer)
        {
            switch (layer)
            {
                case UI_Layer.Top:
                    return Top;
                case UI_Layer.Middle:
                    return Middle;
                case UI_Layer.System:
                    return System;
                case UI_Layer.One:
                    return One;
                case UI_Layer.Two:
                    return Two;
                case UI_Layer.Three:
                    return Three;
                case UI_Layer.Four:
                    return Four;
            }
            Debug.LogError("UI_Layer is error");
            return null;
        }
        /// <summary>
        /// 显示面板，默认异步加载，加载完成后会调用回调函数，如果面板已经存在则直接调用回调函数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="layer"></param>
        /// <param name="callback"></param>
        /// <param name="isSync"></param>
        /// <returns></returns>
        public T ShowPanel<T>(UI_Layer layer,UnityAction<T> callback=null,bool isSync= true) where T : BasePanel
        {
            string name = typeof(T).Name;
            //如果面板已经存在就直接调用showme和callback
            if(PanelDic.ContainsKey(name))
            {
                PanelDic[name].Showme();
                callback?.Invoke(PanelDic[name] as T);
                return PanelDic[name] as T;
            }
            if (isSync)
            {
                //异步加载
                AssetBundleManager.Instance.LoadAssetsAsync<GameObject>(name, (handle) =>
                {
                    var panelObj = GameObject.Instantiate(handle.Result, GetLayer(layer));
                    var panel = panelObj.GetComponent<T>();
                    if (panel == null)
                    {
                        Debug.LogError($"加载的UI预设{name}上没有{typeof(T).Name}组件");
                        GameObject.Destroy(panelObj);
                        return;
                    }
                    PanelDic[name] = panel;
                    panel.Showme();
                    callback?.Invoke(panel);
                });
                return null;
            }
            else
            {
                //用的是Resources.Load同步加载
                var panelObj = GameObject.Instantiate(Resources.Load<GameObject>(name), GetLayer(layer));
                var panel = panelObj.GetComponent<T>();
                if (panel == null)
                {
                    Debug.LogError($"加载的UI预设{name}上没有{typeof(T).Name}组件");
                    GameObject.Destroy(panelObj);
                    return null;
                }
                PanelDic[name] = panel;
                panel.Showme();
                callback?.Invoke(panel);
            }
            return null;
        }
        public void HidePanel<T>(UnityAction<T> callback = null) where T : BasePanel
        {
            string name =typeof(T).Name;
            if (PanelDic.ContainsKey(name))
            {
                var panel = PanelDic[name];
            
                // 检查对象是否已被销毁
                if (panel == null)
                {
                    PanelDic.Remove(name);
                    return;
                }
            
                panel.Hideme();
                GameObject.Destroy(panel.gameObject);
                PanelDic.Remove(name);
            }
            else
            {
                Debug.Log($"无法隐藏UI面板: {name}");
            }
        }
        public T GetPanel<T>() where T:BasePanel
        {
            string panelname=typeof(T).Name;
            if (PanelDic.ContainsKey(panelname))
            {
                return PanelDic[panelname] as T;
            }
            return null;
        }
        public Canvas GetCanvas()
        {
            return UIcanvas;
        }
    }
}
