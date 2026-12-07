using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.DataTables
{
    internal class ExpenseDataTable
    {
        public void Run()
        {
            DataTable expenseTable = new DataTable("ExpenseClaims");

            expenseTable.Columns.Add("ExpenseId", typeof(int));
            expenseTable.Columns.Add("EmployeeId", typeof(int));
            expenseTable.Columns.Add("Category", typeof(string));
            expenseTable.Columns.Add("Amount", typeof(decimal));
            expenseTable.Columns.Add("ExpenseDate", typeof(DateTime));
            expenseTable.Columns.Add("Status", typeof(string));

            expenseTable.Rows.Add(1,101,"Travel",2500.00m,new DateTime(2026, 8, 10),"Pending");
            expenseTable.Rows.Add(2,102,"Food",850.50m,new DateTime(2026, 8, 11),"Approved");
            expenseTable.Rows.Add(3,101,"Hotel",4500.00m,new DateTime(2026, 8, 12),"Pending");
            expenseTable.Rows.Add(4,103,"Transport",1200.00m,new DateTime(2026, 8, 13),"Rejected");

            foreach (DataRow row in expenseTable.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"Employee: {row["EmployeeId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}, " +
                    $"Date: {row["ExpenseDate"]}, " +
                    $"Status: {row["Status"]}"
                );
            }
            
            // this is how we use it but if we want to work in same column for any times than we use DataColumn
            //expenseTable.Columns["Amount"].AllowDBNull= false;
        }

    }
}
