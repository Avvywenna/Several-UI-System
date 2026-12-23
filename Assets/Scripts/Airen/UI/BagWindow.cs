using System.Collections.Generic;
using UnityEngine;

namespace Airen.UI
{
    public class BagWindow : UIBaseWindow
    {
        [AutoBind] private UITabGroup _tabGroup;
        public override void OnOpen()
        {
            if (_tabGroup is not null)
            {
                var tabGroupData = new TabGroupData();
                tabGroupData.Tabs = new List<TabData>()
                {
                    new("早餐", 1),
                    new("午餐", 2),
                };
                _tabGroup.BindData(tabGroupData);
            }
        }

        public override void OnClose()
        {
            
        }
    }
}