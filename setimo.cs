using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int dia1, mes1, dia2, mes2;

            Console.WriteLine("Usuário 1");
            Console.Write("Digite o dia: ");
            dia1 = int.Parse(Console.ReadLine());
            Console.Write("Digite o mês: ");
            mes1 = int.Parse(Console.ReadLine());

            Console.WriteLine("\nUsuário 2");
            Console.Write("Digite o dia: ");
            dia2 = int.Parse(Console.ReadLine());
            Console.Write("Digite o mês: ");
            mes2 = int.Parse(Console.ReadLine());

            if (mes1 < mes2)
            {
                Console.WriteLine("\nUsuário 1 faz aniversário primeiro.");
            }
            else if (mes1 > mes2)
            {
                Console.WriteLine("\nUsuário 2 faz aniversário primeiro.");
            }
            else
            {
                if (dia1 < dia2)
                {
                    Console.WriteLine("\nUsuário 1 faz aniversário primeiro.");
                }
                else if (dia1 > dia2)
                {
                    Console.WriteLine("\nUsuário 2 faz aniversário primeiro.");
                }
                else
                {
                    Console.WriteLine("\nOs dois fazem aniversário no mesmo dia!");
                }
            }
        }
    }
}
