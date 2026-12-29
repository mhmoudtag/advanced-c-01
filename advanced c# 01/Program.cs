using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace AdvancedC_01
{
    internal class Program
    {
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        static void PrintValue<T>(T value) where T : struct
        {
            Console.WriteLine(value);
        }

        static void Show<T>(T value) where T : class
        {
            Console.WriteLine(value);
        }
        static void Main(string[] args)
        {
            #region Q1: What is a generic class? Why use generics?
            /*
             * the type of data is specified when the code is used, not when it is written.
             
             * becouse it: 1. reusable, 2. type safe, 3. better performance, 4. cleaner code.
             */
            #endregion

            #region Q2: Write a generic class Container<T> with Add and Get methods.
            //Container<string> name = new Container<string>();
            //name.ADD("Mostafa");
            //Console.WriteLine(name.Get());
            #endregion

            #region Q3:What are multiple type parameters? Write Pair<TKey, TValue >.
            // Multiple type parameters let a generic type work with more than one type at the same time, like TKey and TValue.
            //Pair<int, string> std = new Pair<int, string>(1, "Mostafa");
            //Console.WriteLine(std.ToString());
            #endregion

            #region Q4: What is a generic method? Write Swap<T> method.
            /*
             * A generic method is a method that works with different data types without writing a separate method for each type
             */
            //int a = 10, b = 6;
            //Swap<int>(ref a, ref b);
            //Console.WriteLine($"a = {a}, b = {b}");
            #endregion

            #region Q5: Write a generic method FindMax<T> that finds maximum value

            //int result = FindMax(10, 6);
            //Console.WriteLine(result);
            #endregion

            #region Q6: What is a generic interface? Write IRepository<T>.
            /*
             * A generic interface is an interface that can work with different data types.
             */

            //IRepository<string> repo;
            #endregion

            #region Q7: What is the 'struct' constraint? Write an example.
            /*
             * The struct constraint means that the generic type must be a value type.
             */

            //PrintValue<int>(10);
            #endregion

            #region Q8: What is the 'class' constraint? Write an example.
            /*
             * The class constraint means that the generic type must be a reference type
             */

            //Show("My name is Mostafa");
            #endregion

            #region Q9: What is the 'new()' constraint? Write an example.
            /*
             * The new() constraint means that the generic type must have a public parameterless
             */

            //Student<int> student = new(1);
            #endregion

            #region Q10: What is the interface constraint? Write an example.
            /*
             * The interface constraint means that the generic type must implement a specific interface.
             */

            //Printer<Report> Test = new Printer<Report>();
            //Test.PrintItem(new Report());
            #endregion

            #region Q11: What is the base class constraint? Write an example.
            /*
             * means that the generic type T must inherit from a specific base class.
             */

            //Cat<string> cat = new Cat<string>();
            //cat.Eat();

            //AnimalFeeder<Cat<string>> feeder = new AnimalFeeder<Cat<string>>();
            //feeder.Feed(new Cat<string>());
            #endregion

            #region Q12: How do you apply multiple constraints? Write an example.
            /*
             * by putting them after where T, separated by commas.
             */

            //Runner<Cat<string>> runner = new Runner<Cat<string>>();
            //runner.Run();
            #endregion

            #region Q13: What does the 'default' keyword do in generics?
            // The default keyword returns the default value of a generic type
            #endregion

            #region Q14: Write a SafeList<T> that returns default when the index is invalid.

            //SafeList<string> safeList = new SafeList<string>();
            //safeList.Add("Mostafa");
            //safeList.Add("Mohamed");
            //safeList.Add("Ma3rouf");

            //Console.WriteLine(safeList.Get(2));
            //Console.WriteLine(safeList.Get(6));
            #endregion

            #region Q15: What is covariance? Explain the 'out' keyword.
            // Covariance means you can use a derived type instead of its base type in a generic interface or delegate.

            // the out keyword is used to specify that a generic type parameter is covariant,
            // meaning it can be used as a return type but not as a parameter type.
            #endregion

            #region Q16: What is contravariance? Explain the 'in' keyword.
            // Contravariance allows a generic type with a base type to be assigned to a generic type with a derived type.

            // the in keyword is used to specify that a generic type parameter is contravariant,
            // meaning it can be used as a parameter type but not as a return type.
            #endregion

            #region Q17: What is the difference between covariance and contravariance ?
            // Covariance (out) works with output and allows derived-to-base conversion.
            // Contravariance (in) works with input and allows base-to-derived conversion.
            #endregion

            #region Q18: How do static members work in generic types?
            // A static member belongs to the class itself, not to an object.
            // In generic types, each closed type (like Counter<int> and Counter<string>) has its own copy of the static member.
            #endregion

            #region Q19: How can you inherit from a generic class?
            // A generic class can be inherited by specifying its type or by passing the generic type to the child class.
            #endregion

            #region Q20: Complete Exercise - Create a generic Cache<TKey,TValue > with Add, Get, Remove, Contains, and expiration support.

            //Cache<string, int> cache = new Cache<string, int>();
            //cache.Add("score", 100, TimeSpan.FromMinutes(5));
            //Console.WriteLine(cache.Contains("score"));
            //Console.WriteLine(cache.Get("score"));
            //cache.Remove("score");
            //Console.WriteLine(cache.Contains("score"));
            #endregion

            #region Search
            /*
             * The out is a keyword in C# which is used for the passing the arguments to methods as a reference type. 
               It is generally used when a method returns multiple values.
               a user is allowed to pass multiple out parameters to the method and the method returns multiple values. 

             * in is used to state that the parameter passed cannot be modified by the method an any attempt 
               to modified will give you compile-time error
             */
            #endregion
        }
    }

    internal class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }

    internal class Cat<T> : Animal, IMovable // Generic class with type parameter : Base class, Interface => multiple constraints
    {
        public void Move()
        {
            Console.WriteLine("Cat is moving");
        }
    }

    internal class Container<T> // generic class <T>
    {
        public T item; // generic field with type T
        public void ADD(T value) // generic parameter with type T
        {
            item = value;
        }

        public T Get() // generic method with type T
        {
            return item;
        }
    }

    internal interface IMovable
    {
        public void Move();
    }

    internal interface IPrint
    {
        void Print();
    }

    internal interface IRepository<T> // generic interface with type parameter
    {
        void Add(T item); // generic method
        void Remove(T item); // generic method
    }

    internal class Pair<TKey, TValue> // generic class with multiple type
    {
        public TKey Key;  // generic field
        public TValue Value; // generic field

        public Pair(TKey key, TValue value) // generic constructor with multiple type parameters
        {
            Key = key;
            Value = value;
        }

        public override string ToString()
        {
            return $"Key: {Key}, Value: {Value}";
        }
    }

    internal class Printer<T> where T : IPrint // generic class with type parameter and interface constraint
    {
        public void PrintItem(T item) // generic method with type parameter
        {
            item.Print(); // call the Print method of the IPrint interface
        }
    }

    internal class SafeList<T>
    {
        List<T> list = new List<T>();

        public void Add(T item)
        {
            list.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= list.Count)
            {
                return default(T); // Return default value for the type if index is out of range
            }
            return list[index];
        }
    }

    internal class Student<T> where T : new() // generic class with type parameter and new() constraint
    {
        public T Data; // generic field with type T
        public Student(T data) // generic constructor with type parameter
        {
            Data = data;
        }
    }

    internal class AnimalFeeder<T> where T : Animal // base class constraint
    {
        public void Feed(T animal)
        {
            animal.Eat();
        }
    }

    internal class Runner<T> where T : Animal, IMovable, new() // multiple constraints
    {
        public void Run()
        {
            T pet = new T();
            pet.Eat();
            pet.Move();
        }
    }

    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> items = new();

        // Adds a new item, or replaces it if the key already exists
        public void Add(TKey key, TValue value, TimeSpan lifetime)
        {
            items[key] = (value, DateTime.UtcNow.Add(lifetime));
        }

        // Returns default if the key is missing or expired
        public TValue Get(TKey key)
        {
            return Contains(key) ? items[key].Value : default(TValue);
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

        // An expired item is removed when it is checked
        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out var entry))
            {
                return false;
            }
            if (DateTime.UtcNow >= entry.ExpiresAt)
            {
                items.Remove(key);
                return false;
            }
            return true;
        }
    }

    internal class Report : IPrint
    {
        public void Print()
        {
            Console.WriteLine("Printing report...");
        }
    }
}
