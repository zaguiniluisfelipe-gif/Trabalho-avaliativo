using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("=== Identificador de Triângulos ===");
        
        double ladoA, ladoB, ladoC;

        // Validação rápida e direta para o Lado A
        while (true)
        {
            Console.Write("Informe o comprimento do Lado A: ");
            if (double.TryParse(Console.ReadLine(), out ladoA) && ladoA > 0) break;
            Console.WriteLine("Por favor, digite um número maior que zero.\n");
        }

        // Validação rápida e direta para o Lado B
        while (true)
        {
            Console.Write("Informe o comprimento do Lado B: ");
            if (double.TryParse(Console.ReadLine(), out ladoB) && ladoB > 0) break;
            Console.WriteLine("Por favor, digite um número maior que zero.\n");
        }

        // Validação rápida e direta para o Lado C
        while (true)
        {
            Console.Write("Informe o comprimento do Lado C: ");
            if (double.TryParse(Console.ReadLine(), out ladoC) && ladoC > 0) break;
            Console.WriteLine("Por favor, digite um número maior que zero.\n");
        }

        Console.WriteLine("\n-------------------------------------------");

        // Regra de existência de um triângulo
        if (ladoA + ladoB > ladoC && ladoA + ladoC > ladoB && ladoB + ladoC > ladoA)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            if (ladoA == ladoB && ladoB == ladoC)
            {
                Console.WriteLine("Resultado: Triângulo Equilátero (todos os lados iguais).");
            }
            else if (ladoA == ladoB || ladoA == ladoC || ladoB == ladoC)
            {
                Console.WriteLine("Resultado: Triângulo Isósceles (dois lados iguais).");
            }
            else
            {
                Console.WriteLine("Resultado: Triângulo Escaleno (todos os lados diferentes).");
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Erro: Essas medidas não podem formar um triângulo.");
        }

        Console.ResetColor();
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("\nPressione qualquer tecla para encerrar...");
        Console.ReadKey();
    }
}
