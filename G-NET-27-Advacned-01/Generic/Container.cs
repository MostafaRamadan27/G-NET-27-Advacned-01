using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class Container<T>
    {
        private List<T> _items = [];
        public void Add(T item) =>  _items.Add(item);

        public List<T> GetValues() => _items;
    }
}
