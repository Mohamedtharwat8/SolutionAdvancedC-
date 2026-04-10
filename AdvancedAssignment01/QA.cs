using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedAssignment01
{
    internal class QA
    {

        //Q1: What is a generic class? Why use generics ?
        //=============================================
        //ANS01=>Generic class
        //
        //is a class that can work with any data type. It allows you to create a class that can be used with different
        //types without having to write multiple versions of the class for each type.
        //Generics provide type safety, code reusability, and performance benefits by
        //avoiding the need for boxing and unboxing when working with value types.
        //They also help to reduce code duplication and improve maintainability.

        //Q2 : Write a generic class Container<T> with Add and Get methods.
        //=============================================
        //ANS02=>
        //Generic class Container<T> with Add and Get methods
        //public class Container<T>
        //{
        //    private T item;
        //    public void Add(T item)
        //    {
        //        this.item = item;
        //    }
        //    public T Get()
        //    {
        //        return item;
        //    }
        //}

        //Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
        //=============================================
        //ANS03=>
        //Multiple type parameters allow a generic class or method to work with more than one type.
        //Example: Pair<TKey, TValue>
        //public class Pair<TKey, TValue>
        //{
        //    public TKey Key { get; set; }
        //    public TValue Value { get; set; }
        //}


        //Q4: What is a generic method? Write Swap < T > method.
        //=============================================
        //ANS04=>
        //Generic method Swap<T>
        //public void Swap<T>(ref T a, ref T b)
        //{
        //    T temp = a;
        //    a = b;
        //    b = temp;
        //}
        public void swap<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }

        //Q5: Write a generic method FindMax < T > that finds maximum value
        //=============================================
        //ANS05=>
        //Generic method FindMax<T>
        //public T FindMax<T>(T a, T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        // }

        //Q6: What is a generic interface? Write IRepository<T>.
        //=============================================
        //ANS06=>
        //Generic interface IRepository<T>
        //public interface IRepository<T>
        //{
        //    void Add(T item);
        //    T Get(int id);
        //}


        //Q7: What is the 'struct' constraint? Write an example.
        //=============================================
        //ANS07=>
        //The 'struct' constraint in C# is used to specify that a type parameter must be a value type.
        //Example:
        //public class Example<T> where T : struct
        //{
        //    public T Value { get; set; }
        //}


        //Q8: What is the 'class' constraint? Write an example.
        //=============================================
        //ANS08=>
        //The 'class' constraint in C# is used to specify that a type parameter must be a reference type.
        //Example:
        //public class Example<T> where T : class
        //{
        //    public T Value { get; set; }
        //}


        //Q9: What is the 'new()' constraint? Write an example.
        //=============================================
        //ANS09=>
        //The 'new()' constraint in C# is used to specify that a type parameter must have a parameterless constructor.
        //Example:
        //public class Example<T> where T : new()
        //{
        //    public T CreateInstance()
        //    {
        //        return new T();
        //    }
        //}


        //Q10:  What is the interface constraint? Write an example.
        //=============================================
        //ANS10=>
        //The interface constraint in C# is used to specify that a type parameter must implement a particular interface.
        //Example:
        //public class Example<T> where T : IDisposable
        //{
        //    public void DisposeItem(T item)
        //    {
        //        item.Dispose();
        //    }
        //}

        //Q11: What is the base class constraint? Write an example.
        //=============================================
        //ANS11=>
        //The base class constraint in C# is used to specify that a type parameter must inherit from a particular base class.
        //Example:
        //public class Example<T> where T : BaseClass
        //{
        //    public T Value { get; set; }
        //}

        //Q12: How do you apply multiple constraints? Write an example.
        //=============================================
        //ANS12=>
        //You can apply multiple constraints by separating them with a comma.
        //Example:
        //public class Example<T> where T : class, new()
        //{
        //    public T CreateInstance()
        //    {
        //        return new T();
        //    }
        //}

        //Q13: What does the 'default' keyword do in generics?
        //=============================================
        //ANS13=>
        //The 'default' keyword in C# is used to return the default value of a type parameter.
        //Example:
        //public class Example<T>
        //{
        //    public T GetDefault()
        //    {
        //        return default(T);
        //    }
        //}

        //Q14: Write a SafeList < T > that returns default when the index is invalid.
        //=============================================
        //ANS14=>
        //A SafeList<T> is a generic list that returns the default value of T when the index is invalid.
        //Example:
        //public class SafeList<T>
        //{
        //    private List<T> _list = new List<T>();
        //    public void Add(T item)
        //    {
        //        _list.Add(item);
        //    }
        //    public T Get(int index)
        //    {
        //        if (index < 0 || index >= _list.Count)
        //        {
        //            return default(T);
        //        }
        //        return _list[index];
        //    }
        //} 

        //Q15: What is covariance? Explain the 'out' keyword.
        //=============================================
        //ANS15=>
        //Covariance allows a method to return a more derived type than that specified by the generic parameter.
        //The 'out' keyword is used to specify covariance in generic interfaces and delegates.
        //Example:
        //public interface ICovariant<out T>
        //{
        //    T GetItem();
        //}

        //Q16: What is contravariance? Explain the 'in' keyword.
        //=============================================
        //ANS16=>
        //Contravariance allows a method to accept parameters of a less derived type than that specified
        //by the generic parameter. The 'in' keyword is used to specify contravariance in generic interfaces and delegates.
        //Example:
        //public interface IContravariant<in T>
        //{
        //    void SetItem(T item);
        //}

        //Q17: What is the difference between covariance and contravariance?
        //=============================================
        //ANS17=>
        //Covariance allows a method to return a more derived type than that specified by the generic parameter.
        //Contravariance allows a method to accept parameters of a less derived type than that specified by the generic parameter.



        //Q18: How do static members work in generic types?
        //=============================================
        //ANS18=>
        //Static members in generic types are shared among all instances of the same closed constructed type.
        //Each closed constructed type has its own copy of the static members.
        //Example:
        //public class GenericClass<T>
        //{
        //    public static int Counter;
        //}

        //Q19: How can you inherit from a generic class?
        //=============================================
        //ANS19=>
        //You can inherit from a generic class by specifying the type parameters in the derived class.
        //Example:
        //public class BaseClass<T>
        //{
        //    public T Value { get; set; }
        //}
        //public class DerivedClass<T> : BaseClass<T>
        //{
        //    public void DisplayValue()
        //    {
        //        Console.WriteLine(Value);
        //    }
        //}

        //Q20: Complete Exercise -Create a generic Cache < TKey, TValue>with Add, Get, Remove, Contains, and expiration support.
        //=============================================
        //ANS20=>
        //A generic Cache<TKey, TValue> is a cache that stores key-value pairs with expiration support.
        //Example:
        //public class Cache<TKey, TValue>
        //{
        //    private Dictionary<TKey, (TValue Value, DateTime Expiration)> _cache = new Dictionary<TKey, (TValue, DateTime)>();
        //    private TimeSpan _defaultExpiration = TimeSpan.FromMinutes(5);
        //
        //    public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        //    {
        //        _cache[key] = (value, DateTime.Now + (expiration ?? _defaultExpiration));
        //    }
        //
        //    public TValue Get(TKey key)
        //    {
        //        if (_cache.TryGetValue(key, out var entry))
        //        {
        //            if (DateTime.Now < entry.Expiration)
        //            {
        //                return entry.Value;
        //            }
        //            _cache.Remove(key);
        //        }
        //        return default(TValue);
        //    }
        //
        //    public void Remove(TKey key)
        //    {
        //        _cache.Remove(key);
        //    }
        //
        //    public bool Contains(TKey key)
        //    {
        //        return _cache.ContainsKey(key) && DateTime.Now < _cache[key].Expiration;
        //    }
        //}

    }
}
