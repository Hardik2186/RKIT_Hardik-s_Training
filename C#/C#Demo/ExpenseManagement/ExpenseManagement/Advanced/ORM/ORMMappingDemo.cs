using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMMappingDemo
    {
        public void Run()
        {
            using var context = new ExpenseDbContext();

            var user = context.Users.FirstOrDefault();

            if (user != null)
            {
                Console.WriteLine($"User ID: {user.UserID}");
                Console.WriteLine($"Name: {user.Name}");
                Console.WriteLine($"Email: {user.Email}");
            }
        }
    }
}
