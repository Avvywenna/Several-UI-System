
namespace Airen.Common
{
    public enum WindowLayer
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