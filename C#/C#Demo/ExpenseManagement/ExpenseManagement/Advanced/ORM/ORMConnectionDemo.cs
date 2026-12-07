using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMConnectionDemo
    {
        public void Run()
        {
            using var context = new ExpenseDbContext();

            bool connected = context.Database.CanConnect();

            Console.WriteLine($"Database Connected: {connected}");
        }
    }
}
