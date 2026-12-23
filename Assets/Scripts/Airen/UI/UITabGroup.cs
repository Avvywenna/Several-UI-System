using System;
using System.Collections.Generic;
using Airen.Common;
using UnityEngine;

namespace Airen.UI
{
    public class UITabGroup : UIDataView<TabGroupData>
    {
        [SerializeField] private Transform tabRoot;
        [SerializeField] private UITabView tabView;
        [SerializeField] private LayoutOrder layoutOrder;
        [SerializeField] private float tabSpacing;
        
        private List<UITabView> _tabViews;

        public event Action<int> OnTabChanged;
        
        private UITabView NewTabView(int index)
        {
            if (index == 0) return tabView;
            var go = Instantiate(tabView, tabRoot);
            return go.GetComponent<UITabView>();
        }
        
        private void InitTabViews(int count)
        {
            _tabViews ??= new List<UITabView>();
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
                    tab.transform.localPosition = new Vector3(layoutX, layoutY, 0);
                    
                    if (layoutOrder == LayoutOrder.Vertical)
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
                if (layoutOrder == LayoutOrder.Horizontal)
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

        public void OnTabSelected(UITabView tab)
        {
            Debug.Log($"点击到 index = {tab.TabId}");
            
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
    }
}