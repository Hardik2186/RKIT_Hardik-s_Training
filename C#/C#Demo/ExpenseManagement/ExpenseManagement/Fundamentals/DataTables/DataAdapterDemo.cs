using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataAdapterDemo
    {
        private readonly string connectionString =
            "Server=127.0.0.1;Port=3306;Database=training;Uid=Admin;Pwd=gs@123;";

        public void Run()
        {
            DataTable employee = GetEmployees();

            Console.WriteLine(
                "Employees loaded: " +
                employee.Rows.Count);

            UpdateEmployees(employee);
        }

        private DataTable GetEmployees()
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            MySqlDataAdapter adapter =
                new MySqlDataAdapter(
                    "SELECT EmpID, EmpName, DeptID FROM Employee",
                    connection);

            DataTable employee =
                new DataTable("Employee");

            adapter.Fill(employee);

            return employee;
        }

        private void UpdateEmployees(DataTable employee)
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            MySqlDataAdapter adapter =
                new MySqlDataAdapter(
                    "SELECT EmpID, EmpName, DeptID FROM Employee",
                    connection);

            MySqlCommandBuilder commandBuilder =
                new MySqlCommandBuilder(adapter);

            DataRow row = employee.NewRow();

            row["EmpID"] = "9";
            row["EmpName"] = "Test Employee";
            row["DeptID"] = "10";

            employee.Rows.Add(row);

            adapter.Update(employee);
        }
    }
}