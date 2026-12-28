using System.Collections.Generic;
namespace Koito.ViewData
{
    public class TabData : ViewData
    {
        public readonly string TabName;
        public readonly int TabId;
        public TabData(string tabName, int tabId)
        {
            TabName = tabName;
            TabId = tabId;
        }
    }
    public class TabGroupData : ViewData
    {
        public List<TabData> Tabs { get; set; } = new List<TabData>();
    }
}