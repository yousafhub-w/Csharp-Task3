using System;
namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 17;
            bool isPrime = true;

            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
                Console.WriteLine("Prime number");
            else
                Console.WriteLine("Not a prime number");
        }
    }
}
