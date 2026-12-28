using Koito.Common.Attributes;

namespace Koito.Common.Enum
{
    public enum EnumWindowName
    {
        [WindowConfig("Assets/Prefabs/UI/HomeWindow.prefab")]
        HomeWindow,
        
        [WindowConfig("Assets/Prefabs/UI/BagWindow.prefab")]
        BagWindow,
    }
}