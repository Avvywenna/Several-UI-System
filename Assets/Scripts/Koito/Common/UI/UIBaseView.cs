using System;
using System.Collections.Generic;
using System.Reflection;
using Koito.Common.Attributes;
using UnityEngine;

namespace Koito.Common.UI
{
    /// <summary>
    /// 基础视图脚本
    /// 对于一个抽象视图，只有基本的显示/隐藏，以及绑定数据接口
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public abstract class UIBaseView : MonoBehaviour
    {
        private bool _activeSelf;
        public bool ActiveSelf => _activeSelf;
        
        private RectTransform _rectTransform;
        
        public RectTransform rectTransform => _rectTransform;
        
        public float RectWidth => _rectTransform.rect.width;
        public float RectHeight => _rectTransform.rect.height;
        
        private void Awake() // 脚本实例化
        {
            _activeSelf = gameObject.activeSelf;
            _rectTransform = GetComponent<RectTransform>();
            AutoBind();
            OnCreate();
        }
        
        // 窗口游戏对象被创建时调用
        // 自动调用
        protected virtual void OnCreate()
        {
            
        }
        
        // 在 Start 方法中首次调用显示或隐藏逻辑
        private void FirstActiveCheck()
        {
            if (_activeSelf)
            {
                OnShow();
            }
            else
            {
                OnHide();
            }
        }

        private void Start()
        {
            FirstActiveCheck();
        }

        private void AutoBind()
        {
            var all = GetComponentsInChildren<Component>(true);
            var map = new Dictionary<string, Component>();

            foreach (var component in all)
            {
                map.TryAdd(UIHelper.CombineString(component.name, component.GetType().Name), component);
            }

            foreach (var field in GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance))
            {
                var attribute = field.GetCustomAttribute<AutoBindAttribute>();
                if (attribute == null) continue;
                
                var fieldName = attribute.Key ?? field.Name;
                var combine = UIHelper.CombineString(fieldName, field.FieldType.Name);
                if (map.TryGetValue(combine, out var component))
                {
                    field.SetValue(this, component);
                }
                else
                {
                    Debug.LogError($"[AutoBind]{name} 找不到 {fieldName} -> {field.FieldType.Name}");
                }
            }
        }
        
        // 外部可以直接调用SetActive来将视图显示
        public void SetActive()
        {
            if (_activeSelf) return;
            gameObject.SetActive(true);
            _activeSelf = true;
            OnShow();
        }
        
        public void SetInactive()
        {
            if (!_activeSelf) return;
            gameObject.SetActive(false);
            _activeSelf = false;
            OnHide();
        }
        
        // 当视图被激活时，自动调用OnShow
        protected virtual void OnShow()
        {
            
        }
        // 当视图被隐藏时，自动调用OnHide
        protected virtual void OnHide()
        {
            
        }
        
        public void SetWidth(float value)
        {
            _rectTransform.sizeDelta = new Vector2(value, RectHeight);
        }
        
        public void SetHeight(float value)
        {
            _rectTransform.sizeDelta = new Vector2(RectWidth, value);
        }

        public void SetSizeDelta(float width, float height)
        {
            _rectTransform.sizeDelta = new Vector2(width, height);
        }
    }
}