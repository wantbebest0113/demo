using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
namespace Framework_Base
{
    public abstract class BaseManager<T> where T : class//,new()
    {
        private static T instance;

        protected static readonly object lockObj = new object();

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObj)
                    {
                        if (instance == null)
                        {
                            Type type = typeof(T);
                            ConstructorInfo info = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                                                                        null,
                                                                        Type.EmptyTypes,
                                                                        null);
                            if (info != null)
                                instance = info.Invoke(null) as T;
                            else
                                Debug.LogError("BaseManager<T>:T must have a private constructor without parameters!");
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// 初始化方法 —— 子类可重写，用于协程初始化
        /// </summary>
        public virtual IEnumerator Init()
        {
            yield break;
        }
    }
}

