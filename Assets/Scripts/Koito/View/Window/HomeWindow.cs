using Koito.Common.Attributes;
using Koito.Common.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Koito.View.Window
{
    public class HomeWindow : UIBaseWindow
    {
        [AutoBind] private Button _backpack; 
        [AutoBind] private Button _store;
        
        private void Start()
        {
            _backpack.onClick.AddListener(OnBackpackClick);
            _store.onClick.AddListener(OnStoreClick);
        }

        public override void OnOpen()
        {
            Debug.Log("HomeWindow Open");
        }
        
        public override void OnClose()
        {
            Debug.Log("HomeWindow Close");
        }

        private void OnStoreClick()
        {
            Debug.Log("OnStoreClick");
        }

        private void OnBackpackClick()
        {
            Debug.Log("OnBackpackClick");
        }
    }
}