using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework_Base
{
    //抽象类单例模式不继承MonoBehaviour
    public class SingletonBase<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T instance;
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<T>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).Name);
                        instance = go.AddComponent<T>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }

        protected virtual void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
        }

        /// <summary>
        /// 初始化方法 —— 子类可重写，用于协程或异步初始化
        /// </summary>
        public virtual void Init()
        {
        }
    }
}