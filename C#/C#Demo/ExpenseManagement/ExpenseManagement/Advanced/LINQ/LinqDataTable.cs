using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.LINQ
{
    public class LinqDataTable
    {
        /// <summary>
        /// Demonstrates using LINQ to query, filter, sort, group, and aggregate data in a DataTable.
        /// </summary>
        public void Run()
        {
            DataTable expenseTable = new DataTable("ExpenseClaims");

            expenseTable.Columns.Add("ExpenseId", typeof(int));
            expenseTable.Columns.Add("EmployeeId", typeof(int));
            expenseTable.Columns.Add("Category", typeof(string));
            expenseTable.Columns.Add("Amount", typeof(decimal));
            expenseTable.Columns.Add("Status", typeof(string));

            expenseTable.Rows.Add(1, 101, "Travel", 5000, "Approved");
            expenseTable.Rows.Add(2, 102, "Food", 1500, "Pending");
            expenseTable.Rows.Add(3, 101, "Office", 3000, "Approved");
            expenseTable.Rows.Add(4, 103, "Travel", 7000, "Pending");

            // Convert DataTable rows into LINQ sequence
            List<DataRow> expensiveClaims = expenseTable.AsEnumerable()
                .Where(row => row.Field<decimal>("Amount") > 3000)
                .ToList();

            List<string> categories = expenseTable.AsEnumerable()
                .Select(row => row.Field<string>("Category"))
                .Distinct()
                .ToList();

            List<DataRow> sortedClaims = expenseTable.AsEnumerable()
                .OrderByDescending(row => row.Field<decimal>("Amount"))
                .ToList();

            bool hasPending = expenseTable.AsEnumerable()
                .Any(row => row.Field<string>("Status") == "Pending");

            int claimCount = expenseTable.AsEnumerable()
                .Count();

            decimal totalAmount = expenseTable.AsEnumerable()
                .Sum(row => row.Field<decimal>("Amount"));

            // Group expenses by category
            var categorySummary = expenseTable.AsEnumerable()
                .GroupBy(row => row.Field<string>("Category"))
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(row => row.Field<decimal>("Amount"))
                })
                .ToList();

            Console.WriteLine("Claims above 3000:");

            foreach (DataRow row in expensiveClaims)
            {
                Console.WriteLine(row.Field<decimal>("Amount"));
            }

            Console.WriteLine("\nCategories:");

            foreach (string category in categories)
            {
                Console.WriteLine(category);
            }

            Console.WriteLine($"\nHas Pending Claim: {hasPending}");
            Console.WriteLine($"Total Claims: {claimCount}");
            Console.WriteLine($"Total Amount: {totalAmount}");

            Console.WriteLine("\nCategory Summary:");

            foreach (var item in categorySummary)
            {
                Console.WriteLine($"{item.Category}: {item.Count} claims, Total: {item.Total}");
            }
        }
    }
}