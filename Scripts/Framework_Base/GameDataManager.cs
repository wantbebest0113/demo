using System.Collections.Generic;
using Framework_Base;
using UnityEngine;
using _Skill;
using Buff;
using Item;
using System.Collections;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.AddressableAssets;
using Dialogue;
using Quest;

public class GameDataManager : BaseManager<GameDataManager>
{
    private GameDataManager() { }

    #region 技能基础配置
    private Dictionary<int, SkillData> _skillDataDic=new Dictionary<int, SkillData>();

    /// <summary>
    /// 从AB包/Addressables加载技能配置表
    /// </summary>
    public IEnumerator LoadSkillData()
    {
        AsyncOperationHandle<SkillDataList> handle = Addressables.LoadAssetAsync<SkillDataList>("SkillDataList");
        yield return handle;
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
           SkillDataList skillDataList = handle.Result;
           if(skillDataList != null && skillDataList. skillDataList != null && skillDataList. skillDataList.Count > 0)
           {
               foreach (var skillData in skillDataList.skillDataList)
               {
                   _skillDataDic.Add(skillData.id, skillData);
               }
               Debug.Log("【技能数据加载完成】字典数量：" + _skillDataDic.Count);
               Debug.Log("【验证1001数据】" + _skillDataDic[1001]);
           }
           else
           {
               Debug.LogError("技能数据列表为空");
           }
        }
    }

    /// <summary>
    /// 根据ID获取技能基础数据
    /// </summary>
    public SkillData GetSkillData(int id)
    {
        if(_skillDataDic.ContainsKey(id))
        {
            return _skillDataDic[id];
        }
        else
        {
            Debug.LogError("技能ID不存在：" + id);
            return null;
        }
    }

    /// <summary>
    /// 获取全部技能配置
    /// </summary>
    public List<SkillData> GetAllSkillData()
    {
        return null;
    }

    /// <summary>
    /// 释放技能配置
    /// </summary>
    public void ClearSkillData()
    {
    }
    #endregion

    #region Buff基础配置
    private Dictionary<int, BuffData> _buffDataDic=new Dictionary<int, BuffData>();

    /// <summary>
    /// 从AB包/Addressables加载Buff配置表
    /// </summary>
    public IEnumerator LoadBuffData()
    {
        AsyncOperationHandle<BuffDataList> handle = Addressables.LoadAssetAsync<BuffDataList>("BuffDataList");
        yield return handle;
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            BuffDataList buffDataList = handle.Result;
            if(buffDataList != null && buffDataList.buffDataList != null && buffDataList.buffDataList.Count > 0)
            {
                foreach (var buffData in buffDataList.buffDataList)
                {
                    _buffDataDic.Add(buffData.buffID, buffData);
                }
                Debug.Log("【Buff数据加载完成】字典数量：" + _buffDataDic.Count);
                Debug.Log("【验证1001数据】" + _buffDataDic[1001]);
            }
            else
            {
                Debug.LogError("Buff数据列表为空");
            }
        }
    }

    /// <summary>
    /// 根据ID获取Buff基础数据
    /// </summary>
    public BuffData GetBuffData(int id)
    {
        if(_buffDataDic.ContainsKey(id))
        {
            return _buffDataDic[id];
        }
        else
        {
            Debug.LogError("BuffID不存在：" + id);
            return null;
        }
    }

    /// <summary>
    /// 获取全部Buff配置
    /// </summary>
    public List<BuffData> GetAllBuffData()
    {
        return null;
    }

    /// <summary>
    /// 释放Buff配置
    /// </summary>
    public void ClearBuffData()
    {
    }
    #endregion

    #region 道具ItemData基础配置
    private Dictionary<int, Itemdata> _itemDataDic=new Dictionary<int, Itemdata>();

    /// <summary>
    /// 从AB包/Addressables加载道具配置表
    /// </summary>
    public IEnumerator LoadItemData()
    {
        AsyncOperationHandle<ItemDataList> handle = Addressables.LoadAssetAsync<ItemDataList>("ItemDataList");
        yield return handle;
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            ItemDataList itemDataList = handle.Result;
            if(itemDataList != null && itemDataList.itemDataList != null && itemDataList.itemDataList.Count > 0)
            {
                foreach (var itemData in itemDataList.itemDataList)
                {
                    _itemDataDic.Add(itemData.id, itemData);
                }
                Debug.Log("【道具数据加载完成】字典数量：" + _itemDataDic.Count);
                Debug.Log("【验证1001数据】" + _itemDataDic[1001]);
            }
            else
            {
                Debug.LogError("道具数据列表为空");
            }
        }
    }

    /// <summary>
    /// 根据ID获取道具基础数据
    /// </summary>
    public Itemdata GetItemData(int id)
    {
        if(_itemDataDic.ContainsKey(id))
        {
            return _itemDataDic[id];
        }
        else
        {
            Debug.LogError("道具ID不存在：" + id);
            return null;
        }
    }

    /// <summary>
    /// 获取全部道具配置
    /// </summary>
    public List<Itemdata> GetAllItemData()
    {
        return null;
    }

    /// <summary>
    /// 释放道具配置
    /// </summary>
    public void ClearItemData()
    {
    }
    #endregion
    //对话Dialogue
    private Dictionary<int, DialogueData> _dialogueDataDic=new Dictionary<int, DialogueData>();
    public IEnumerator LoadDialogueData()
    {
        AsyncOperationHandle<DialogueDataList> handle = Addressables.LoadAssetAsync<DialogueDataList>("1_DialogueDataList");
        yield return handle;
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            DialogueDataList dialogueDataList = handle.Result;
            if(dialogueDataList != null && dialogueDataList.dialogueDataList != null && dialogueDataList.dialogueDataList.Count > 0)
            {
                foreach (var dialogueData in dialogueDataList.dialogueDataList)
                {
                    _dialogueDataDic.Add(dialogueData.dialogueID, dialogueData);
                }
                Debug.Log("【对话数据加载完成】字典数量：" + _dialogueDataDic.Count);
                Debug.Log("【验证1001数据】" + _dialogueDataDic[1001]);
            }
            else
            {
                Debug.LogError("对话数据列表为空");
            }
        }
    }
    public DialogueData GetDialogueData(int id)
    {
        if(_dialogueDataDic.ContainsKey(id))
        {
            return _dialogueDataDic[id];
        }
        else
        {
            Debug.LogError("对话ID不存在：" + id);
            return null;
        }
    }
    //任务配置
    private Dictionary<int, QuestData> _questDataDic=new Dictionary<int, QuestData>();

    public object QuestManager { get; internal set; }


    public IEnumerator LoadQuestData()
    {
        AsyncOperationHandle<QuestDataList> handle = Addressables.LoadAssetAsync<QuestDataList>("1_QuestDataList");
        yield return handle;
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            QuestDataList questDataList = handle.Result;
            if(questDataList != null && questDataList.questDataList != null && questDataList.questDataList.Count > 0)
            {
                foreach (var questData in questDataList.questDataList)
                {
                    _questDataDic.Add(questData.questID, questData);
                }
                Debug.Log("【任务数据加载完成】字典数量：" + _questDataDic.Count);
                Debug.Log("【验证1001数据】" + _questDataDic[1001]);
            }
            else
            {
                Debug.LogError("任务数据列表为空");
            }
        }
    }
    public QuestData GetQuestData(int id)
    {
        if(_questDataDic.ContainsKey(id))
        {
            return _questDataDic[id];
        }
        else
        {
            Debug.LogError("任务ID不存在：" + id);
            return null;
        }
    }
}
