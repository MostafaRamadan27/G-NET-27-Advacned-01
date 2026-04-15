using G_NET_27_Advacned_01.Generic;
using G_NET_27_Advacned_01.Interface;
using System;
using System.ComponentModel;
using System.Data;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace G_NET_27_Advacned_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1: What is a generic class? Why use generics?
            // generic allow to define type-safe classes , interface , delegate , method without committing specific data type until the code is used
            // because he allow to make code reusable and type safty and improve performance
            #endregion

            #region Q2: Write a generic class Container<T> with Add and Get methods

            //Container<int> container = new Container<int>();
            //container.Add(5);
            //container.Add(3);
            //container.Add(2);
            //container.Add(1);
            //var result = container.GetValues();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
            //Pair<string, int> pair = new Pair<string, int>("Mostafa" , 5);
            //Console.WriteLine($"Name: {pair.Name} ,Age: {pair.Age}");
            #endregion

            #region Q4: What is a generic method? Write Swap<T> method.
            // generic method declare its own paramater
            //int x = 5;
            //int y = 6;
            //Swap<int>(ref x, ref y);
            //Console.WriteLine($"x = {x} , y = {y}");
            #endregion

            #region Q5: Write a generic method FindMax<T> that finds maximum value
            // int a = 5;
            //    int b = 7;
            //int Max = Max<int>(a, b);
            //Console.WriteLine($"Max: {Max}");
            #endregion

            #region Q6: What is a generic interface? Write IRepository<T>. 
            // generic interface define contract with type parameter Classes implementing them specify the actual types.
            //      internal interface IRepository<T>
            //{
            //    T? GetValue(int id);
            //    void Add(T item);
            //    void Delete(T item);
            //}

            #endregion

            #region Q7: What is the 'struct' constraint? Write an example.\
            //where T : struct restricts T to value types only. 
            //Nullables<int> number = new Nullables<int>(10);
            //Nullables<double> number02 = new Nullables<double>(10);
            ////Nullables<string> Name = new Nullables<string>("10");

            #endregion

            #region Q8: What is the 'class' constraint? Write an example.
            //where T : class restricts T to reference types only. 

            //Cashe<string> cashe = new Cashe<string>("Ali");
            //Console.WriteLine(cashe.get());
            //Console.WriteLine(cashe.isSame("ali"));
            //cashe.clear();
            //Console.WriteLine(cashe);

            #endregion

            #region Q9: What is the 'new()' constraint? Write an example.
            //where T : new() requires T to have a public parameterless constructor
            //Factory<User> userFactory = new Factory<User>();
            //User user = userFactory.Create();
            //var users = userFactory.CreateMany(3);
            //user.Name = "Mostafa";
            //users[0].Name = "Ali";
            //users[1].Name = "Ahmed";
            //users[2].Name = "Omar";
            //Console.WriteLine($"User Name: {user.Name}");
            //foreach (var item in users)
            //{
            //    Console.WriteLine(item.Name);
            //}
            #endregion

            #region Q10:  What is the interface constraint? Write an example.
            //where T : IInterface requires T to implement a specific interface. This enables calling interface methods on type parameter.

            //Sorter<int> sorter = new Sorter<int>();
            //    int[] array = { 5, 2, 9, 1, 5, 6 };
            //    sorter.BubbleSort(array);

            //Console.WriteLine(  sorter.Max(array));
            #endregion

            #region Q11: What is the base class constraint? Write an example.
            // Where T : BaseClass requires T to inherit from a specific base class.
            //Zoo<Dog> zoo = new Zoo<Dog>();

            #endregion

            #region Q12: How do you apply multiple constraints? Write an example. 
            // if we need to apply multiple constraints => class/struct first, then interfaces, then new() last!
            //        public class Mapper<TSource, TDest>
            //where TSource : class
            //where TDest : class, new()
            //   {
            //       public TDest Map(TSource source)
            //       {
            //           var dest = new TDest();
            //           return dest;
            //       }
            //   }

            #endregion

            #region Q13: What does the 'default' keyword do in generics?
            //default(T) or default returns the default value for type T: null for reference types, 0/false for value types.

            #endregion

            #region Q14: Write a SafeList<T> that returns default when the index is invalid.
            //ValueOrDefault<int> safeList = new ValueOrDefault<int>(10);
            //ValueOrDefault<string> safeListString = new ValueOrDefault<string>("Ahmed");
            ////safeList._hasValue = true;
            //safeListString._hasValue = true;
            ////Console.WriteLine(safeList.GetValueOrDefault());
            //Console.WriteLine(safeListString.GetValueOrDefault());
            #endregion

            #region Q15: What is covariance? Explain the 'out' keyword.
            //Covariance allows you to use a more derived type than originally specified. Marked with out keyword.T can only appear in output positions.
            #endregion

            #region Q16: What is contravariance? Explain the 'in' keyword.
            //Contravariance allows you to use a less derived type than originally specified. Marked with in keyword.T can only appear in input positions.
            #endregion

            #region Q17: What is the difference between covariance and contravariance?
            //             Aspect        Covariance(out)        Contravariance(in)
            //             Direction     Derived → Base         Base → Derived
            //             T Position    Output only(return)	Input only(parameter)
            //             Example       IEnumerable<out T>     Action<in T>
            //             Think of as   Producer of T           Consumer of T
            #endregion

            #region Q18: How do static members work in generic types?
            //Each closed generic type has its own copy of static fields.List<int> and List<string> have separate static data!
            #endregion

            #region Q19: How can you inherit from a generic class?
            //Pattern 1: Inherit and Pass Type Parameter
            //public class CachedRepository<T> : Repository<T> { }
            //Pattern 2: Inherit with Concrete Type
            //public class UserRepository : Repository<User> { }
            //Pattern 3: Add New Type Parameter
            //public class KeyedRepository<TKey, TEntity> : Repository<TEntity> { }
            #endregion

            #region Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support. 

            //GenericCashe<string, string> result = new ();
            //result.Add("Name", "Mostafa", 10);
            //Console.WriteLine(result.ContainsKey("Name")); 

            //Console.WriteLine(result.GetValue("Name")); 

            #endregion
        }
        #region Swap Method
        //public static void Swap<T>(ref T a , ref T b) 
        //{
        //    T temp = a; 
        //    a = b;
        //    b = temp;

        //} 
        #endregion
        #region Find Max
        //public static T Max<T>(T a , T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        //}

        #endregion
    }
}
