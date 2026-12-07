using ExpenseManagement.Advanced.Generic.Classes;
using ExpenseManagement.Advanced.Generic.Methods;
using ExpenseManagement.Advanced.Generic.Collections;
using ExpenseManagement.Fundamentals.Abstraction;
using ExpenseManagement.Fundamentals.AccessModifiers;
using ExpenseManagement.Fundamentals.Comments;
using ExpenseManagement.Fundamentals.DataTables;
using ExpenseManagement.Fundamentals.DateStringMath;
using ExpenseManagement.Fundamentals.Enums;
using ExpenseManagement.Fundamentals.Basic;
using ExpenseManagement.Advanced.FileSystem;
using ExpenseManagement.Advanced.Serialization;
using ExpenseManagement.Advanced.Lambda;
using ExpenseManagement.Advanced.ExtensionMethods;
using ExpenseManagement.Advanced.LINQ;
using ExpenseManagement.Advanced.ORM;
using ExpenseManagement.Advanced.Cryptography.Hash;
using ExpenseManagement.Advanced.Cryptography.AES;
using System.Security.Cryptography;
using ExpenseManagement.Advanced.Cryptography;
using ExpenseManagement.Advanced.Dynamic;
using ExpenseManagement.Advanced.CRUD;
using ExpenseManagement.Fundamentals.Interface;
using ExpenseManagement.Cryptography.HMAC;

namespace ExpenseManagement
{
    internal class Program
    {
        public static void Main(string[] args)
        {

            //RunComments();
            //RunAccessModifiers();
            //RunEnums();
            //RunDataTableDemo();
            //RunDateStringMath();
            //RunFileSystem();
            //RunAbstraction();
            //RunClassGenerics();
            //RunGenericMethods();
            //RunGenericCollections();
            //RunBasic();
            //RunSerialization();
            //RunLambda();
            //RunExtensionMethod();
            //RunLinq();
            //RunORM();
            //new DynamicDemo().Run();
            //new CrudOperation().Run();
            //new INotificationServices().Run();
            new HmacDemo().Run();
            Console.ReadKey();
        }


        // Fundamentals
        private static void RunComments()
        {
            CommentExample comment = new CommentExample();
            Console.WriteLine($"Addition : {comment.Add(10, 20)}");
        }

        private static void RunAccessModifiers()
        {
            AccessModifierDemo demo = new AccessModifierDemo();
            demo.Run();
        }

        private static void RunEnums()
        {
            EnumDemo enumDemo = new EnumDemo();
            enumDemo.Run();
        }

        private static void RunDataTableDemo()
        {
            DataTableDemo dataTableDemo = new DataTableDemo();
            dataTableDemo.Run();
        }

        private static void RunDateStringMath()
        {
            DateStringMathExample example = new DateStringMathExample();
            example.Run();
        }


        private static void RunFileSystem()
        {
            FileSystemDemo fileSystemDemo = new FileSystemDemo();
            fileSystemDemo.Run();
        }

        // Advanced
        private static void RunAbstraction()
        {
            Expense obj = new TravelExpense();
            obj.Amount = 100;
            Console.WriteLine(obj.Validate(obj.Amount));
        }

        private static void RunClassGenerics()
        {
            GenericClassDemo demo = new GenericClassDemo();
            demo.Run();
        }

        private static void RunGenericMethods()
        {
            GenericMethodDemo demo = new GenericMethodDemo();
            demo.Run();
        }
        private static void RunGenericCollections()
        {
            GenericCollectionDemo demo = new GenericCollectionDemo();
            demo.Run();
        }
       
        private static void RunBasic()
        {
            BasicDemo demo = new BasicDemo();
            demo.Run();
        }

        private static void RunSerialization()
        {
            SerializationDemo demo = new SerializationDemo();
            demo.Run();
        }

        private static void RunLambda()
        {
            LambdaDemo lambdaDemo = new LambdaDemo();
            lambdaDemo.Run();
        }

        private static void RunExtensionMethod()
        {
            ExtensionMethodsDemo demo = new ExtensionMethodsDemo();
            demo.Run();
        }

        private static void RunLinq()
        {
            LinqDemo demo = new LinqDemo();
            demo.Run();
        }

        private static void RunORM()
        {
            new ORMDemo().Run();
        }
    }
}