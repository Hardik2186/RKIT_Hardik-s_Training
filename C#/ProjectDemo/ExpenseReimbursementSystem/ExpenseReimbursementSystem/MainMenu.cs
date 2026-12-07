using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Menus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseReimbursementSystem
{
    internal class MainMenu
    {
        /// <summary>
        /// Displays the menu based on the current user's role and runs the corresponding role-specific menu.
        /// </summary>
        public void Run()
        {
            switch (CurrentUser.user.roleId)
            {
                case 1:
                    Console.WriteLine("_____Employee Menu_____");
                    Console.WriteLine();
                    new EmployeeMenu().Run();
                    break;
                case 2:
                    Console.WriteLine("_____HR Menu_____");
                    Console.WriteLine();
                    new HRMenu().Run();
                    break;
                case 3:
                    Console.WriteLine("_____Accountant Menu_____");
                    Console.WriteLine();
                    new AccountantMenu().Run();
                    break;
                case 4:
                    Console.WriteLine("_____Admin Menu_____");
                    Console.WriteLine();
                    new AdminMenu().Run();
                    break;
                default:
                    Console.WriteLine("Invlaid Role");
                    break;
            }
        }
    }
}
