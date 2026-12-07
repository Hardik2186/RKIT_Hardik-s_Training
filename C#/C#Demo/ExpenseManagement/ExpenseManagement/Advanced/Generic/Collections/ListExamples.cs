using System;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class ListExamples
    {
        public void Run()
        {
            // 1. Creating a List
            List<string> employees = new List<string>();


            // 2. Add()
            employees.Add("Hardik");
            employees.Add("Rahul");
            employees.Add("Jay");

            Console.WriteLine("After Add:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }


            // 3. AddRange()
            employees.AddRange(new List<string>
            {
                "Amit",
                "Raj",
                "Neel"
            });


            // 4. Access element
            string firstEmployee = employees[0];

            Console.WriteLine($"\nFirst Employee: {firstEmployee}");


            // 5. Update element
            employees[0] = "Hardik Hadiya";

            Console.WriteLine($"Updated First Employee: {employees[0]}");


            // 6. Insert()
            employees.Insert(1, "New Employee");
            
            Console.WriteLine("\nAfter Insert:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }


            // 7. Remove()
            employees.Remove("New Employee");


            // 8. RemoveAt()
            employees.RemoveAt(0);


            // 9. RemoveAll()
            employees.RemoveAll(employee => employee.StartsWith("A"));


            // 10. Contains()
            bool exists = employees.Contains("Rahul");

            Console.WriteLine($"\nRahul exists: {exists}");


            // 11. IndexOf()
            int index = employees.IndexOf("Rahul");

            Console.WriteLine($"Rahul Index: {index}");


            // 12. Count
            Console.WriteLine($"Number of Employees: {employees.Count}");


            // 13. Find()
            string? employeeStartingWithR = employees.Find(employee => employee.StartsWith("R"));

            Console.WriteLine($"Employee starting with R: {employeeStartingWithR}");


            // 14. FindAll()
            List<string> employeesStartingWithR = employees.FindAll(employee => employee.StartsWith("R"));

            Console.WriteLine("\nEmployees starting with R:");

            foreach (string employee in employeesStartingWithR)
            {
                Console.WriteLine(employee);
            }


            // 15. Exists()
            bool hasEmployeeStartingWithR =
                employees.Exists(employee => employee.StartsWith("R"));

            Console.WriteLine($"\nEmployee starting with R exists: {hasEmployeeStartingWithR}");


            // 16. Sort()
            employees.Sort();

            Console.WriteLine("\nSorted:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }


            // 17. Reverse()
            employees.Reverse();

            Console.WriteLine("\nReversed:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 18. Clear()
            employees.Clear();

            Console.WriteLine($"\nCount after Clear: {employees.Count}");
        }
    }
}
