
using Koito.Common.Attributes;

namespace Koito.Common.Enum
{
    public enum EnumWindowLayer
    {
        [WindowLayer(100)]
        Background,
        
        [WindowLayer(200)]
        Normal,
        [WindowLayer(300)]
        Pop,
        [WindowLayer(400)]
        Notice,
    }
}