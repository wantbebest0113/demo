using System.IO;
using UnityEngine;
using System.Collections;
using Item;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using Bag; // 这行可以保留，后面扩展配置会用到
namespace Framework_Base
{
    /// <summary>
    /// 存档管理器：负责序列化/反序列化。目前负责武器和装备的数据存储
    /// </summary>
    public class SaveManager : BaseManager<SaveManager>
    {
        private SaveManager() { }
        private JsonSerializerSettings _jsonSettings = new JsonSerializerSettings
        {
            Formatting = Newtonsoft.Json.Formatting.Indented,
            NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore,
            MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore,
        };
        private static readonly string SavePath_Bag = Path.Combine(Application.streamingAssetsPath, "SaveData_Bag.json");
        private static readonly string SavePath_Equipment = Path.Combine(Application.streamingAssetsPath, "SaveData_Equipment.json");
        private List<BagData> bagDataList = new List<BagData>();
        public List<BagData> GetBagDataList()
        {
            return bagDataList;
        }
        private List<EquipmentData> equipmentDataList = new List<EquipmentData>();
        public List<EquipmentData> GetEquipmentDataList()
        {
            return equipmentDataList;
        }
        /// <summary>
        /// 保存游戏数据（只有背包与装备）到本地 JSON
        /// </summary>
        public void SaveData_Bag()
        {
            try
            {
                string json = JsonConvert.SerializeObject(bagDataList, _jsonSettings);
                File.WriteAllText(SavePath_Bag, json);
                Debug.Log("背包数据已保存到本地");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"保存背包数据失败: {e.Message}");
            }
        }
        public void SaveData_Equipment()
        {
            try
            {
                string json = JsonConvert.SerializeObject(equipmentDataList, _jsonSettings);
                File.WriteAllText(SavePath_Equipment, json);
                Debug.Log("装备数据已保存到本地");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"保存装备数据失败: {e.Message}");
            }
        }

        /// <summary>
        /// 从本地 JSON 加载游戏数据（只有背包与装备）
        /// </summary>
        public IEnumerator LoadData_Bag()
        {
            if(File.Exists(SavePath_Bag))
            {
                string json = File.ReadAllText(SavePath_Bag);
                var saveData = JsonConvert.DeserializeObject<List<BagData>>(json, _jsonSettings);
                if(saveData != null)
                {
                    bagDataList = saveData;
                    //测试
                    foreach(var item in bagDataList)
                    {
                        Debug.Log($"加载背包物品：ID={item.itemdata.id}, Name={item.itemdata.m_name}, Count={item.num}");
                    }
                }
            }
            else
            {
                bagDataList = new List<BagData>(); // 如果没有存档，初始化一个空的背包数据列表
            }
            yield return null;
        }
        public IEnumerator LoadData_Equipment()
        {
            if(File.Exists(SavePath_Equipment))
            {
                string json = File.ReadAllText(SavePath_Equipment);
                var saveData = JsonConvert.DeserializeObject<List<EquipmentData>>(json, _jsonSettings);
                if(saveData != null)
                {
                    equipmentDataList = saveData;
                    //测试
                    foreach(var equipment in equipmentDataList)
                    {
                        Debug.Log($"加载装备：ID={equipment.id}, Name={equipment.m_name}, Type={equipment.Equipmenttype}, FumoId={equipment.FumoId}");
                    }
                }
                else
                {
                    equipmentDataList = new List<EquipmentData>(); // 同样初始化一个空的装备数据列表
                }
            }
            else
            {
                equipmentDataList = new List<EquipmentData>();
            }
            yield return null;
        }
    }


}
