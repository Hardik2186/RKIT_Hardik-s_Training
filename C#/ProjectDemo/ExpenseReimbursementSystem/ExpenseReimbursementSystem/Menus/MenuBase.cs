using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseReimbursementSystem.Menus
{
    /// <summary>
    /// Defines the common structure and behavior for role-specific menus.
    /// </summary>
    internal abstract class MenuBase
    {
        // Gets the title displayed at the top of the menu.
        protected abstract string title { get; }

        // Gets the available menu options and their corresponding actions.
        protected abstract Dictionary<int, (string label,Action Action)> options { get; }

        /// <summary>
        /// Displays the menu, handles user input, and executes the selected action.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.WriteLine($"______{title}______");
                foreach(var option in options)
                {
                    Console.WriteLine($"{option.Key}. {option.Value.label}");
                }
                Console.WriteLine("0. Logout");

                Console.Write("Enter Choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 0) return;

                if (options.TryGetValue(choice, out var selected))
                    selected.Action();
                else
                    Console.WriteLine("Invalid choice.");
            }
        }
    }
}
