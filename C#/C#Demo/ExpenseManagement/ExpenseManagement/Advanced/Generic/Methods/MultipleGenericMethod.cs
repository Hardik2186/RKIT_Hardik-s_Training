using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class MultipleGenericMethod
    {
        /// <summary>
        /// Demonstrates generic methods with one and multiple generic type parameters.
        /// </summary>
        public void Run()
        {
            // for GetFirst Function
            int firstValue = GetFirst(100, 200);
            Console.WriteLine("First Value is "+ firstValue);

            //for Display Function
            Display(101, "Travel Expense");

        }

        /// <summary>
        /// Returns the first value from two values of the same type.
        /// </summary>
        private T GetFirst<T>(T first, T second)
        {
            return first;
        }

        /// <summary>
        /// Displays two values that can be of different types.
        /// </summary>
        private void Display<T1, T2>(T1 first, T2 second)
        {
            Console.WriteLine($"First: {first}");
            Console.WriteLine($"Second: {second}");
        }
    }
}
