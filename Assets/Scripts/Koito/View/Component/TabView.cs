using System;
using Koito.Common.Attributes;
using Koito.Common.UI;
using Koito.ViewData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Koito.View.Component
{
    
    
    public class TabView : UIDataView<TabData>
    {
        [AutoBind] private TextMeshProUGUI _title;
        [AutoBind] private Button _tabButton;
        
        private bool _isSelected;
        
        public event Action<TabView> OnSelected;
        
        public int TabId {get; private set;}
        protected override void OnCreate()
        {
            base.OnCreate();
            _tabButton?.onClick.AddListener(OnSelect);
        }

        private void OnDestroy()
        {
            _tabButton?.onClick.RemoveListener(OnSelect);
        }

        private void OnSelect()
        {
            OnSelected?.Invoke(this);
            _isSelected = true;
        }

        private void OnDeselect()
        {
            _isSelected = false;
        }

        public void Select()
        {
            OnSelect();
        }

        public void Deselect()
        {
            OnDeselect();
        }

        protected override void OnBindData(TabData data)
        {
            _title.SetText(data.TabName);
            TabId =  data.TabId;
        }
    }
}