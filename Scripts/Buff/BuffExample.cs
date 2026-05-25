using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace Buff
{
    [Serializable]
    public class BuffExample
    {
        public BuffData buffData;
        public GameObject Caster;//施加者
        public GameObject Owner;//目标
        public int CurrentStacks;
        public float CDTimer;
        public float TickTimer;
        public bool IsExpired;//已过期
        public UnityAction UpdateCDtimer;//更新剩余时间
        public UnityAction UpdateCurrentStack;//更新层数
        // 触发器字典，根据 BuffData.triggerEffects 构建
        public Dictionary<BuffTriggerType, List<BaseBuffMoudle>> triggerDict;
        public BuffExample(BuffData buffData, GameObject caster, GameObject owner, int stacks = 1)
        {
            this.buffData = buffData;
            this.Caster = caster;
            this.Owner = owner;
            this.CurrentStacks = Mathf.Min(stacks, buffData.maxStack);
            this.CDTimer = buffData.duration;
            this.TickTimer = buffData.tickInterval;
            this.IsExpired = false;
            // 【DEBUG】确认构造函数中 TickTimer 的初始化值，并做配置预检
            Debug.Log($"[BuffExample] 构造函数: buffName={buffData?.buffName}, duration={buffData?.duration}, tickInterval={buffData?.tickInterval}, maxStack={buffData?.maxStack}, TickTimer初始值={TickTimer}");
            if (buffData != null && buffData.duration > 0 && buffData.tickInterval > 0 && buffData.tickInterval >= buffData.duration)
            {
                Debug.LogError($"[BuffExample] ⚠ 配置异常：buffName={buffData.buffName} 的 tickInterval({buffData.tickInterval}) >= duration({buffData.duration})。\n" +
                               "对于单层 buff，Tick 会在触发前先过期，导致 OnTick 永远不被触发。请检查 BuffData 配置！");
            }
            // 创建触发器字典
            this.triggerDict = new Dictionary<BuffTriggerType, List<BaseBuffMoudle>>();
            if (buffData.triggerEffects != null)
            {
                foreach (var entry in buffData.triggerEffects)
                {
                    if (!triggerDict.ContainsKey(entry.triggerType))
                    {
                        triggerDict[entry.triggerType] = new List<BaseBuffMoudle>();
                    }
                    triggerDict[entry.triggerType].AddRange(entry.moudles);
                }
            }
            Trigger(BuffTriggerType.OnApply);
        }
        // 每帧调用更新（由 BuffHandler 驱动）
        public void Update(float deltaTime)
        {
            if (IsExpired) return;

            // 持续时间递减（duration <= 0 表示永久，不递减）
            if (buffData.duration > 0)
            {
                CDTimer -= deltaTime;
                UpdateCDtimer?.Invoke();
                if (CDTimer <= 0)
                {
                    // 【DEBUG】CDTimer 先到期时，记录 TickTimer 还剩多少，方便判断是不是 tickInterval >= duration 导致 Tick 永远没机会触发
                    Debug.LogWarning($"[BuffExample.Update] CDTimer <= 0，buffName={buffData?.buffName} 即将 RemoveStack。此时 TickTimer 剩余={TickTimer:F3}，CurrentStacks={CurrentStacks}");
                    // 根据 removeType 处理减层或全部移除
                    RemoveStack(1);
                    return;
                }
            }

            // Tick 处理（如果有 tickInterval > 0）
            if (buffData.tickInterval > 0)
            {
                TickTimer -= deltaTime;
                if (TickTimer <= 0)
                {
                    // 【DEBUG】确认 Tick 触发
                    Debug.Log($"[BuffExample.Update] ★ TickTimer <= 0，触发 OnTick！buffName={buffData?.buffName}");
                    // 触发 Tick 效果
                    Trigger(BuffTriggerType.OnTick);
                    TickTimer = buffData.tickInterval;
                }
            }
        }
        
        // 触发指定时机的效果
        public void Trigger(BuffTriggerType triggerType)
        {
            if (IsExpired) return;

            // 【DEBUG】确认 Trigger 被调用，以及 triggerDict 中是否存在目标类型
            bool hasKey = triggerDict.TryGetValue(triggerType, out List<BaseBuffMoudle> moudles);
            Debug.Log($"[BuffExample.Trigger] triggerType={triggerType}, hasKey={hasKey}, moudlesCount={moudles?.Count ?? 0}");

            if (hasKey)
            {
                if(moudles != null && moudles.Count > 0)
                {
                    foreach (var moudle in moudles)
                    {
                        if (moudle != null)
                        {
                            // 【DEBUG】确认具体执行了哪个模块
                            Debug.Log($"[BuffExample.Trigger] 执行模块: {moudle.GetType().Name}");
                            moudle.Apply(this);
                        }
                        else
                        {
                            Debug.LogWarning($"[BuffExample.Trigger] moudle 为 null，跳过");
                        }
                    }
                }
                else
                {
                    // 【DEBUG】key 存在但列表为空或 null，说明配置了触发时机但没有挂模块
                    Debug.LogWarning($"[BuffExample.Trigger] triggerDict 中存在 {triggerType}，但 moudles 为 null 或空列表！Tick 不会执行任何效果。");
                }
            }
            else
            {
                // 【DEBUG】triggerDict 中完全没有这个 triggerType，说明 BuffData.triggerEffects 里没有配置 OnTick
                Debug.LogWarning($"[BuffExample.Trigger] triggerDict 中不存在 {triggerType}！请检查 BuffData 的 triggerEffects 是否包含该触发时机。");
            }
        }
        private void Expire()
        {
            if(IsExpired == true) return;
            // 先触发 OnExpire 再标记过期，否则 Trigger() 会直接 return
            Trigger(BuffTriggerType.OnExpire);
            IsExpired = true;
            // 注意：此处不负责从 BuffHandler 移除，由 BuffHandler 在检测到 IsExpired=true 时处理
        }
        // 添加层数时根据 addType 处理持续时间和层数
        public void AddStack(int stacks)
        {
            if (stacks <= 0) return;
            switch(buffData.addType)
            {
                case BuffAddType.None:
                    break;
                case BuffAddType.Replace:
                    CDTimer = buffData.duration;
                    break;
                case BuffAddType.Extend:
                    CDTimer += buffData.duration;
                    break;
            }
            CurrentStacks = Mathf.Min(CurrentStacks + stacks, buffData.maxStack);
            UpdateCurrentStack?.Invoke();
            Trigger(BuffTriggerType.OnStack);
        }
        // 减少层数时根据 removeType 处理
        public void RemoveStack(int stacks)
        {
            if (stacks <= 0) return;
            switch(buffData.removeType)
            {
                case BuffRemoveType.RemoveOne:
                    CurrentStacks = Mathf.Max(0, CurrentStacks - stacks);
                    break;
                case BuffRemoveType.RemoveAll:
                    CurrentStacks = 0;
                    break;
            }
            UpdateCurrentStack?.Invoke();
            Trigger(BuffTriggerType.OnStack);
            if(CurrentStacks <= 0)
            {
                Expire();
            }
            else
            {
                CDTimer = buffData.duration;
                UpdateCDtimer?.Invoke();
            }
        }
    }
}

