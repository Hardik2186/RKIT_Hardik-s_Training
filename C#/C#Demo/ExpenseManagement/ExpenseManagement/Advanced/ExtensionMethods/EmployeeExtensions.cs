using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpenseManagement.Advanced.ExtensionMethods
{
    public static class EmployeeExtensions
    {
        // Extension method for Employee
        public static decimal GetAnnualSalary(this Employee employee)
        {
            return employee.Salary * 12;
        }

        // Extension method with an additional parameter
        public static bool HasHighSalary(this Employee employee, decimal limit)
        {
            return employee.Salary > limit;
        }

        // Extension method returning string
        public static string GetDisplayName(this Employee employee)
        {
            return $"{employee.Id} - {employee.Name}";
        }

        // Extension method for string
        public static bool IsLong(this string value)
        {
            return value.Length > 10;
        }

        // Extension method for int
        public static bool IsEven(this int value)
        {
            return value % 2 == 0;
        }

        // Extension method for decimal
        public static decimal RoundAmount(this decimal amount)
        {
            return Math.Round(amount, 2);
        }

        // Extension method for DateTime
        public static bool IsWeekend(this DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday ||
                   date.DayOfWeek == DayOfWeek.Sunday;
        }

        // Generic extension method for collections
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> collection)
        {
            return collection == null || !collection.Any();
        }

        // Extension method for List<int>
        public static int SumValues(this List<int> numbers)
        {
            return numbers.Sum();
        }
    }
}