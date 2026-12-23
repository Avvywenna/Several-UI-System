using Airen.Common;
using UnityEngine;

namespace Airen.UI
{
    public abstract class UIBaseWindow : UIBaseView
    {
        [SerializeField] private WindowLayer layer;

        public WindowLayer Layer => layer;
        // 窗口被打开时（通常是通过外部打开），OnOpen被调用
        public abstract void OnOpen();
        
        // 窗口被关闭时（通常是通过外部关闭），OnClose被调用
        public abstract void OnClose();
    }
}