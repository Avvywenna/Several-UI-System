using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Koito.Manager
{
    [NoAutoStaticsCleanup]
    public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static T _instance;
        public static T Instance
        {
            get
            {
                // lazy instance
                if (_instance == null)
                {
                    var gameObject = new GameObject(typeof(T).Name);
                    var instance = gameObject.AddComponent<T>();
                    _instance = instance;
                }
                
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}