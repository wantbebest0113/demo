using UnityEngine;
using UnityEngine.Events;

namespace Framework_Base
{
    /// <summary>
    /// 全局 MonoBehaviour 载体 —— 用于在非 MonoBehaviour 单例中启动协程，以及分发 Update / FixedUpdate / LateUpdate 事件
    /// </summary>
    public class MonoManager : SingletonBase<MonoManager>
    {
        private event UnityAction updateEvent;
        private event UnityAction fixedUpdateEvent;
        private event UnityAction lateUpdateEvent;

        public void AddUpdateListener(UnityAction updateFun)
        {
            updateEvent += updateFun;
        }

        public void RemoveUpdateListener(UnityAction updateFun)
        {
            updateEvent -= updateFun;
        }

        public void AddFixedUpdateListener(UnityAction updateFun)
        {
            fixedUpdateEvent += updateFun;
        }

        public void RemoveFixedUpdateListener(UnityAction updateFun)
        {
            fixedUpdateEvent -= updateFun;
        }

        public void AddLateUpdateListener(UnityAction updateFun)
        {
            lateUpdateEvent += updateFun;
        }

        public void RemoveLateUpdateListener(UnityAction updateFun)
        {
            lateUpdateEvent -= updateFun;
        }

        private void Update()
        {
            updateEvent?.Invoke();
        }

        private void FixedUpdate()
        {
            fixedUpdateEvent?.Invoke();
        }

        private void LateUpdate()
        {
            lateUpdateEvent?.Invoke();
        }
    }
}
