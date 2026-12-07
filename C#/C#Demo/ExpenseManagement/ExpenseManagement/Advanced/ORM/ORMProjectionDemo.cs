using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMProjectionDemo
    {
        public void Run()
        {
            using var context = new ExpenseDbContext();

            var users = context.Users
                .Select(u => new
                {
                    u.UserID,
                    u.Name,
                    u.Email
                })
                .ToList();

            foreach (var user in users)
            {
                Console.WriteLine(
                    $"{user.UserID} - {user.Name} - {user.Email}");
            }
        }
    }
}
