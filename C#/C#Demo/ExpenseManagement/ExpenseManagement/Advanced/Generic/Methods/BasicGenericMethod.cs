using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class BasicGenericMethod
    {
        public void Run()
        {
            int id = GetValue<int>(1);
            string name = GetValue("Hardik");//this is second approch

            Console.WriteLine($"Id : {id}");
            Console.WriteLine($"Name : {name}");

        }
        private T GetValue<T>(T value)
        {
            return value;
        }
    }
}
