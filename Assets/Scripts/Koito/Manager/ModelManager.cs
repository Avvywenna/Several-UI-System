

using Koito.Model;

namespace Koito.Manager
{
    public class ModelManager : MonoSingleton<ModelManager>
    {
        private BagModel _bagModel;

        public BagModel BagModelIns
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