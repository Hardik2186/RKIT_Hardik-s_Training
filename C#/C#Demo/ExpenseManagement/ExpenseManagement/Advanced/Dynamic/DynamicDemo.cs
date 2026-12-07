using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Dynamic
{
    internal class DynamicDemo
    {
        /// <summary>
        /// Demonstrates the use of the dynamic data type with different runtime values.
        /// </summary>
        public void Run()
        {
            dynamic value = "Hardik";

            Console.WriteLine(value);
            Console.WriteLine(value.ToLower());
            Console.WriteLine(value.ToUpper());
            Console.WriteLine(value.GetType());


            value = 100;

            Console.WriteLine(value);
            Console.WriteLine(value + 50);
            Console.WriteLine(value.GetType());

            
        }
    }
}

// useful for unknown data,api
// lesss intellisense