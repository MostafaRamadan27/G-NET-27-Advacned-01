using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class Cashe<T> where T : class
    {
        private T _cashItem;
        public T? get() => _cashItem;

        public Cashe(T cashItem)
        {
            _cashItem = cashItem;
        }
        public void clear() => _cashItem = null;
        public bool isSame(T other) { return ReferenceEquals(_cashItem, other); }
    }
}
