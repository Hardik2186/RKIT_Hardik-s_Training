using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMRelationshipDemo
    {
        public void Run()
        {
            GetUsersWithRoles();
        }

        private void GetUsersWithRoles()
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
    }
}
