using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class DictionaryExamples
    {
        public void Run()
        {
            // 1. Creating a Dictionary
            Dictionary<int, string> employees = new Dictionary<int, string>();

            // 2. Add()
            employees.Add(101, "Hardik");
            employees.Add(102, "Rahul");
            employees.Add(103, "Jay");

            Console.WriteLine("After Add:");

            foreach (KeyValuePair<int, string> employee in employees)
            {
                Console.WriteLine($"Id: {employee.Key}, Name: {employee.Value}");
            }

            // 3. Access value
            string employeeName = employees[101];

            Console.WriteLine($"\nEmployee 101: {employeeName}");

            // 4. Update value
            employees[101] = "Hardik Hadiya";

            Console.WriteLine($"Updated Employee 101: {employees[101]}");

            // 5. Add using index
            employees[104] = "Amit";

            // 6. ContainsKey()
            bool hasKey = employees.ContainsKey(102);

            Console.WriteLine($"\nEmployee 102 exists: {hasKey}");

            // 7. ContainsValue()
            bool hasValue = employees.ContainsValue("Rahul");

            Console.WriteLine($"Rahul exists: {hasValue}");

            // 8. TryGetValue()
            if (employees.TryGetValue(103, out string? name))
            {
                Console.WriteLine($"Employee 103: {name}");
            }

            // 9. Remove()
            employees.Remove(104);

            // 10. Count
            Console.WriteLine($"\nNumber of Employees: {employees.Count}");

            // 11. Keys
            Console.WriteLine("\nEmployee IDs:");

            foreach (int id in employees.Keys)
            {
                Console.WriteLine(id);
            }

            // 12. Values
            Console.WriteLine("\nEmployee Names:");

            foreach (string employee in employees.Values)
            {
                Console.WriteLine(employee);
            }

            // 13. Iterating Dictionary
            Console.WriteLine("\nAll Employees:");

            foreach (KeyValuePair<int, string> employee in employees)
            {
                Console.WriteLine($"Id: {employee.Key}, Name: {employee.Value}");
            }

            // 14. Clear()
            employees.Clear();

            Console.WriteLine($"\nCount after Clear: {employees.Count}");
        }
    }
}