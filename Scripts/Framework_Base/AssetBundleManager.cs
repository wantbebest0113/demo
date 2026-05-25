using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace Framework_Base
{
    //AB包加载
    public class AssetBundleManager : BaseManager<AssetBundleManager>
    {
        private AssetBundleManager() { }
        private Dictionary<string, IEnumerator> AssetsDic = new Dictionary<string, IEnumerator>();
        //异步加载ab包的方法
        public void LoadAssetsAsync<T>(string name,Action<AsyncOperationHandle<T>> callBack =null)
        {
            //存在同名不同类型的资源所以要添加类型
            string key = name + "_" + typeof(T).Name;
            AsyncOperationHandle<T> handle;
            //如果已经加载过资源了
            if (AssetsDic.ContainsKey(key))
            {
                handle=(AsyncOperationHandle<T>)AssetsDic[key];
                //判断是否加载完成了
                if (handle.IsDone)
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        //相当于同步加载
                        callBack?.Invoke(handle);
                    }
                    else
                    {
                        Debug.LogError("异步加载失败"+key);
                        AssetsDic.Remove(key);
                    }
                }
                else
                {
                    //加载资源
                    handle =Addressables.LoadAssetAsync<T>(name);
                    if(callBack != null)
                    {
                        handle.Completed += (obj) =>
                        {
                            if(obj.Status == AsyncOperationStatus.Succeeded)
                            {
                                callBack(obj);
                            }
                            else
                            {
                                Debug.LogError("异步加载失败"+key);
                                if(AssetsDic.ContainsKey(key)){AssetsDic.Remove(key);}
                            }   
                        };
                    }
                }
            }
            else
            {
                //加载资源
                handle =Addressables.LoadAssetAsync<T>(name);
                if(callBack != null)
                {
                    handle.Completed += (obj) =>
                    {
                        if(obj.Status == AsyncOperationStatus.Succeeded)
                        {
                            callBack(obj);
                        }
                        else
                        {
                            Debug.LogError("异步加载失败"+key);
                            if(AssetsDic.ContainsKey(key)){AssetsDic.Remove(key);}
                            
                        }
                    };
                }
                AssetsDic.Add(key, handle);
            }
        }
        
    }
}

