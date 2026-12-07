using System;

namespace ExpenseManagement.Advanced.LINQ
{
    public class LinqDemo
    {
        public void Run()
        {
            //ListBasics();
            ListAdvanced();
            //DataTable();
            //JoinAndGroup();
        }

        private void ListBasics()
        {
            LinqListBasics listBasics = new LinqListBasics();
            listBasics.Run();
        }

        private void ListAdvanced()
        {
            LinqListAdvanced listAdvanced = new LinqListAdvanced();
            listAdvanced.Run();
        }

        private void DataTable()
        {
            LinqDataTable dataTable = new LinqDataTable();
            dataTable.Run();
        }

        private void JoinAndGroup()
        {
            LinqJoinAndGroup joinAndGroup = new LinqJoinAndGroup();
            joinAndGroup.Run();
        }
    }
}