using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.ExtensionMethods
{
    public class ExtensionMethodsDemo
    {
        public void Run()
        {
            Console.WriteLine("===== Employee Extension Methods =====");

            Employee employee = new Employee(
                101,
                "Hardik",
                60000,
                "IT");

            Console.WriteLine(employee.GetAnnualSalary());

            Console.WriteLine(employee.HasHighSalary(50000));

            Console.WriteLine(employee.GetDisplayName());

            Console.WriteLine();

            Console.WriteLine("===== String Extension =====");

            string name = "Hardik Hadiya";

            Console.WriteLine(name.IsLong());

            Console.WriteLine();

            Console.WriteLine("===== int Extension =====");

            int number = 20;

            Console.WriteLine(number.IsEven());

            Console.WriteLine();

            Console.WriteLine("===== decimal Extension =====");

            decimal amount = 1250.5678m;

            Console.WriteLine(amount.RoundAmount());

            Console.WriteLine();

            Console.WriteLine("===== DateTime Extension =====");

            DateTime date = DateTime.Now;

            Console.WriteLine(date.IsWeekend());

            Console.WriteLine();

            Console.WriteLine("===== Collection Extensions =====");

            List<int> numbers = new List<int>
            {
                10,
                20,
                30,
                40
            };

            Console.WriteLine(numbers.IsNullOrEmpty());

            Console.WriteLine(numbers.SumValues());
        }
    }
}
