

namespace GenericsAssignment
{
    #region Q1: What is a generic class? Why use generics?
    // A generic class is declared with a type parameter (such as T) that is replaced
    // by a real type when the class is used: List<int>, List<string>.
    // Why use generics:
    //  1. Code reuse: one implementation works with many types.
    //  2. Type safety: wrong types are rejected at compile time.
    //  3. Performance: no boxing/unboxing for value types.
    //  4. No casting from object.
    class Box<T>
    {
        public T Value { get; set; }
        public Box(T value) => Value = value;
    }
    #endregion

    #region Q2: Generic class Container<T> with Add and Get
    class Container<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[index];
        }
    }
    #endregion

    #region Q3: Multiple type parameters - Pair<TKey, TValue>
    // A generic type can take more than one type parameter, separated by commas.
    // Each one can be a different type.
    class Pair<TKey, TValue>
    {
        public TKey Key { get; }
        public TValue Value { get; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString() => $"{Key}: {Value}";
    }
    #endregion

    #region Q4: Generic method - Swap<T>
    // A generic method declares its own type parameter. The compiler can usually
    // infer the type from the arguments. It can live in a non-generic class.
    static class SwapHelper
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
    #endregion

    #region Q5: Generic method - FindMax<T>
    // The IComparable<T> constraint guarantees that items can be compared.
    static class MaxHelper
    {
        public static T FindMax<T>(params T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("The array is empty.", nameof(items));

            T max = items[0];
            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
    }
    #endregion

    #region Q6: Generic interface - IRepository<T>
    // A generic interface defines a contract with a type parameter, so the same
    // contract can be implemented for different types.
    interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        bool Remove(int id);
    }

    interface IEntity
    {
        int Id { get; }
    }

    class Repository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly Dictionary<int, T> _data = new Dictionary<int, T>();

        public void Add(T item) => _data[item.Id] = item; // replaces same Id
        public T? GetById(int id) => _data.TryGetValue(id, out var item) ? item : null;
        public IEnumerable<T> GetAll() => _data.Values;
        public bool Remove(int id) => _data.Remove(id);
    }

    class Product : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
    #endregion

    #region Q7: 'struct' constraint
    // T must be a non-nullable value type (int, double, DateTime, custom struct).
    class ValueHolder<T> where T : struct
    {
        public T? Value { get; set; } // Nullable<T>, allowed because T is a struct
        public bool HasValue => Value.HasValue;
    }
    // ValueHolder<int> is valid. ValueHolder<string> is a compile error.
    #endregion

    #region Q8: 'class' constraint
    // T must be a reference type (class, interface, delegate, array).
    class ReferenceHolder<T> where T : class
    {
        public T? Item { get; set; }
        public bool IsEmpty => Item is null;
    }
    // ReferenceHolder<string> is valid. ReferenceHolder<int> is a compile error.
    #endregion

    #region Q9: 'new()' constraint
    // T must have a public parameterless constructor, so we can write new T().
    class Factory<T> where T : new()
    {
        public T Create() => new T();
    }
    #endregion

    #region Q10: Interface constraint
    // T must implement the interface, so its members can be used on T.
    interface IPrintable
    {
        void Print();
    }

    class Invoice : IPrintable
    {
        public void Print() => Console.WriteLine("Printing invoice...");
    }

    class Printer<T> where T : IPrintable
    {
        public void PrintAll(IEnumerable<T> items)
        {
            foreach (T item in items)
                item.Print();
        }
    }
    #endregion

    #region Q11: Base class constraint
    // T must be the given class or derive from it.
    class Animal
    {
        public string Name { get; set; } = "Animal";
        public virtual void Speak() => Console.WriteLine($"{Name} makes a sound");
    }

    class Dog : Animal
    {
        public override void Speak() => Console.WriteLine($"{Name} says Woof");
    }

    class Shelter<T> where T : Animal
    {
        private readonly List<T> _animals = new List<T>();
        public void Add(T animal) => _animals.Add(animal);
        public void AllSpeak() => _animals.ForEach(a => a.Speak());
    }
    #endregion

    #region Q12: Multiple constraints
    // List them after 'where', separated by commas. Order:
    //  1. class / struct / base class (first)
    //  2. interfaces
    //  3. new() (last)
    // Each type parameter gets its own 'where' clause.
    class Customer : IEntity
    {
        public int Id { get; set; }
    }

    class EntityManager<TEntity, TKey>
        where TEntity : class, IEntity, new()
        where TKey : struct
    {
        public TEntity CreateNew(int id)
        {
            // Id has no setter in IEntity, so we check the concrete type.
            TEntity entity = new TEntity();
            if (entity is Customer c) c.Id = id;
            return entity;
        }

        public TKey? LastKey { get; set; }
    }
    #endregion

    #region Q13: The 'default' keyword in generics
    // default(T) (or just 'default') gives the default value of T when the real
    // type is unknown:
    //   reference types -> null
    //   numbers         -> 0
    //   bool            -> false
    //   structs         -> all fields set to their defaults
    //   Nullable<T>     -> null
    static class DefaultHelper
    {
        public static T? GetDefault<T>() => default;
    }
    #endregion

    #region Q14: SafeList<T>
    class SafeList<T>
    {
        private readonly List<T> _items = new List<T>();

        public int Count => _items.Count;
        public void Add(T item) => _items.Add(item);

        public T? Get(int index) =>
            index >= 0 && index < _items.Count ? _items[index] : default;
    }
    #endregion

    #region Q15: Covariance - the 'out' keyword
    // Covariance lets you use a more derived type where a base type is expected:
    // IProducer<Dog> can be assigned to IProducer<Animal>.
    // 'out' means T is only returned (output), never taken as a parameter.
    // It works on generic interfaces and delegates, with reference types only.
    // Built-in examples: IEnumerable<out T>, Func<out TResult>.
    interface IProducer<out T>
    {
        T Produce();
    }

    class DogProducer : IProducer<Dog>
    {
        public Dog Produce() => new Dog { Name = "Rex" };
    }
    #endregion

    #region Q16: Contravariance - the 'in' keyword
    // Contravariance lets you use a more general type where a derived type is
    // expected: IConsumer<Animal> can be assigned to IConsumer<Dog>.
    // 'in' means T is only taken as input, never returned.
    // Built-in examples: Action<in T>, IComparer<in T>.
    interface IConsumer<in T>
    {
        void Consume(T item);
    }

    class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item) => item.Speak();
    }
    #endregion

    #region Q17: Covariance vs Contravariance
    // Feature      Covariance               Contravariance
    // Keyword      out                      in
    // T is used    as output (return)       as input (parameter)
    // Direction    Derived -> Base          Base -> Derived
    // Example      IEnumerable<Dog> to      Action<Animal> to
    //              IEnumerable<Animal>      Action<Dog>
    // Without either keyword a type parameter is invariant (e.g. List<T>).
    #endregion

    #region Q18: Static members in generic types
    // Each closed type gets its own copy of the static members:
    // Counter<int>.Count and Counter<string>.Count are independent.
    class Counter<T>
    {
        public static int Count;
        public Counter() => Count++;
    }
    #endregion

    #region Q19: Inheriting from a generic class
    class BaseList<T>
    {
        protected readonly List<T> Items = new List<T>();
        public virtual void Add(T item) => Items.Add(item);
        public int Count => Items.Count;
    }

    // 1. Closed: specify the type.
    class NameList : BaseList<string> { }

    // 2. Open: stay generic.
    class LoggedList<T> : BaseList<T>
    {
        public override void Add(T item)
        {
            Console.WriteLine($"Adding {item}");
            base.Add(item);
        }
    }

    // 3. Add more type parameters. Base class constraints must be repeated.
    class TaggedShelter<T, TTag> : Shelter<T> where T : Animal
    {
        public TTag? Tag { get; set; }
    }
    #endregion

    #region Q20: Cache<TKey, TValue> with expiration
    class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> _items = new();
        private readonly TimeSpan _defaultTtl;

        public Cache(TimeSpan defaultTtl) => _defaultTtl = defaultTtl;

        // Adds a new item, or replaces the existing one.
        public void Add(TKey key, TValue value, TimeSpan? ttl = null) =>
            _items[key] = (value, DateTime.UtcNow.Add(ttl ?? _defaultTtl));

        // Returns false if the key is missing or expired.
        public bool TryGet(TKey key, out TValue? value)
        {
            if (_items.TryGetValue(key, out var entry))
            {
                if (DateTime.UtcNow < entry.ExpiresAt)
                {
                    value = entry.Value;
                    return true;
                }
                _items.Remove(key); // clean up expired item
            }
            value = default;
            return false;
        }

        public TValue? Get(TKey key) => TryGet(key, out var value) ? value : default;
        public bool Contains(TKey key) => TryGet(key, out _);
        public bool Remove(TKey key) => _items.Remove(key);
    }
    #endregion

    class Program
    {
        static void Main()
        {
            #region Test Q1 - Q6
            Console.WriteLine(new Box<int>(5).Value);

            var container = new Container<string>();
            container.Add("Hello");
            Console.WriteLine(container.Get(0));

            Console.WriteLine(new Pair<string, int>("Age", 25));

            int x = 1, y = 2;
            SwapHelper.Swap(ref x, ref y);
            Console.WriteLine($"x={x}, y={y}");

            Console.WriteLine(MaxHelper.FindMax(3, 9, 4));

            var repo = new Repository<Product>();
            repo.Add(new Product { Id = 1, Name = "Laptop" });
            Console.WriteLine(repo.GetById(1)?.Name);
            #endregion

            #region Test Q7 - Q12
            Console.WriteLine(new ValueHolder<int> { Value = 10 }.HasValue);
            Console.WriteLine(new ReferenceHolder<string>().IsEmpty);
            Console.WriteLine(new Factory<Product>().Create().Id);
            new Printer<Invoice>().PrintAll(new[] { new Invoice() });

            var shelter = new Shelter<Dog>();
            shelter.Add(new Dog { Name = "Max" });
            shelter.AllSpeak();

            Console.WriteLine(new EntityManager<Customer, int>().CreateNew(7).Id);
            #endregion

            #region Test Q13 - Q19
            Console.WriteLine(DefaultHelper.GetDefault<int>());
            Console.WriteLine(new SafeList<int>().Get(100));

            IProducer<Animal> producer = new DogProducer(); // covariance
            producer.Produce().Speak();

            IConsumer<Dog> consumer = new AnimalConsumer(); // contravariance
            consumer.Consume(new Dog { Name = "Buddy" });

            _ = new Counter<int>();
            _ = new Counter<int>();
            _ = new Counter<string>();
            Console.WriteLine($"{Counter<int>.Count}, {Counter<string>.Count}"); // 2, 1

            new LoggedList<int>().Add(42);
            #endregion

            #region Test Q20
            var cache = new Cache<string, string>(TimeSpan.FromSeconds(1));
            cache.Add("user", "Ahmed");
            Console.WriteLine(cache.Get("user"));
            System.Threading.Thread.Sleep(1100);
            Console.WriteLine(cache.Contains("user")); // False (expired)
            #endregion
        }
    }
}