using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class GenericCashe<TKey, TValue> 
    {
        private Dictionary<TKey, CasheItem<TValue>> _data =  new();


        public void Add(TKey key , TValue value , int seconds ) 
        {
            _data[key] = new CasheItem<TValue>
            {
                Value = value,
                ExpirationTime = DateTime.Now.AddSeconds(seconds)
            };        
        }
        public TValue GetValue(TKey key) 
        {
            if (!_data.ContainsKey(key) )
            {
                throw new KeyNotFoundException();
            }
            var item = _data[key];
            if (item.IsExpired())
            {
                _data.Remove(key);
                throw new Exception("Item Is Expired");
            }
            return item.Value;
        }
        public void Remove(TKey key) 
        {
            _data.Remove(key);
        }
        public bool ContainsKey(TKey key) 
        {
            if (!_data.ContainsKey(key))
            {
                return false;
            }
            if (_data[key].IsExpired())
            {
                _data.Remove(key);
                return false;
            }
            return true;
        }
    }
}
