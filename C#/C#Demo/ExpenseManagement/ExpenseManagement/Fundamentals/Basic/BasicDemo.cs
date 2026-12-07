using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Fundamentals.Basic
{
    internal class BasicDemo
    {
        public void Run()
        {
            //BasicDataTypeDemo();
            TypeCastingDemo();
            //ExceptionHandlingDemo();
        }
        private static void BasicDataTypeDemo()
        {
            BasicDataTypes demo = new BasicDataTypes();
            demo.Run();
        }

        private static void TypeCastingDemo()
        {
            TypeCasting demo = new TypeCasting();
            demo.Run();
        }

        private static void ExceptionHandlingDemo()
        {
            ExceptionHandling demo=new ExceptionHandling();
            demo.Run();
        }
    }
}
