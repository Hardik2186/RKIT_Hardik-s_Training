using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.AccessModifiers
{
    internal class Manager : Employee
    {
        public void DisplayManagerAccess()
        {
            Console.WriteLine("\n===== Access From Manager =====");

            Console.WriteLine($"Name : {Name}");

            Console.WriteLine($"Department : {Department}");

            Console.WriteLine($"Company : {Company}");

            Console.WriteLine($"Project : {CurrentProject}");

            Console.WriteLine($"Employee Code : {EmployeeCode}");

            // Salary is not accessible
            // Console.WriteLine(Salary);
        }
    }
}
