using System.Collections.Generic;

namespace Koito.GameConfig
{
    public class ConfigHelper<T> where T : BaseConfig
    {
        private List<T> _elements;
        private List<T> Elements => _elements;
        
        private Dictionary<int, T> _idMap;
        
        private Dictionary<int, T> IDMap
        {
            get
            {
                if (_idMap == null || _idMap.Count != _elements.Count)
                {
                    _idMap = new Dictionary<int, T>();
                    foreach (var e in _elements)
                    {
                        _idMap.Add(e.ID, e);
                    }
                }

                return _idMap;
            }
        }

        public ConfigHelper(List<T> elements)
        {
            _elements = elements;
        }

        public T GetElementById(int id)
        {
            return IDMap.GetValueOrDefault(id);
        }
    }
}