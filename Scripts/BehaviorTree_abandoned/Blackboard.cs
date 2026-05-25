using System.Collections.Generic;

namespace BehaviorTree
{
    /// <summary>
    /// 黑板：行为树各节点间的公共数据存储区
    /// 用于在 Selector / Sequence / Action 等不同节点间共享上下文数据
    /// </summary>
    public class Blackboard
    {
        private Dictionary<string, object> data = new Dictionary<string, object>();

        /// <summary>
        /// 向黑板写入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="key">键名</param>
        /// <param name="value">数据值</param>
        public void Set<T>(string key, T value)
        {
            data[key] = value;
        }

        /// <summary>
        /// 从黑板读取数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="key">键名</param>
        /// <returns>对应数据，不存在时返回默认值</returns>
        public T Get<T>(string key)
        {
            if (data.TryGetValue(key, out object value))
            {
                return (T)value;
            }
            return default;
        }

        /// <summary>
        /// 判断黑板中是否包含指定 Key
        /// </summary>
        public bool HasKey(string key)
        {
            return data.ContainsKey(key);
        }

        /// <summary>
        /// 移除指定 Key 的数据
        /// </summary>
        public void Remove(string key)
        {
            data.Remove(key);
        }

        /// <summary>
        /// 清空黑板所有数据
        /// </summary>
        public void Clear()
        {
            data.Clear();
        }
    }
}
