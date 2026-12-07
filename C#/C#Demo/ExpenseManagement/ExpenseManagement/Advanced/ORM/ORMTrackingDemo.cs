using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMTrackingDemo
    {
        public void Run()
        {
            CheckTracking();
            NoTracking();
        }

        private void CheckTracking()
        {
            using var context = new ExpenseDbContext();

            var user = context.Users.FirstOrDefault();

            if (user != null)
            {
                Console.WriteLine(
                    $"Before: {context.Entry(user).State}");

                user.Name = "Changed Name";

                Console.WriteLine(
                    $"After: {context.Entry(user).State}");
            }
        }

        private void NoTracking()
        {
            using var context = new ExpenseDbContext();

            var users = context.Users
                .AsNoTracking()
                .ToList();

            Console.WriteLine($"Users loaded: {users.Count}");
        }
    }
}
