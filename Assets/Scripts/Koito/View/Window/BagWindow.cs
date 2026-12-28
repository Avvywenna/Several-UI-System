using System;
using System.Collections.Generic;
using Koito.Common.Attributes;
using Koito.Common.Enum;
using Koito.Common.UI;
using Koito.Manager;
using Koito.View.Component;
using Koito.ViewData;
using UnityEngine;

namespace Koito.View.Window
{
    public class BagWindow : UIBaseWindow
    {
        [AutoBind] private TabGroupView _tabGroupView;
        [AutoBind] private RectTransform _content;
        // [AutoBind] private RectTransform _content;
        
        public override void OnOpen()
        {
            if (_tabGroupView is not null)
            {
                var tabGroupData = new TabGroupData()
                {
                    Tabs = new List<TabData>()
                    {
                        new("早餐", 1),
                        new("午餐", 2),
                    }
                };
                _tabGroupView.BindData(tabGroupData);
                _tabGroupView.OnTabChanged += OnTabChanged;
            }
        }

        private void OnTabChanged(int id)
        {
            List<ItemViewData> viewDatas;
            if (id == 1)
            {
                viewDatas = ModelManager.Instance.BagModelIns.GetItemsByType(EnumItemType.Drink);
            }
            else if (id == 2)
            {
                viewDatas = ModelManager.Instance.BagModelIns.GetItemsByType(EnumItemType.Food);
            }
            else
            {
                viewDatas = new List<ItemViewData>();
            }
            
            RefreshData(viewDatas);
        }

        private void RefreshData(List<ItemViewData> viewDatas)
        {
            
        }

        public override void OnClose()
        {
            
        }

        private void OnDestroy()
        {
            _tabGroupView.OnTabChanged -= OnTabChanged;
        }
    }
}