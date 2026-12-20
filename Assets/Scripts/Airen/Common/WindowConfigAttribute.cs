using System;

namespace Airen.Common
{
    public class WindowConfigAttribute : Attribute
    {
        public string Res { get; set; } // 资源路径
        public WindowLayer Layer { get; set; } // 层级
        
        public WindowConfigAttribute(string res, WindowLayer layer = WindowLayer.Normal)
        {
            Res = res;
            Layer = layer;
        }
    }

}
