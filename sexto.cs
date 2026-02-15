using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string resposta = "N";

            while (resposta != "S")
            {
                int N;
                double salario;
                double E = 0;

                Console.Write("Digite o número de horas trabalhadas: ");
                N = int.Parse(Console.ReadLine());

                if (N > 50)
                {
                    int excessoHoras = N - 50;
                    E = excessoHoras * 20;
                    salario = (50 * 10) + E;
                }
                else
                {
                    salario = N * 10;
                    E = 0;
                }

                Console.WriteLine("Salário total: R$ " + salario);
                Console.WriteLine("Salário excedente: R$ " + E);

                Console.Write("Deseja encerrar o programa? (S/N): ");
                resposta = Console.ReadLine().ToUpper();
            }
        }
    }
}
