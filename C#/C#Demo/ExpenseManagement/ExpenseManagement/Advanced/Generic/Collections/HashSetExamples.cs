using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class HashSetExamples
    {
        public void Run()
        {
            // 1. Creating a HashSet
            HashSet<string> employees = new HashSet<string>();

            // 2. Add()
            employees.Add("Hardik");
            employees.Add("Rahul");
            employees.Add("Jay");

            Console.WriteLine("After Add:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 3. Duplicate value
            bool added = employees.Add("Hardik");

            Console.WriteLine($"\nHardik added again: {added}");

            // 4. Contains()
            bool exists = employees.Contains("Rahul");

            Console.WriteLine($"Rahul exists: {exists}");

            // 5. Remove()
            employees.Remove("Jay");

            // 6. Count
            Console.WriteLine($"\nNumber of Employees: {employees.Count}");

            // 7. UnionWith()
            HashSet<string> newEmployees = new HashSet<string>
            {
                "Amit",
                "Raj",
                "Hardik"
            };

            employees.UnionWith(newEmployees);

            Console.WriteLine("\nAfter Union:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 8. IntersectWith()
            HashSet<string> commonEmployees = new HashSet<string>
            {
                "Hardik",
                "Raj"
            };

            employees.IntersectWith(commonEmployees);

            Console.WriteLine("\nAfter Intersection:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 9. ExceptWith()
            HashSet<string> removeEmployees = new HashSet<string>
            {
                "Raj"
            };

            employees.ExceptWith(removeEmployees);

            Console.WriteLine("\nAfter Difference:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 10. IsSubsetOf()
            HashSet<string> subset = new HashSet<string>
            {
                "Hardik"
            };

            bool isSubset = subset.IsSubsetOf(employees);

            Console.WriteLine($"\nIs Subset: {isSubset}");

            // 11. IsSupersetOf()
            bool isSuperset = employees.IsSupersetOf(subset);

            Console.WriteLine($"Is Superset: {isSuperset}");

            // 12. Clear()
            employees.Clear();

            Console.WriteLine($"\nCount after Clear: {employees.Count}");
        }
    }
}