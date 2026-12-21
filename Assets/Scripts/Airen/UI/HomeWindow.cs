using System;
using UnityEngine;
using UnityEngine.UI;

namespace Airen.UI
{
    public class HomeWindow : BaseWindow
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