using System.Collections.Generic;
using Koito.Common.Enum;
using Koito.Manager;
using Koito.ViewData;
using UnityEngine;

namespace Koito.Model
{
    public class BagModel
    {
        private List<int> _ids;
        
        private List<ItemViewData> _items;

        public List<ItemViewData> Items
        {
            get
            {
                if (_items == null)
                {
                    _items = new List<ItemViewData>();
                    foreach (var id in _ids)
                    {
                        var config = ConfigManager.ItemConfigHelper.GetElementById(id);
                        _items.Add(new ItemViewData(config));
                    }
                }

                return _items;
            }
        }
        public BagModel()
        {
            TestData();
        }

        private void TestData()
        {
            _ids = new List<int>()
            {
                1,2,3,4,5,6,7,8,9,8,7,6,5,4,3,2,1
            };
        }

        public List<ItemViewData> GetItemsByType(EnumItemType enumItemType)
        {
            var typeList = new List<ItemViewData>();
            foreach (var itemViewData in Items)
            {
                if (itemViewData.Config.ItemType == enumItemType)
                {
                    typeList.Add(itemViewData);
                }
            }

            return typeList;
        }
        
        
    }
}