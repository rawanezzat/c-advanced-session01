using System.Numerics;
using System.Threading.Channels;

namespace c_advanced_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            Console.WriteLine("----------- Q1 -----------");
            Console.WriteLine("generic class is use <> or other parameters names to declare a generic class\n" +
                    "it use to specify the actual type when creating an object \n" +
                    "reuse code/avoid code duplication/type safety/reduce type casting");
            #endregion

            #region Q15
            Console.WriteLine("covariance allows us to use a more derived type instead of a less derived type/n" +
                "use the out kyword to specify that the type parameter is used only as output  ");
            #endregion

            #region Q16
            Console.WriteLine("Contravariance allows us to use a less derived type instead of a more derived type. \n" +
                "use the out kyword to specify that the type parameter is used only as output ");
            #endregion

            #region Q17
            Console.WriteLine("Contravariance Uses in keyword/Allows a less derived type/Used for input (parameters).\n" +
                " Covariance  Uses out keyword/Allows a more derived type/Used for output (return values).");
            #endregion

            #region Q18
            Console.WriteLine("Static members in generic classes belong to a specific constructed generic type.\n" +
                "Each different type argument has its own static members and static fields.");
            #endregion


            #region Q19
            Console.WriteLine("We can inherit from a generic class by specifying its type parameter in the derived class.\n" +
                "nWe can also create a generic derived class that inherits from another generic class.");
            #endregion

        }
        #region Q2

        class Container<T>

        
        {
            private readonly List<T> _items = new List<T>();
            public void Add(T item)
            {
                _items.Add(item);

            }

            public T Get(int index)
            {
                return _items[index];
            }
        }

        #endregion

        #region Q3
        //A generic type can have multiple type parameters, each independent.
        //examle
        public class Pair<TKey, TValue>
        {
            public TKey Key { get; }
            public TValue Value { get; }
        }
        #endregion

        #region Q4
        //A generic method declares its own type parameters, independent of the enclosing class.

        public static void swap<t>(ref t a,ref t b)
        {
            t temp = a;
            a = b;
            b = temp;
        }

        #endregion

        #region Q5
        public static t findmax<t>(t[] items) where t :INumber<t>
        {
            t max = items[0];
            foreach (t item in items)
            {
                if (item > max)
                { max = item; }
                
            }
            return max;

        }

        #endregion

        #region Q6
        //genaric interfac is  type parameter is used in the member of interface

        interface IRepository<t>
        {
            void add(t item);
            t get(t id);
            List<t> getall();
        }
        #endregion

        #region Q7
        // The struct constraint specifies that the generic type must be a non-nullable value type, such as int, double, or a custom struct.
        public class box<t> where t : struct
        {
            public t value;


        }
        #endregion


        #region Q8
        //The class constraint specifies that the generic type must be a reference type.
        public class classconstraint<T> where T : class
        {
            public T Value { get; set; }
        }
        #endregion

        #region Q9
        //The new() constraint specifies that the generic type must have a public parameterless constructor. It allows us to create an object using new T().
        public class newContainer<T> where T : new()
        {
            public T Create()
            {
                return new T();
            }
        }
        #endregion

        #region Q10
        //The interface constraint specifies that the generic type must implement a specific interface.
        public interface IPrintable
        {
            void Print();
        }

        public class interfaceContainer<T> where T : IPrintable
        {
            public void Display(T item)
            {
                item.Print();
            }
        }
        #endregion

        #region Q11
        //The base class constraint specifies that the generic type must inherit from a specific base class.
        public class Animal
        {
            public void Eat()
            {
                Console.WriteLine("Animal is eating");
            }
        }

        public class baseContainer<T> where T : Animal
        {
            public void MakeEat(T animal)
            {
                animal.Eat();
            }
        }
        #endregion

        #region Q12
        //Multiple constraints allow us to apply more than one restriction to a generic type.
        public class Repository<T>
    where T : Animal, IPrintable, new()
        {
            public T Create()
            {
                T item = new T();
                item.Print();
                item.Eat();

                return item;
            }
        }
        #endregion

        #region Q13
        //The default keyword returns the default value of a generic type.
        public class defaultContainer<T>
        {
            public T GetDefault()
            {
                return default(T);
            }
        }
        #endregion

        #region Q14
         class SafeList<t>
        {
            private List<t> items = new List<t>();
            public t getat(int index)
            {
                if (index >= 0 && index< items.Count)
                {
                    return items[index];
                }
                return default;
            }
            
        }


        #endregion

       

        

       



        #region Q15
        #endregion

    }
}
