using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    public class Mapper<TSource, TDest>
     where TSource : class
     where TDest : class, new()
    {
        public TDest Map(TSource source)
        {
            var dest = new TDest();
            return dest;
        }
    }
}
