using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using _Unit;

namespace Buff
{
    // 负责管理角色身上所有Buff的添加、移除、更新与触发
    public class BuffHandler : MonoBehaviour
    {
        [SerializeField] private List<BuffExample> buffs = new List<BuffExample>();
        private Dictionary<int, BuffExample> BuffDict = new Dictionary<int, BuffExample>();

        public UnityAction<BuffExample> AddBuffEvent;
        public UnityAction<BuffExample> RemoveBuffEvent;
        void Awake()
        {
            //测试
            //BuffData buffData=GameDataManager.Instance.GetBuffData(1001);
            //if(buffData!=null)
            {
                //AddBuff(buffData, this.gameObject, 1);
            }
        }

        void OnEnable()
        {
            // 订阅同物体上 CombatEntity 的 Buff 触发事件，把战斗事件桥接到 Buff 系统
            var combatEntity = GetComponent<CombatEntity>();
            if (combatEntity != null)
            {
                combatEntity.OnBuffTriggerRequested += TriggerBuffs;
            }
        }

        void OnDisable()
        {
            var combatEntity = GetComponent<CombatEntity>();
            if (combatEntity != null)
            {
                combatEntity.OnBuffTriggerRequested -= TriggerBuffs;
            }
        }

        void Update()
        {
            for (int i = buffs.Count - 1; i >= 0; i--)
            {
                var buff = buffs[i];
                if (buff == null) continue;
                buff.Update(Time.deltaTime);
                if (buff.IsExpired)
                {
                    RemoveBuffEvent?.Invoke(buff);
                    buffs.RemoveAt(i);
                    BuffDict.Remove(buff.buffData.buffID);
                }
            }
        }

        public void AddBuff(BuffData buffData, GameObject caster, int stacks = 1)
        {
            if (buffData == null)
            {
                Debug.LogWarning("AddBuff: buffData 为 null");
                return;
            }
            if (stacks <= 0)
            {
                Debug.LogWarning("AddBuff: stacks 必须大于 0");
                return;
            }

            if (BuffDict.TryGetValue(buffData.buffID, out BuffExample existingBuff) && existingBuff != null)
            {
                existingBuff.AddStack(stacks);
            }
            else
            {
                // 清理字典中可能存在的脏数据（key 存在但值为 null）
                if (BuffDict.ContainsKey(buffData.buffID))
                {
                    BuffDict.Remove(buffData.buffID);
                }

                BuffExample newBuff = new BuffExample(buffData, caster, gameObject, stacks);
                buffs.Add(newBuff);
                BuffDict.Add(buffData.buffID, newBuff);
                AddBuffEvent?.Invoke(newBuff);
            }
        }
        public void RemoveBuff(BuffData buffData, GameObject caster, int stacks = 1)
        {
            if (buffData == null)
            {
                Debug.LogWarning("RemoveBuff: buffData 为 null");
                return;
            }
            if (stacks <= 0)
            {
                Debug.LogWarning("RemoveBuff: stacks 必须大于 0");
                return;
            }

            if (BuffDict.TryGetValue(buffData.buffID, out BuffExample buff) && buff != null)
            {
                buff.RemoveStack(stacks);
                if (buff.IsExpired)
                {
                    // 先回调再移除，与 Update() 中的逻辑保持一致
                    RemoveBuffEvent?.Invoke(buff);
                    buffs.Remove(buff);
                    BuffDict.Remove(buffData.buffID);
                }
            }
            else
            {
                Debug.LogWarning("没有这个buff");
            }
        }

        public List<BuffExample> GetBuffs()
        {
            return buffs;
        }

        public void TriggerBuffs(BuffTriggerType triggerType)
        {
            foreach (var buff in buffs)
            {
                if (buff == null || buff.IsExpired) continue;
                buff.Trigger(triggerType);
            }
        }
    }
}
