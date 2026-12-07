using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class QueueExamples
    {
        public void Run()
        {
            // 1. Creating a Queue
            Queue<string> employees = new Queue<string>();

            // 2. Enqueue()
            employees.Enqueue("Hardik");
            employees.Enqueue("Rahul");
            employees.Enqueue("Jay");

            Console.WriteLine("After Enqueue:");

            foreach (string employee in employees)
            {
                Console.WriteLine(employee);
            }

            // 3. Peek()
            string firstEmployee = employees.Peek();

            Console.WriteLine($"\nFirst Employee: {firstEmployee}");

            // 4. Dequeue()
            string removedEmployee = employees.Dequeue();

            Console.WriteLine($"Removed Employee: {removedEmployee}");

            // 5. Contains()
            bool exists = employees.Contains("Rahul");

            Console.WriteLine($"Rahul exists: {exists}");

            // 6. Count
            Console.WriteLine($"Number of Employees: {employees.Count}");

            // 7. Enqueue another employee
            employees.Enqueue("Amit");

            // 8. Dequeue remaining employees
            Console.WriteLine("\nProcessing Employees:");

            while (employees.Count > 0)
            {
                Console.WriteLine(employees.Dequeue());
            }

            // 9. Clear()
            employees.Clear();

            Console.WriteLine($"\nCount after Clear: {employees.Count}");
        }
    }
}