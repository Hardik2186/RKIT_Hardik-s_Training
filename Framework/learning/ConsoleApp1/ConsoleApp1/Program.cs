
using System.Diagnostics;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {


            /*int amount = 1000;
            int sum = amount + 1;*/
            ProcessClaim(1000);

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }
        }

        static void ProcessClaim(int amount)
        {
            Calculate(amount);
        }

        static void Calculate(int amount)
        {
            int tax = 500;

            Validate(amount);
        }

        static void Validate(int amount)
        {
            List<int> list=null;

            Console.WriteLine(list.Count);
            
            bool valid = amount > 0;

            Console.WriteLine(valid);
        }
    }
}