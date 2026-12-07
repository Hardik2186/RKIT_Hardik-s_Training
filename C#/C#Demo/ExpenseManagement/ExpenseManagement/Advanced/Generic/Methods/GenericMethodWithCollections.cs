using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class GenericMethodWithCollections
    {
        public void Run()
        {
            List<int> intList = new List<int> { 10, 20, 30 };
            PrintAll(intList);
            List<string> stringList = new List<string> { "Hardik", "Hadiya"};
            PrintAll(stringList);

        }
        private void PrintAll<T>(List<T> items)
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
