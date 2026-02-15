using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int contador, A, B;
            Console.WriteLine("Me diga um número: ");
            A = int.Parse(Console.ReadLine());

            Console.WriteLine("Me diga um segundo número: ");
            B = int.Parse(Console.ReadLine());

            for (int i = A; i <= B; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
            }
        }
    }
}