using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class GenericMethodWithConstraints
    {
        /// <summary>
        /// Demonstrates calling a generic method with an interface constraint.
        /// </summary>
        public void Run()
        {
            Employees employeeData = new Employees
            {
                id = 1,
                name = "Hardik"
            };

            Expenses expenseData = new Expenses
            {
                id = 101,
                amount = 400,
                description = "Hardik"

            };

            PrintId(employeeData);
            PrintId(expenseData);

        }

        /// <summary>
        /// Prints the ID of an object that implements IEntity.
        /// </summary>
        private void PrintId<T>(T id) where T : IEntity
        {
            Console.WriteLine($"Id is {id}");
        }
    }
}
