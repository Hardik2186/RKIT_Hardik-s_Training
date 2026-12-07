using ExpenseManagement.Advanced.ORM.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMCrudDemo
    {
        public void Run()
        {
            /*Create();
            Read();
            Update();*/
            Delete();
        }

        private void Create()
        {
            using var context = new ExpenseDbContext();

            User user = new User
            {
                RoleID = 1,
                Name = "ORM Test User",
                Email = "ormtest@gmail.com",
                PasswordHash = "test-hash",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            context.Users.Add(user);
            context.SaveChanges();

            Console.WriteLine($"User created with ID: {user.UserID}");
        }

        private void Read()
        {
            // ExpenseDbContext context = new ExpenseDbContext();  this is also valid.
            using var context = new ExpenseDbContext();
            // here we use using because we need to clean up resouces of context so it autommatically clean up all data.

            var users = context.Users.ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"{user.UserID} - {user.Name} - {user.Email}");
            }
        }

        private void Update()
        {
            using var context = new ExpenseDbContext();

            var user = context.Users.FirstOrDefault(u => u.UserID == 1);

            if (user != null)
            {
                user.Name = "Updated User";

                context.SaveChanges();

                Console.WriteLine("User updated.");
            }
        }

        private void Delete()
        {
            using var context = new ExpenseDbContext();

            var user = context.Users.FirstOrDefault(u => u.UserID == 49);

            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();

                Console.WriteLine("User deleted.");
            }
        }
    }
}
