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
            
            for (var i = 0; i < _tabViews.Count; i++)
            {
                var tab = _tabViews[i];
                if (i < count)
                {
                    tab.SetActive();
                    tab.transform.localPosition = new Vector3(layoutX, layoutY, 0);
                    if (layoutOrder == LayoutOrder.Vertical)
                    {
                        layoutY -= (tabView.RectHeight + tabSpacing);
                    }
                    else
                    {
                        layoutX += (tabView.RectWidth + tabSpacing);
                    }
                }
                else
                {
                    tab.SetInactive();
                }
            }
            
            if (layoutOrder == LayoutOrder.Horizontal)
            {
                SetWidth(layoutX);
            }
            else
            {
                SetHeight(layoutY);
            }
        }

        public void OnTabSelected(UITabView tab)
        {
            Debug.Log($"点击到 index = {tab.TabOrder}");
        }
        protected override void OnBindData(TabGroupData data)
        {
            InitTabViews(data.Tabs.Count);
            for (var i = 0; i < data.Tabs.Count; i++)
            {
                var tab = _tabViews[i];
                tab?.BindData(data.Tabs[i]);
            }
        }
    }
}