using System;
using System.Collections.Generic;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class CollectionComparison
    {
        public void Run()
        {
            List<string> list = new List<string>
            {
                "Hardik",
                "Rahul",
                "Jay"
            };

            Dictionary<int, string> dictionary = new Dictionary<int, string>
            {
                { 101, "Hardik" },
                { 102, "Rahul" },
                { 103, "Jay" }
            };

            HashSet<string> hashSet = new HashSet<string>
            {
                "Hardik",
                "Rahul",
                "Jay"
            };

            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Hardik");
            queue.Enqueue("Rahul");
            queue.Enqueue("Jay");

            Stack<string> stack = new Stack<string>();

            stack.Push("Hardik");
            stack.Push("Rahul");
            stack.Push("Jay");

            Console.WriteLine("List:");
            Console.WriteLine("Ordered collection with index access.");

            Console.WriteLine("\nDictionary:");
            Console.WriteLine("Stores Key-Value pairs.");

            Console.WriteLine("\nHashSet:");
            Console.WriteLine("Stores unique values.");

            Console.WriteLine("\nQueue:");
            Console.WriteLine("FIFO - First In, First Out.");

            Console.WriteLine("\nStack:");
            Console.WriteLine("LIFO - Last In, First Out.");
        }
    }
}