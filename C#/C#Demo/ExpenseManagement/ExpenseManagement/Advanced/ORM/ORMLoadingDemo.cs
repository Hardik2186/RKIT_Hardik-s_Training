using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMLoadingDemo
    {
        public void Run()
        {
            EagerLoading();
            ExplicitLoading();
        }

        private void EagerLoading()
        {
            using var context = new ExpenseDbContext();

            var users = context.Users
                .Include(u => u.Role)
                .ToList();

            foreach (var user in users)
            {
                Console.WriteLine(
                    $"{user.Name} - {user.Role.RoleName}");
            }
        }

        private void ExplicitLoading()
        {
            using var context = new ExpenseDbContext();

            var user = context.Users
                .FirstOrDefault();

            if (user != null)
            {
                context.Entry(user) // it's load data when we want
                    .Reference(u => u.Role)
                    .Load();

                Console.WriteLine(
                    $"{user.Name} - {user.Role.RoleName}");
            }
        }
    }
}
