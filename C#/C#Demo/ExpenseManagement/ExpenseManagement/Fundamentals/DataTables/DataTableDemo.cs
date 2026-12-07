using System;

namespace ExpenseManagement.Fundamentals.DataTables
{
    public class DataTableDemo
    {
        public void Run()
        {
            //ExpenseDataTable();
            //DataColumn();
            //DataRow();
            DataTableOperations();
            //DataView();
            //DataSet();
            //DataRelation();
            //DataAdapter();
        }
        private void ExpenseDataTable()
        {
            new ExpenseDataTable().Run();
        }
        private void DataColumn()
        {
            new DataColumnDemo().Run();
        }
        private void DataRow()
        {
            new DataRowDemo().Run();
        }
        private void DataTableOperations()
        {
            new DataTableOperationsDemo().Run();
        }
        private void DataView()
        {
            new DataViewDemo().Run();
        }
        private void DataSet()
        {
            new DataSetDemo().Run();
        }
        private void DataRelation()
        {
            new DataRelationDemo().Run();
        }
        private void DataAdapter()
        {
            new DataAdapterDemo().Run();
        }
    }
}