using System.Collections.Generic;
namespace Airen.UI
{
    public class TabData : UIData
    {
        public readonly string TabName;
        public readonly int TabId;
        public TabData(string tabName, int tabId)
        {
            TabName = tabName;
            TabId = tabId;
        }
    }
    public class TabGroupData : UIData
    {
        public List<TabData> Tabs { get; set; } = new List<TabData>();
    }
}