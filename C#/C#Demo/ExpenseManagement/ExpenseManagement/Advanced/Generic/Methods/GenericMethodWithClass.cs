using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class GenericMethodWithClass
    {
        public void Run()
        {
            MethodContainer<Expenses> container =new MethodContainer<Expenses>();

            Expenses expenses = new Expenses
            {
                id = 1,
                amount = 500,
                description = "Hotel"
            };

            container.Display(expenses, "Expense Data");
        }
    }

    internal class MethodContainer<T> where T : IEntity
    {
        public void Display<T2>(T item, T2 value)
        {
            Console.WriteLine($"T: {item.id}");
            Console.WriteLine($"T2: {value}");
        }
    }
}
