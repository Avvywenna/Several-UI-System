using System;
using System.Reflection;
using UnityEngine;

namespace Airen.Common
{
    public class WindowLayerEntity : MonoBehaviour
    {
        private int _baseOrder, _stepOrder;
        public int OrderStack { get ; private set; } // 维护当前层级栈

        public void BindLayer(WindowLayer layer)
        {
            var field = typeof(WindowLayer).GetField(layer.ToString());
            var attribute = field?.GetCustomAttribute<WindowLayerAttribute>();
            if (attribute == null) return;
            _baseOrder = attribute.SortingOrder;
            _stepOrder = attribute.StepOrder;

            OrderStack = _baseOrder;
        }

        private void AddOrder()
        {
            OrderStack += _stepOrder;
        }
        
        private void RemoveOrder()
        {
            OrderStack -= _stepOrder;
        }

        public void AddChild(Transform child)
        {
            if (child.TryGetComponent<Canvas>(out var canvas))
            {
                AddOrder();
                canvas.sortingOrder = OrderStack;
            }


            if (child.TryGetComponent<RectTransform>(out var rectTransform))
            {
                rectTransform.SetParent(transform);
                rectTransform.sizeDelta = Vector2.zero;
                rectTransform.localPosition = Vector3.zero;
                rectTransform.localScale = Vector3.one;
            }
            
            
        }
    }
}