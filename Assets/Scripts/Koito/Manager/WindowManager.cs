using System;
using System.Collections;
using System.Collections.Generic;
using Airen.Asset;
using Koito.Common.Enum;
using Koito.Common.UI;
using UnityEngine;

namespace Koito.Manager
{
    public class WindowManager : MonoSingleton<WindowManager>
    {
        private Dictionary<EnumWindowLayer, WindowLayerEntity> _layers;
        private Dictionary<EnumWindowName, Coroutine> _coroutines;

        private List<UIBaseWindow> _windows;
        private UIBaseWindow _top;
        private Transform _root;
        
        private void Awake()
        {
            _windows ??= new List<UIBaseWindow>();
            _coroutines = new Dictionary<EnumWindowName, Coroutine>();
            RootInitial();
            LayerInitial();
        }

        private void Start()
        {
            // 测试
            OpenWindow(EnumWindowName.BagWindow);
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
            _layers = new Dictionary<EnumWindowLayer, WindowLayerEntity>();
            foreach (EnumWindowLayer layer in Enum.GetValues(typeof(EnumWindowLayer)))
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
        
        
        public void OpenWindow(EnumWindowName enumWindowName)
        {
            if(_coroutines.ContainsKey(enumWindowName)) return;
            var co= StartCoroutine(OpenWindowCoroutine(enumWindowName));
            _coroutines[enumWindowName] = co;
        }

        private void OnWindowCreated(GameObject obj)
        {
            if(obj == null) return;
            if (obj.TryGetComponent<UIBaseWindow>(out var window))
            {
                OnWindowOpen(window);
            }
        }

        private IEnumerator OpenWindowCoroutine(EnumWindowName enumWindowName)
        {
            var config = WindowRegistry.Get(enumWindowName);
            if (config == null)
            {
                OnCoroutineFinished(enumWindowName);
                yield break;
            }
            
            var awaiter = AssetManager.Instance.GetGameObjectAsync(config.Res);
            yield return awaiter;
            
            OnWindowCreated(awaiter.Result);
            OnCoroutineFinished(enumWindowName);
        }

        private void OnCoroutineFinished(EnumWindowName enumWindowName)
        {
            _coroutines.Remove(enumWindowName);
        }

        public void CloseWindow(EnumWindowName enumWindowName)
        {
            
        }
        
        private void OnDestroy()
        {
            _windows.Clear();
        }
    }
}