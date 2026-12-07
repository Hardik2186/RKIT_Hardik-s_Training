using ExpenseReimbursementSystem.Authentication;
using ExpenseReimbursementSystem.Entities;

namespace ExpenseReimbursementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CurrentUser.user = new Login().Run();

            if (CurrentUser.user != null)
            {
                new MainMenu().Run();
            }
        }
    }
}