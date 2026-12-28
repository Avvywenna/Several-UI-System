using System;
using Koito.Common.Attributes;
using Koito.Common.UI;
using Koito.ViewData;
using TMPro;
using UnityEngine.UI;

namespace Koito.View.Component
{
    
    
    public class TabView : UIDataView<TabData>
    {
        [AutoBind] private TextMeshProUGUI _title;
        [AutoBind] private Button _tabButton;
        
        public event Action<TabView> OnSelected;
        
        public int TabId {get; private set;}
        protected override void OnCreate()
        {
            base.OnCreate();
            _tabButton?.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            _tabButton?.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            OnSelected?.Invoke(this);
        }

        protected override void OnBindData(TabData data)
        {
            _title.SetText(data.TabName);
            TabId =  data.TabId;
        }
    }
}