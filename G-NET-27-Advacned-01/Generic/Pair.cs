using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class Pair<TName, TAge>
    {
        public Pair(TName name, TAge age)
        {
            Name = name;
            Age = age;
        }

        public TName Name { get; set; }
        public TAge Age { get; set; }


    }
}
