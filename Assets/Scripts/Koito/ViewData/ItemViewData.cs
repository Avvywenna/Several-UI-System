using Koito.GameConfig;
using UnityEngine;

namespace Koito.ViewData
{
    public class ItemViewData : ViewData
    {
        private ItemConfig _config;
        
        public ItemConfig Config => _config;
        public ItemViewData(ItemConfig config)
        {
            _config = config;
        }
    }
}