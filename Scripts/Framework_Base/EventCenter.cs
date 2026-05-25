using System;
using System.Collections.Generic;
using System.Linq;
using Framework_Base;
using UnityEngine;
using UnityEngine.Events;

namespace Framework_Base.Event
{
    public abstract class EventInfoBase { }

    public class EventInfo<T> : EventInfoBase
    {
        public UnityAction<T> actions;

        public EventInfo(UnityAction<T> action)
        {
            actions += action;
        }
    }

    public class EventInfo : EventInfoBase
    {
        public UnityAction actions;

        public EventInfo(UnityAction action)
        {
            actions += action;
        }
    }

    public class EventCenter : BaseManager<EventCenter>
    {
        private Dictionary<string, EventInfoBase> eventDic = new Dictionary<string, EventInfoBase>();

        private EventCenter() { }

        public void EventTrigger<T>(string eventName, T info)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (eventDic.TryGetValue(eventName, out var eventInfoBase))
            {
                if (eventInfoBase is EventInfo<T> eventInfo)
                {
                    eventInfo.actions?.Invoke(info);
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法触发");
                }
            }
        }

        public void EventTrigger(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (eventDic.TryGetValue(eventName, out var eventInfoBase))
            {
                if (eventInfoBase is EventInfo eventInfo)
                {
                    eventInfo.actions?.Invoke();
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法触发");
                }
            }
        }

        public void AddEventListener<T>(string eventName, UnityAction<T> func)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (func == null)
            {
                Debug.LogError("回调函数为空");
                return;
            }

            if (eventDic.ContainsKey(eventName))
            {
                if (eventDic[eventName] is EventInfo<T> eventInfo)
                {
                    if (eventInfo.actions != null && eventInfo.actions.GetInvocationList().Contains(func))
                    {
                        Debug.LogWarning($"事件 {eventName} 已经添加过相同的监听器，请勿重复添加");
                        return;
                    }
                    eventInfo.actions += func;
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法添加监听器");
                }
            }
            else
            {
                eventDic.Add(eventName, new EventInfo<T>(func));
            }
        }

        public void AddEventListener(string eventName, UnityAction func)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (func == null)
            {
                Debug.LogError("回调函数为空");
                return;
            }

            if (eventDic.ContainsKey(eventName))
            {
                if (eventDic[eventName] is EventInfo eventInfo)
                {
                    if (eventInfo.actions != null && eventInfo.actions.GetInvocationList().Contains(func))
                    {
                        Debug.LogWarning($"事件 {eventName} 已经添加过相同的监听器，请勿重复添加");
                        return;
                    }
                    eventInfo.actions += func;
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法添加监听器");
                }
            }
            else
            {
                eventDic.Add(eventName, new EventInfo(func));
            }
        }

        public void RemoveEventListener<T>(string eventName, UnityAction<T> func)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (func == null)
            {
                Debug.LogError("回调函数为空");
                return;
            }

            if (eventDic.TryGetValue(eventName, out var eventInfoBase))
            {
                if (eventInfoBase is EventInfo<T> eventInfo)
                {
                    eventInfo.actions -= func;

                    if (eventInfo.actions == null)
                    {
                        eventDic.Remove(eventName);
                    }
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法移除监听器");
                }
            }
            else
            {
                Debug.LogWarning($"事件 {eventName} 不存在，无法移除监听器");
            }
        }

        public void RemoveEventListener(string eventName, UnityAction func)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (func == null)
            {
                Debug.LogError("回调函数为空");
                return;
            }

            if (eventDic.TryGetValue(eventName, out var eventInfoBase))
            {
                if (eventInfoBase is EventInfo eventInfo)
                {
                    eventInfo.actions -= func;

                    if (eventInfo.actions == null)
                    {
                        eventDic.Remove(eventName);
                    }
                }
                else
                {
                    Debug.LogError($"事件 {eventName} 类型不匹配，无法移除监听器");
                }
            }
            else
            {
                Debug.LogWarning($"事件 {eventName} 不存在，无法移除监听器");
            }
        }

        public void Clear()
        {
            eventDic.Clear();
        }

        public void Clear(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError("事件名称为空");
                return;
            }

            if (eventDic.ContainsKey(eventName))
            {
                eventDic.Remove(eventName);
            }
            else
            {
                Debug.LogWarning($"事件 {eventName} 不存在，无法清空");
            }
        }
    }
}