using UnityEngine;

namespace Airen.UI
{
    public abstract class UIDataView<TData> : UIBaseView where TData : UIData
    {
        public void BindData(UIData data)
        {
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