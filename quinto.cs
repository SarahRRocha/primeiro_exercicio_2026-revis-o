using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int pares = 0;
            int impares = 0;
            int positivos = 0;
            int negativos = 0;
            string resposta = "N";

            while (resposta != "S")
            {
                Console.Write("Digite um número inteiro: ");
                numero = int.Parse(Console.ReadLine());

               
                if (numero % 2 == 0)
                    pares++;
                else
                    impares++;

               
                if (numero > 0)
                    positivos++;
                else if (numero < 0)
                    negativos++;

                Console.Write("Deseja encerrar o programa? (S/N): ");
                resposta = Console.ReadLine().ToUpper();
            }

            Console.WriteLine("\nResultado final:");
            Console.WriteLine("Pares: " + pares);
            Console.WriteLine("Ímpares: " + impares);
            Console.WriteLine("Positivos: " + positivos);
            Console.WriteLine("Negativos: " + negativos);
        }
    }
}
