using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Interface
{
    internal interface IRepository<T> 
    {
        T? GetValue(int id);
        void Add(T item);
        void Delete(T item);

    }
}
