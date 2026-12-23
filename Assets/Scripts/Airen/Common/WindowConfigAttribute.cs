using System;

namespace Airen.Common
{
    public class WindowConfigAttribute : Attribute
    {
        public string Res { get; set; } // 资源路径
        public WindowConfigAttribute(string res)
        {
            Res = res;
        }
    }

}
