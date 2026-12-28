using UnityEngine;

namespace Koito.Common.UI
{
    public abstract class UIDataView<TData> : UIBaseView where TData : ViewData.ViewData
    {
        public void BindData(ViewData.ViewData data)
        {
            if (data == null)
            {
                Debug.LogError($"{GetType().Name} BindData received null.");
                return;
            }
            
            if (data is not TData typedData)
            {
                Debug.LogError(
                    $"Data type mismatch. Expected: {typeof(TData).Name}"
                );
                return;
            }

            OnBindData(typedData);
        }

        protected abstract void OnBindData(TData data);
    }
}