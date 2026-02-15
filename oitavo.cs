using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario, novoSalario, aumento;
            int codigo;
            string cargo = "";
            double percentual = 0;

            Console.Write("Digite o salário atual: ");
            salario = double.Parse(Console.ReadLine());

            Console.Write("Digite o código do cargo: ");
            codigo = int.Parse(Console.ReadLine());

            if (codigo == 101)
            {
                cargo = "Administrador";
                percentual = 0.008;
            }
            else if (codigo == 102)
            {
                cargo = "Engenheiro";
                percentual = 0.0065;
            }
            else if (codigo == 103)
            {
                cargo = "Médico";
                percentual = 0.006;
            }
            else
            {
                cargo = "Outro cargo";
                percentual = 0.0055;
            }

            aumento = salario * percentual;
            novoSalario = salario + aumento;

            Console.WriteLine("\nCargo: " + cargo);
            Console.WriteLine("Salário antigo: R$ " + salario);
            Console.WriteLine("Novo salário: R$ " + novoSalario);
            Console.WriteLine("Diferença: R$ " + aumento);
        }
    }
}
