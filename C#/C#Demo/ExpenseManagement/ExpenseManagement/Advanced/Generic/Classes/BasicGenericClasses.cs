using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Classes
{
    /// <summary>
    /// Initializes a new Box with the specified value.
    /// </summary>
    public class Box<T>
    {
        public T value { get; set; }

        public Box(T value)
        {
            this.value = value;
        }

        /// <summary>
        /// Displays the value stored in the box.
        /// </summary>
        public void Display()
        {
            Console.WriteLine($"Value is {value}");
        }
    }

    /// <summary>
    /// Displays the key and value stored in the pair.
    /// </summary>
    public class Pair<TKey, TValue>
    {
        public TKey key { get; set; }
        public TValue value { get; set; }

        public Pair(TKey key, TValue value)
        {
            this.key = key;
            this.value = value;
        }

        
        /// <summary>
        /// Initializes a new Pair with the specified key and value.
        /// </summary>
        public void Display()
        {
            Console.WriteLine($"The Key is {key} \nThe Value is {value}");
        }
    }
}
