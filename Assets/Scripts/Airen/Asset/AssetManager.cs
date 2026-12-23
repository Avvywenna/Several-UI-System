using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Airen.Asset
{
    [NoAutoStaticsCleanup]
    public class AssetManager
    {
        private static AssetManager _instance;

        public static AssetManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AssetManager();
                }
                return _instance;
            }
        }
        
        private AssetManager(){}
        
        private readonly Dictionary<string, AssetKeeper> _assets = new Dictionary<string, AssetKeeper>();
        private readonly Dictionary<GameObject, string> _assetPaths = new Dictionary<GameObject, string>();
        // 加载资源
        // 同步 or 异步？
        // C#异步 or 协程 or unitask

        // public async Task<GameObject> LoadAsset(string assetName)
        // {
        //     
        // }
        public async Task<GameObject> GetGameObjectAsync(string path)
        {
#if UNITY_EDITOR
            var exist = _assets.TryGetValue(path, out var keeper);
            if (!exist)
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                keeper = new AssetKeeper(path, go);
                _assets[path] = keeper;
            }
            var ins = keeper.Get();
            _assetPaths[ins] = path;
            return ins;
#endif

            
        }

        public void ReleaseInstance(GameObject go)
        {
            if (go == null) return;
            var path = _assetPaths[go];
            if (path == null) return;
            
            var keeper = _assets[path];
            keeper?.Return(go);
        }
    }
}