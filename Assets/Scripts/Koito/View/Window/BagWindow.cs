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
        [AutoBind] private BagItemView _item;

        private float _cellX, _cellY;
        private List<BagItemView> _itemViews;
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
                // _tabGroupView.TabSelected(1);
            }
        }

        private void OnTabChanged(int id)
        {
            List<ItemViewData> viewDatas;
            if (id == 1)
            {
                viewDatas = ModelManager.BagModelIns.GetItemsByType(EnumItemType.Drink);
            }
            else if (id == 2)
            {
                viewDatas = ModelManager.BagModelIns.GetItemsByType(EnumItemType.Food);
            }
            else
            {
                viewDatas = new List<ItemViewData>();
            }
            
            RefreshData(viewDatas);
        }

        private BagItemView CreateItemView() // 简单的克隆
        {
            var obj = Instantiate(_item.gameObject);
            return obj.GetComponent<BagItemView>();
        }

        private void InitViewItems(int itemCount)
        {
            _itemViews ??= new List<BagItemView>(itemCount);
            _cellX = _item.RectWidth + 20;
            _cellY = _item.RectHeight + 20;
            for (var i = _itemViews.Count; i < itemCount; i++)
            {
                if (i == 0)
                {
                    _itemViews.Add(_item);
                    continue;
                }
                
                _itemViews.Add(CreateItemView());
            }

            for (var i = 0; i < _itemViews.Count; i++)
            {
                var item = _itemViews[i];
                if (i < itemCount)
                {
                    item.SetActive();
                }
                else
                {
                    item.SetInactive();
                }
            }
        }

        private void BindItem(int index, BagItemView item, ItemViewData data)
        {
            item.BindData(data);
            
            var xIdx = index % 4;
            var yIdx = index / 4;
            item.transform.SetParent(_content.transform);
            item.transform.localScale = Vector3.one;
            item.rectTransform.anchoredPosition3D = new Vector3(xIdx * _cellX, - yIdx * _cellY, 0);
        }
        
        private void RefreshData(List<ItemViewData> viewData)
        {
            InitViewItems(viewData.Count);
            for (var i = 0; i < viewData.Count; i++)
            {
                var data = viewData[i];
                var item =  _itemViews[i];
                if (data != null && item != null)
                {
                    BindItem(i, item, data);
                }
            }
            
            var row = viewData.Count / 4;
            _content.sizeDelta = new Vector2( 4 * _cellX, row * _cellY);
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