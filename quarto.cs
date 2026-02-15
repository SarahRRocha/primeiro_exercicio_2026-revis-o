using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota;
            double soma = 0;
            int contador = 0;

            while (contador < 10)
            {
                Console.Write($"Digite a {contador + 1}ª nota: ");
                nota = double.Parse(Console.ReadLine());

                if (nota >= 0 && nota <= 10)
                {
                    soma += nota;
                    contador++;
                }
                else
                {
                    Console.WriteLine("Nota inválida! Digite um valor entre 0 e 10.");
                }
            }

            double media = soma / 10;

            Console.WriteLine("Média final: " + media);
        }
    }
}
