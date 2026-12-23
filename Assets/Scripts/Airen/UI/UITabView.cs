using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Airen.UI
{
    
    
    public class UITabView : UIDataView<TabData>
    {
        [AutoBind] private TextMeshProUGUI _title;
        [AutoBind] private Button _tabButton;
        
        private UITabGroup _tabGroupUsed;
        
        public int TabOrder {get; private set;}
        protected override void OnCreate()
        {
            base.OnCreate();
            _tabGroupUsed = GetComponentInParent<UITabGroup>();
            _tabButton.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            _tabButton.onClick.RemoveAllListeners();
            _tabGroupUsed = null;
        }

        private void OnClick()
        {
            _tabGroupUsed?.OnTabSelected(this);
        }

        protected override void OnBindData(TabData data)
        {
            _title.SetText(data.TabName);
            TabOrder =  data.TabOrder;
        }
    }
}