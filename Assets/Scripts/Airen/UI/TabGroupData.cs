using System.Collections.Generic;
namespace Airen.UI
{
    public class TabData : UIData
    {
        public readonly string TabName;
        public readonly int TabOrder;
        public TabData(string tabName, int tabOrder)
        {
            TabName = tabName;
            TabOrder = tabOrder;
        }
    }
    public class TabGroupData : UIData
    {
        public List<TabData> Tabs { get; set; } = new List<TabData>();
    }
}