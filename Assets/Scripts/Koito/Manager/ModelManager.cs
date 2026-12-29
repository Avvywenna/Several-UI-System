

using Koito.Model;
using Unity.Scripting.LifecycleManagement;

namespace Koito.Manager
{
    [AutoStaticsCleanup]
    public  static partial class ModelManager
    {
        private static BagModel _bagModel;
        
        public static BagModel BagModelIns
        {
            get
            {
                if (_bagModel == null)
                {
                    _bagModel = new BagModel();
                }
                return _bagModel;
            }
        }
    }
}