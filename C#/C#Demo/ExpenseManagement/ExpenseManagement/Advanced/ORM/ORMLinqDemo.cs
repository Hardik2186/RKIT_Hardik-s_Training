using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMLinqDemo
    {
        public void Run()
        {
            GetActiveUsers();
            GetUsersByRole();
            GetHighValueClaims();
            GetUserNames();
        }

        private void GetActiveUsers()
        {
            using var context = new ExpenseDbContext();

            var users = context.Users
                .Where(u => u.IsActive)
                .ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"{user.UserID} - {user.Name}");
            }
        }

        private void GetUsersByRole()
        {
            using var context = new ExpenseDbContext();

            var users = context.Users
                .Where(u => u.RoleID == 1)
                .ToList();

            // only employees
            foreach (var user in users)
            {
                Console.WriteLine($"{user.Name}");
            }
        }

        private void GetHighValueClaims()
        {
            using var context = new ExpenseDbContext();

            var claims = context.ExpenseClaims
                .Where(e => e.Amount > 5000)
                .OrderByDescending(e => e.Amount)
                .ToList();

            foreach (var claim in claims)
            {
                Console.WriteLine($"{claim.ExpenseID} - {claim.Amount}");
            }
        }

        private void GetUserNames()
        {
            using var context = new ExpenseDbContext();

            var names = context.Users
                .Select(u => u.Name)
                .ToList();

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
