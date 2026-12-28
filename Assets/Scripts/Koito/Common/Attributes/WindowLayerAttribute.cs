using System;
namespace Koito.Common.Attributes
{
    public class WindowLayerAttribute:Attribute
    {
        public int SortingOrder { get; private set; } // 当前layer基础层级
        
        public int StepOrder { get; private set; } // 每新增窗口分配的可用区间
        
        public WindowLayerAttribute(int sortingOrder, int stepOrder = 10)
        {
            SortingOrder = sortingOrder;
            StepOrder = stepOrder;
        }
    }
}

