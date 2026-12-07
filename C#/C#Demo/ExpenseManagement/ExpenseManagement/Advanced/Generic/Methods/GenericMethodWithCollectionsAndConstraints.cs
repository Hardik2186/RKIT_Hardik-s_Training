using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class GenericMethodWithCollectionsAndConstraints
    {
        public void Run()
        {

            List<Expenses> expenses = new List<Expenses>
            {
                new Expenses
                {
                    id = 1,
                    amount = 100,
                    description = "Hotel Expense"
                },
                new Expenses
                {
                    id = 2,
                    amount = 200,
                    description = "Travel Expense"
                }
            };
            Console.WriteLine(FindById(expenses, 1).id);
        }

        private T FindById<T>(List<T> items, int id) where T : IEntity
        {
            foreach(T item in items)
            {
                if(item.id == id)
                {
                    return item;
                }
            }
            return default;
        }
    }
}
