using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("=== Sistema de Cálculo de Média Escolar ===");
        Console.WriteLine("Por favor, informe as 4 notas do aluno.\n");

        double[] notas = new double[4];
        double soma = 0;

        // Captura as 4 notas de forma dinâmica
        for (int i = 0; i < 4; i++)
        {
            while (true)
            {
                Console.Write($"Digite a {i + 1}ª nota (0 a 10): ");
                string entrada = Console.ReadLine();

                // Valida se é um número e se está no intervalo correto de notas
                if (double.TryParse(entrada, out double notaValida) && notaValida >= 0 && notaValida <= 10)
                {
                    notas[i] = notaValida;
                    soma += notaValida;
                    break; // Sai do laço se a nota for válida
                }

                Console.WriteLine("Nota inválida! Digite um número de 0 a 10 usando vírgula para decimais.\n");
            }
        }

        // Calcula a média final
        double mediaFinal = soma / 4;

        Console.WriteLine("\n-------------------------------------------");
        Console.WriteLine($"Média Final do Aluno: {mediaFinal:F1}");

        // Verifica a situação com base nos critérios estabelecidos
        if (mediaFinal >= 7.0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Situação: Parabéns, você foi APROVADO!");
        }
        else if (mediaFinal >= 5.0) // Não precisa validar "< 7.0" porque o 'if' anterior já eliminou essa chance
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Situação: Atenção, você está de RECUPERAÇÃO.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Situação: Infelizmente, você foi REPROVADO.");
        }

        Console.ResetColor(); // Restaura a cor padrão do terminal
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("\nPressione qualquer tecla para fechar...");
        Console.ReadKey();
    }
}
