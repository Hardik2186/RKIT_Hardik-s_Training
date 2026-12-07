using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.AccessModifiers
{
    internal class AccessModifierDemo
    {
        public void Run()
        {
            Employee employee = new Employee();

            Console.WriteLine("===== Access From Demo Class =====");

            Console.WriteLine($"Name : {employee.Name}");

            Console.WriteLine($"Company : {employee.Company}");

            Console.WriteLine($"Project : {employee.CurrentProject}");

            employee.DisplayEmployeeDetails();

            Manager manager = new Manager();

            manager.DisplayManagerAccess();
        }
    }
}
