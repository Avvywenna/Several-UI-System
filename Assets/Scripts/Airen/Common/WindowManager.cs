using System;
using System.Collections;
using System.Collections.Generic;
using Airen.Asset;
using Airen.UI;
using UnityEngine;

namespace Airen.Common
{
    public class WindowManager : MonoSingleton<WindowManager>
    {
        private Dictionary<WindowLayer, WindowLayerEntity> _layers;
        private Dictionary<WindowName, Coroutine> _coroutines;

        private List<UIBaseWindow> _windows;
        private UIBaseWindow _top;
        private Transform _root;
        
        private void Awake()
        {
            _windows ??= new List<UIBaseWindow>();
            _coroutines = new Dictionary<WindowName, Coroutine>();
            RootInitial();
            LayerInitial();
        }

        private void Start()
        {
            // 测试
            OpenWindow(WindowName.BagWindow);
        }

        private void PushWindow(UIBaseWindow window)
        {
            _windows.Add(window);
            _top = window;
        }

        private void OnWindowOpen(UIBaseWindow window)
        {
            PushWindow(window);
            if (_layers.TryGetValue(window.Layer, out var layer))
            {
                layer.AddChild(window.transform);
            }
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
        
        
        public void OpenWindow(WindowName windowName)
        {
            if(_coroutines.ContainsKey(windowName)) return;
            var co= StartCoroutine(OpenWindowCoroutine(windowName));
            _coroutines[windowName] = co;
        }

        private void OnWindowCreated(GameObject obj)
        {
            if(obj == null) return;
            if (obj.TryGetComponent<UIBaseWindow>(out var window))
            {
                OnWindowOpen(window);
            }
        }

        private IEnumerator OpenWindowCoroutine(WindowName windowName)
        {
            var config = WindowRegistry.Get(windowName);
            if (config == null)
            {
                OnCoroutineFinished(windowName);
                yield break;
            }
            
            var awaiter = AssetManager.Instance.GetGameObjectAsync(config.Res);
            yield return awaiter;
            
            OnWindowCreated(awaiter.Result);
            OnCoroutineFinished(windowName);
        }

        private void OnCoroutineFinished(WindowName windowName)
        {
            _coroutines.Remove(windowName);
        }

        public void CloseWindow(WindowName windowName)
        {
            
        }
        
        private void OnDestroy()
        {
            _windows.Clear();
        }
    }
}