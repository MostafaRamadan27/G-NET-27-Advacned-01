using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class CasheItem<T>
    {
        public T Value { get; set; }
        public DateTime ExpirationTime { get; set; }

        public bool IsExpired() => DateTime.Now > ExpirationTime;

    }
}
