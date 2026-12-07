using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Basic
{
    internal class BasicDataTypes
    {
        public void Run()
        {
            int employeeId = 101;
            string employeeName = "Hardik";
            decimal salary = 50000.50m;
            double percentage = 85.5;
            char grade = 'A';
            bool isActive = true;

            Console.WriteLine(employeeId);
            Console.WriteLine(employeeName);
            Console.WriteLine(salary);
            Console.WriteLine(percentage);
            Console.WriteLine(grade);
            Console.WriteLine(isActive);

            //input
            Console.Write("Enter your name: ");
            string? name = Console.ReadLine();

            //input in integer datatype
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine()); // if we not write this convert.ToInt32 then it throw error

            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");

            const double Pi = 3.14159;
            Console.WriteLine($"Pi: {Pi}");
        }
    }
}
