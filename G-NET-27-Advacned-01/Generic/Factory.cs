using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }

        public List<T> CreateMany(int count)
        {
            var list = new List<T>();
            for (int i = 0; i < count; i++)
            {
                list.Add(new T());
            }
            return list;
        }
    }
}
