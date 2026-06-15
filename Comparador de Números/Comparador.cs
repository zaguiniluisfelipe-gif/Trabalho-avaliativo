using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("=== Classificador de Triângulos ===");
        Console.WriteLine("Insira a medida dos três lados para verificar o tipo do triângulo.\n");

        double ladoA = ObterLadoValido("Digite o valor do lado A: ");
        double ladoB = ObterLadoValido("Digite o valor do lado B: ");
        double ladoC = ObterLadoValido("Digite o valor do lado C: ");

        Console.WriteLine("\n-------------------------------------------");

        // Regra matemática: Um lado não pode ser maior que a soma dos outros dois
        bool ehTrianguloValido = (ladoA + ladoB > ladoC) && 
                                 (ladoA + ladoC > ladoB) && 
                                 (ladoB + ladoC > ladoA);

        if (ehTrianguloValido)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            // Classificação conforme a igualdade dos lados
            if (ladoA == ladoB && ladoB == ladoC)
            {
                Console.WriteLine("Resultado: Triângulo Equilátero!");
                Console.WriteLine("Características: Todos os três lados são iguais.");
            }
            else if (ladoA == ladoB || ladoA == ladoC || ladoB == ladoC)
            {
                Console.WriteLine("Resultado: Triângulo Isósceles!");
                Console.WriteLine("Características: Possui dois lados iguais e um diferente.");
            }
            else
            {
                Console.WriteLine("Resultado: Triângulo Escaleno!");
                Console.WriteLine("Características: Todos os três lados são diferentes.");
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Erro: Os valores informados NÃO formam um triângulo válido.");
            Console.WriteLine("Regra: Cada lado deve ser menor que a soma dos outros dois lados.");
        }

        Console.ResetColor();
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    // Função para capturar e validar se o lado digitado é um número maior que zero
    static double ObterLadoValido(string mensagem)
    {
        double lado;
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine();

            if (double.TryParse(entrada, out lado) && lado > 0)
            {
                return lado;
            }

            Console.WriteLine("Entrada inválida! O lado deve ser um número maior que zero.\n");
        }
    }
}
