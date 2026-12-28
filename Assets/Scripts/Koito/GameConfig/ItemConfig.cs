using Koito.Common.Enum;

namespace Koito.GameConfig
{
    public class ItemConfig : BaseConfig
    {
        
        private int _id;
        private EnumItemType _itemType;
        private string _label;
        private string _icon;
        
        public int Id => _id;
        public EnumItemType ItemType => _itemType;
        public string Label => _label;
        public string Icon => _icon;


        public ItemConfig(int id, EnumItemType itemType, string label, string icon)
        {
            _id = id;
            _itemType = itemType;
            _label = label;
            _icon = icon;
        }
    }
}