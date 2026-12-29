using Koito.Common.Attributes;
using Koito.Common.UI;
using Koito.ViewData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Koito.View.Component
{
    public class BagItemView : UIDataView<ItemViewData>
    {
        [AutoBind] private Image _icon;
        [AutoBind] private TextMeshProUGUI _name;
        protected override void OnBindData(ItemViewData data)
        {
            
        }
    }
}