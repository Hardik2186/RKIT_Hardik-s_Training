using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMTransactionDemo
    {
        public void Run()
        {
            using var context = new ExpenseDbContext();

            using var transaction = context.Database.BeginTransaction();

            try
            {
                // Perform multiple database operations here

                context.SaveChanges();

                transaction.Commit();

                Console.WriteLine("Transaction committed.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine($"Transaction rolled back: {ex.Message}");
            }
        }
    }
}
