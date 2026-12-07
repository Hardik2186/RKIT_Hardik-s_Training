using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Collections
{
    internal class GenericCollectionDemo
    {
        public void Run()
        {
            //ListExamples();
            //DictionaryExamples();
            //HashSetExamples();
            //QueueExamples();
            //StackExamples();
            //ListEmployeeExamples();
            //ListExpenseExamples();
        }
        private void ListExamples()
        {
            ListExamples demo = new ListExamples();
            demo.Run();
        }
        private void DictionaryExamples()
        {
            DictionaryExamples demo = new DictionaryExamples();
            demo.Run();
        }
        private void HashSetExamples()
        {
            HashSetExamples demo = new HashSetExamples();
            demo.Run();
        }
        private void QueueExamples()
        {
            QueueExamples demo = new QueueExamples();
            demo.Run();
        }
        private void StackExamples()
        {
            StackExamples demo = new StackExamples();
            demo.Run();
        }
        private void ListEmployeeExamples()
        {
            ListEmployeeExamples demo = new ListEmployeeExamples();
            demo.Run();
        }
    }
}