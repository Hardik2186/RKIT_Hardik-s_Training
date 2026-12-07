using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ORMDemo
    {
        public void Run()
        {
            Console.WriteLine("===== ORM DEMO =====");

            //new ORMConnectionDemo().Run();
            //new ORMMappingDemo().Run();
            //new ORMCrudDemo().Run();
            //new ORMLinqDemo().Run();
            //new ORMRelationshipDemo().Run();
            //new ORMLoadingDemo().Run();
            //new ORMTrackingDemo().Run();
            //new ORMProjectionDemo().Run();
            new ORMTransactionDemo().Run();
        }
    }
}
