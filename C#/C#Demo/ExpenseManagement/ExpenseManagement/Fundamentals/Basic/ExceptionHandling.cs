using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Basic
{
    internal class ExceptionHandling
    {
        public void Run()
        {
            BasicTryCatch();
            MultipleCatch();
            FinallyExample();
            ThrowExample();
            ThrowWithCustomMessage();
            CustomExceptionExample();
            TryParseExample();
        }

        private void BasicTryCatch()
        {
            // Basic try-catch
            try
            {
                int number = int.Parse("abc");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format Error: {ex.Message}");
            }
        }

        private void MultipleCatch()
        {
            // Multiple catch blocks
            try
            {
                int[] numbers = { 10, 20, 30 };
                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Index Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void FinallyExample()
        {
            // Finally always executes
            try
            {
                int result = 10 / 2;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally executed");
            }
        }

        private void ThrowExample()
        {
            // Throw an exception manually
            int age = 15;

            if (age < 18)
                throw new Exception("Age must be 18 or above.");
        }

        private void ThrowWithCustomMessage()
        {
            // Throw specific exception
            decimal amount = -500;

            try
            {
                if (amount < 0)
                    throw new ArgumentException("Amount cannot be negative.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void CustomExceptionExample()
        {
            // Custom exception
            try
            {
                int salary = 10000;

                if (salary < 15000)
                    throw new InvalidSalaryException("Salary is below the minimum limit.");
            }
            catch (InvalidSalaryException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void TryParseExample()
        {
            // Avoid exception when possible
            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number))
                Console.WriteLine($"Number: {number}");
            else
                Console.WriteLine("Invalid number.");
        }
    }
    public class InvalidSalaryException : Exception
    {
        public InvalidSalaryException(string message) : base(message)
        {
        }
    }
}
