using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class Nullables<T> where T : struct
    {
        private readonly bool _hasValue;
        private readonly T _value;

        public bool HasValue => _hasValue;
        public T value => _hasValue ? _value : throw new InvalidOperationException("No value present.");

        public Nullables( T value)
        {
            _hasValue = true;
            _value = value;
        }
    }
}
