using System;
using System.Data;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataViewDemo
    {
        public void Run()
        {
            DataTable expenseTable = new DataTable("ExpenseClaims");

            // Create columns
            DataColumn expenseIdColumn = new DataColumn("ExpenseId", typeof(int));
            expenseIdColumn.AutoIncrement = true;
            expenseIdColumn.AutoIncrementSeed = 1;
            expenseIdColumn.AutoIncrementStep = 1;
            expenseIdColumn.AllowDBNull = false;

            DataColumn employeeIdColumn = new DataColumn("EmployeeId", typeof(int));
            employeeIdColumn.AllowDBNull = false;

            DataColumn categoryColumn = new DataColumn("Category", typeof(string));
            categoryColumn.AllowDBNull = false;

            DataColumn amountColumn = new DataColumn("Amount", typeof(decimal));
            amountColumn.AllowDBNull = false;

            DataColumn statusColumn = new DataColumn("Status", typeof(string));
            statusColumn.DefaultValue = "Pending";

            // Add columns to DataTable
            expenseTable.Columns.Add(expenseIdColumn);
            expenseTable.Columns.Add(employeeIdColumn);
            expenseTable.Columns.Add(categoryColumn);
            expenseTable.Columns.Add(amountColumn);
            expenseTable.Columns.Add(statusColumn);

            // Set ExpenseId as Primary Key
            expenseTable.PrimaryKey = new DataColumn[]
            {
                expenseIdColumn
            };

            // Add rows
            expenseTable.Rows.Add(101, "Travel", 500, "Pending");
            expenseTable.Rows.Add(102, "Food", 1200, "Approved");
            expenseTable.Rows.Add(103, "Office", 800, "Pending");
            expenseTable.Rows.Add(104, "Travel", 1500, "Approved");
            expenseTable.Rows.Add(105, "Food", 700, "Rejected");
            expenseTable.Rows.Add(106, "Office", 2000, "Approved");

            // Select() - Search rows
            DataRow[] selectedRows = expenseTable.Select("Status = 'Approved'");

            Console.WriteLine("\nApproved Expenses:");

            foreach (DataRow row in selectedRows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"EmployeeId: {row["EmployeeId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}, " +
                    $"Status: {row["Status"]}"
                );
            }

            // Select() with multiple conditions
            DataRow[] highExpenses = expenseTable.Select(
                "Status = 'Approved' AND Amount > 1000"
            );

            Console.WriteLine("\nApproved Expenses Above 1000:");

            foreach (DataRow row in highExpenses)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}"
                );
            }

            // Select() with Sort
            DataRow[] sortedRows = expenseTable.Select(
                "",
                "Amount DESC"
            );

            Console.WriteLine("\nExpenses Sorted By Amount DESC:");

            foreach (DataRow row in sortedRows)
            {
                Console.WriteLine(
                    $"Id: {row["ExpenseId"]}, " +
                    $"Category: {row["Category"]}, " +
                    $"Amount: {row["Amount"]}"
                );
            }

            // Compute() - Calculate total amount
            object totalAmount = expenseTable.Compute(
                "SUM(Amount)",
                ""
            );

            Console.WriteLine($"\nTotal Amount: {totalAmount}");

            // Compute() - Calculate average amount
            object averageAmount = expenseTable.Compute(
                "AVG(Amount)",
                "" // filter
            );

            Console.WriteLine($"Average Amount: {averageAmount}");

            // Compute() with Filter
            object approvedTotal = expenseTable.Compute(
                "SUM(Amount)",
                "Status = 'Approved'"
            );

            Console.WriteLine($"Approved Total: {approvedTotal}");

            // Compute() with another Filter
            object travelTotal = expenseTable.Compute(
                "SUM(Amount)",
                "Category = 'Travel'"
            );

            Console.WriteLine($"Travel Total: {travelTotal}");

            // Create DataView
            DataView expenseView = new DataView(expenseTable);

            // DataView Filter
            expenseView.RowFilter = "Status = 'Pending'";

            Console.WriteLine("\nPending Expenses:");

            foreach (DataRowView rowView in expenseView)
            {
                Console.WriteLine(
                    $"Id: {rowView["ExpenseId"]}, " +
                    $"Category: {rowView["Category"]}, " +
                    $"Amount: {rowView["Amount"]}, " +
                    $"Status: {rowView["Status"]}"
                );
            }

            // DataView Sort
            expenseView.RowFilter = "";
            expenseView.Sort = "Amount DESC";

            Console.WriteLine("\nExpenses Sorted By Amount DESC Using DataView:");

            foreach (DataRowView rowView in expenseView)
            {
                Console.WriteLine(
                    $"Id: {rowView["ExpenseId"]}, " +
                    $"Category: {rowView["Category"]}, " +
                    $"Amount: {rowView["Amount"]}"
                );
            }

            // DataView Filter + Sort
            expenseView.RowFilter = "Amount >= 1000";
            expenseView.Sort = "Amount ASC";

            Console.WriteLine("\nExpenses Amount >= 1000 Sorted ASC:");

            foreach (DataRowView rowView in expenseView)
            {
                Console.WriteLine(
                    $"Id: {rowView["ExpenseId"]}, " +
                    $"Category: {rowView["Category"]}, " +
                    $"Amount: {rowView["Amount"]}"
                );
            }

            // DataView Filter using multiple conditions
            expenseView.RowFilter = "Status = 'Approved' AND Amount > 1000";
            expenseView.Sort = "Amount DESC";

            Console.WriteLine("\nApproved Expenses Above 1000 Sorted DESC:");

            foreach (DataRowView rowView in expenseView)
            {
                Console.WriteLine(
                    $"Id: {rowView["ExpenseId"]}, " +
                    $"Category: {rowView["Category"]}, " +
                    $"Amount: {rowView["Amount"]}, " +
                    $"Status: {rowView["Status"]}"
                );
            }

            // DataView Find
            expenseView.RowFilter = "";
            expenseView.Sort = "EmployeeId";

            int index = expenseView.Find(104);

            if (index >= 0)
            {
                Console.WriteLine(
                    $"\nEmployeeId 104 Found: " +
                    $"{expenseView[index]["Category"]} - " +
                    $"{expenseView[index]["Amount"]}"
                );
            }
        }
    }
}

