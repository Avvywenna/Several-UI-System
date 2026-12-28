using System;
using System.Collections.Generic;
using Koito.Common.Enum;
using Koito.Common.UI;
using Koito.ViewData;
using UnityEngine;

namespace Koito.View.Component
{
    public class TabGroupView : UIDataView<TabGroupData>
    {
        [SerializeField] private Transform tabRoot;
        [SerializeField] private TabView tabView;
        [SerializeField] private EnumLayoutOrder enumLayoutOrder;
        [SerializeField] private float tabSpacing;
        
        private List<TabView> _tabViews;

        public event Action<int> OnTabChanged;
        
        private TabView NewTabView(int index)
        {
            if (index == 0) return tabView;
            var go = Instantiate(tabView.gameObject, tabRoot);
            var component = go.GetComponent<TabView>();
            if (component == null)
            {
                component = go.AddComponent<TabView>();
            }

            component.OnSelected += OnTabSelected;

            return component;
        }
        
        private void InitTabViews(int count)
        {
            _tabViews ??= new List<TabView>();
            for (var i = _tabViews.Count; i < count; i++)
            {
                _tabViews.Add(NewTabView(i));
            }
            
            // 排版先随便实现一下
            var layoutX = 0f;
            var layoutY = 0f;
            
            var totalHeight = 0f;
            var totalWidth = 0f;
                       
            for (var i = 0; i < _tabViews.Count; i++)
            {
                var tab = _tabViews[i];
                if (i < count)
                {
                    tab.SetActive();
                    tab.rectTransform.anchoredPosition = new Vector2(layoutX, layoutY);
                    
                    if (enumLayoutOrder == EnumLayoutOrder.Vertical)
                    {
                        layoutY -= tabView.RectHeight + tabSpacing;
                        totalHeight += tabView.RectHeight;
                    }
                    else
                    {
                        layoutX += tabView.RectWidth + tabSpacing;
                        totalWidth += tabView.RectWidth;
                    }
                }
                else
                {
                    tab.SetInactive();
                }
            }

            if (count > 1)
            {
                var spacing = (count - 1) * tabSpacing;
                if (enumLayoutOrder == EnumLayoutOrder.Horizontal)
                {
                    totalWidth += spacing;
                }
                else
                {
                    totalHeight += spacing;
                }
            }
            
            SetSizeDelta(totalWidth, totalHeight);
        }

        private void OnTabSelected(TabView tab)
        {
            OnTabChanged?.Invoke(tab.TabId);
        }
        protected override void OnBindData(TabGroupData data)
        {
            if (data == null || data.Tabs == null)
            {
                InitTabViews(0);
                return;
            }
            
            InitTabViews(data.Tabs.Count);
            for (var i = 0; i < data.Tabs.Count; i++)
            {
                var tab = _tabViews[i];
                tab?.BindData(data.Tabs[i]);
            }
        }


        private void OnDestroy()
        {
            foreach (var tab in _tabViews)
            {
                tab.OnSelected -=  OnTabSelected;
            }
        }
    }
}