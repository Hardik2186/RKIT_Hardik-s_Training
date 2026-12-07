using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Generic.Methods
{
    internal class GenericMethodDemo
    {
        public void Run()
        {
            //BasicGenericMethod();
            //MultipleGenericMethod();
            //GenericMethodWithCollections();
            //GenericMethodWithConstraints();
            //GenericMethodWithCollectionsAndConstraints();
            GenericMethodWithClass();
        }

        private void BasicGenericMethod()
        {
            BasicGenericMethod demo =new BasicGenericMethod();

            demo.Run();
        }

        private void MultipleGenericMethod()
        {
            MultipleGenericMethod demo =new MultipleGenericMethod();

            demo.Run();
        }

        private void GenericMethodWithCollections()
        {
            GenericMethodWithCollections demo =new GenericMethodWithCollections();

            demo.Run();
        }

        private void GenericMethodWithConstraints()
        {
            GenericMethodWithConstraints demo =new GenericMethodWithConstraints();

            demo.Run();
        }

        private void GenericMethodWithCollectionsAndConstraints()
        {
            GenericMethodWithCollectionsAndConstraints demo =new GenericMethodWithCollectionsAndConstraints();

            demo.Run();
        }

        private void GenericMethodWithClass()
        {
            GenericMethodWithClass demo =new GenericMethodWithClass();

            demo.Run();
        }
    }
}
