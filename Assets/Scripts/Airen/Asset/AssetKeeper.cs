using System.Collections.Generic;
using UnityEngine;

namespace Airen.Asset
{
    public class AssetKeeper
    {

        private int _refCount;
        private string Path { get; set; }
        private GameObject Asset { get; set; }
        
        private readonly Stack<GameObject> _stack = new Stack<GameObject>();
        
        public int RefCount => _refCount;
        
        public AssetKeeper(string path, GameObject asset)
        {
            _refCount = 0;
            Path = path;
            Asset = asset;
        }

        public GameObject Get()
        {
            var get = _stack.TryPop(out var go);
            if (!get)
            {
                go = Object.Instantiate(Asset);
            }

            _refCount++;
            return go;
        }

        public void Return(GameObject go)
        {
            _refCount--;
            _stack.Push(go);
        }
        
    }
}