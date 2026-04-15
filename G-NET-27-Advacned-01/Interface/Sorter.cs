using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_Advacned_01.Interface
{
    internal class Sorter<T> where T : IComparable<T>
    {
        public void BubbleSort(T[] array) 
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    if (array[j].CompareTo(array[j + 1 ] ) > 0)
                    {
                        Console.WriteLine($"{(array[j] , array[j +1]) = (array[j + 1] , array[j])}");
                    }
                }
            }


        }

        public T Max(T[] array) 
        {
            T max = array[0];
            for (int i = 0; i < array.Length; i++)
            {
                if (max.CompareTo(array[i]) < 0)
                {
                    max = array[i];
                }
            }
            return max;
        }
    }
}
