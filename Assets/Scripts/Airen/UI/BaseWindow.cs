using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Airen.UI
{
    public abstract class BaseWindow : MonoBehaviour
    {
        private void Awake()
        {
            AutoBind();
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
                var fieldName = attribute?.Key ?? field.Name;
                var combine = UIHelper.CombineString(fieldName, field.FieldType.Name);
                if (map.TryGetValue(combine, out var component))
                {
                    field.SetValue(this, component);
                }
                else
                {
                    Debug.LogError($"[UIBind]{name} 找不到 {fieldName} -> {field.FieldType.Name}");
                }
            }
        }

        public abstract void OnOpen();

        public virtual void OnShow()
        {
            
        }

        public virtual void OnHide()
        {
            
        }

        public virtual void OnClose()
        {
            
        }
    }
}