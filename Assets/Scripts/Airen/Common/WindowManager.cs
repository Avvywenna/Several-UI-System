using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Airen.Asset;
using NUnit.Framework;
using UnityEngine;

namespace Airen.Common
{
    public class WindowManager : MonoSingleton<WindowManager>
    {
        private Dictionary<WindowLayer, WindowLayerEntity> _layers;
        private Transform _root;
        private void Awake()
        {
            RootInitial();
            // 初始化Layer节点
            LayerInitial();
            // 实例化layer节点并设置节点层级
        }

        private void Start()
        {
            OpenWindow(WindowName.HomeWindow);
        }

        private void RootInitial()
        {
            _root = GameObject.Find("Root").transform;
        }

        private void LayerInitial()
        {
            _layers = new Dictionary<WindowLayer, WindowLayerEntity>();
            foreach (WindowLayer layer in Enum.GetValues(typeof(WindowLayer)))
            {
                if (_layers.ContainsKey(layer))
                {
                    continue;
                }
                
                var obj = new GameObject(layer.ToString()); // 在世界空间实例化一个空物体
                var entity = obj.AddComponent<WindowLayerEntity>();
                var trans = obj.AddComponent<RectTransform>();
                entity.BindLayer(layer);
                trans.SetParent(_root);
                trans.anchorMax = Vector2.one;
                trans.anchorMin = Vector2.zero;
                
                trans.sizeDelta = Vector2.zero;
                trans.localScale = Vector3.one;
                trans.localPosition = Vector3.zero;
                _layers.Add(layer, entity);
            }
        }

        private async void OpenWindowAsync(WindowName windowName)
        {
            var config = WindowRegistry.Get(windowName);
            if (config != null)
            {
                var go = await AssetManager.Instance.GetGameObjectAsync(config.Res);
                if (go != null)
                {
                    var get = _layers.TryGetValue(config.Layer, out var layer);
                    if (get)
                    {
                        layer.AddChild(go.transform);
                    }
                }
            }
            
        }

        public void OpenWindow(WindowName windowName)
        {
            OpenWindowAsync(windowName);
        }
    }
}