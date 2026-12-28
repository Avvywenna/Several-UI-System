using System;

namespace Koito.Common.Attributes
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
