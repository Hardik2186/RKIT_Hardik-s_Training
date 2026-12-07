using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class StackExamples
    {
        public void Run()
        {
            // 1. Creating a Stack
            Stack<string> pages = new Stack<string>();

            // 2. Push()
            pages.Push("Home");
            pages.Push("Employees");
            pages.Push("Expenses");

            Console.WriteLine("After Push:");

            foreach (string page in pages)
            {
                Console.WriteLine(page);
            }

            // 3. Peek()
            string currentPage = pages.Peek();

            Console.WriteLine($"\nCurrent Page: {currentPage}");

            // 4. Pop()
            string removedPage = pages.Pop();

            Console.WriteLine($"Removed Page: {removedPage}");

            // 5. Contains()
            bool exists = pages.Contains("Home");

            Console.WriteLine($"Home exists: {exists}");

            // 6. Count
            Console.WriteLine($"Number of Pages: {pages.Count}");

            // 7. Push another page
            pages.Push("Reports");

            // 8. Pop remaining pages
            Console.WriteLine("\nRemoving Pages:");

            while (pages.Count > 0)
            {
                Console.WriteLine(pages.Pop());
            }

            // 9. Clear()
            pages.Clear();

            Console.WriteLine($"\nCount after Clear: {pages.Count}");
        }
    }
}