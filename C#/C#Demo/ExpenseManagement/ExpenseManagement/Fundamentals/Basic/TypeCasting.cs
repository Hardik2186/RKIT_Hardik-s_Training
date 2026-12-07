using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Basic
{
    internal class TypeCasting
    {
        public void Run()
        {
            // Implicit casting
            int number = 100;
            long bigNumber = number;
            Console.WriteLine(bigNumber);

            // Explicit casting
            double price = 100.75;
            int wholePrice = (int)price;
            Console.WriteLine(wholePrice);

            // Parse
            int parsedNumber = int.Parse("500");
            decimal parsedAmount = decimal.Parse("1500.50");
            Console.WriteLine(parsedNumber);
            Console.WriteLine(parsedAmount);

            // TryParse
            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();
            if (double.TryParse(input, out double result))
            {
                int x = (int)result;
                Console.WriteLine($"Valid number: {result},{x}");
            }
            else
                Console.WriteLine("Invalid number");

            // Convert number to string
            int id = 101;
            string idText = id.ToString();
            Console.WriteLine(idText);

            // var
            var employeeName = "Hardik";
            var employeeId = 101;
            Console.WriteLine(employeeName);
            Console.WriteLine(employeeId);

            // object
            object value = 100;
            value = new {
                Name= "Hardik",
                Age= 20
            };
            Console.WriteLine(value);

            // Nullable value type
            int? optionalAge = null;
            Console.WriteLine(optionalAge);
            optionalAge = 21;
            Console.WriteLine(optionalAge);

            // Null-coalescing operator
            string? department = null;
            string finalDepartment = department ?? "Not Assigned";
            Console.WriteLine(finalDepartment);
        }
    }
}
