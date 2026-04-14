using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class ValueOrDefault<T>
    {
        private T _value;
        public bool _hasValue;

        public T GetValueOrDefault() 
        {
            return _hasValue ? _value : default;
        }
        public ValueOrDefault(T value) 
        {
        _value = value;
        }
    }
}
