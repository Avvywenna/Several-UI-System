using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Airen.Asset;
using Airen.UI;
using NUnit.Framework;
using UnityEngine;

namespace Airen.Common
{
    public class WindowManager : MonoSingleton<WindowManager>
    {
        private Dictionary<WindowLayer, WindowLayerEntity> _layers;
        private List<BaseWindow> _windows;
        private BaseWindow _top;
        private Transform _root;
        private void Awake()
        {
            _windows ??= new List<BaseWindow>();
            RootInitial();
            LayerInitial();
        }

        private void Start()
        {
            OpenWindow(WindowName.HomeWindow);
        }

        private void PushWindow(BaseWindow window)
        {
            _windows.Add(window);
            _top = window;
        }

        private void OnWindowOpen(BaseWindow window)
        {
            window.OnOpen();
        }

        private void PopWindow()
        {
            _windows.Remove(_top);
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

        private async Task OpenWindowAsync(WindowName windowName)
        {
            var config = WindowRegistry.Get(windowName);
            if (config == null) return;
            
            var go = await AssetManager.Instance.GetGameObjectAsync(config.Res);
            if (go == null) return;
            
            if (_layers.TryGetValue(config.Layer, out var layer))
            {
                layer.AddChild(go.transform);
                if (go.TryGetComponent<BaseWindow>(out var window))
                {
                    PushWindow(window);
                    OnWindowOpen(window);
                }
            }
            else
            {
                AssetManager.Instance.ReleaseInstance(go);
            }

        }

        public void OpenWindow(WindowName windowName)
        {
            OpenWindowAsync(windowName);
        }

        private void OnDestroy()
        {
            _windows.Clear();
        }
    }
}