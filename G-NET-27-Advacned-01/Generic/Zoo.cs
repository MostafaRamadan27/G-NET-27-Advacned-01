using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Generic
{
    internal class Zoo<T> where T : Animal
    {
        public void Feed(T animal) 
        {
        animal.eat();
        }
    }
}
