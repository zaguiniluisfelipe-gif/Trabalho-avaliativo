using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("=== Verificador de Idade para CNH ===");
        
        int anoAtual = DateTime.Now.Year;
        int anoNascimento = 0;

        while (true)
        {
            Console.Write("Por favor, digite o seu ano de nascimento (Ex: 2005): ");
            string entrada = Console.ReadLine();

            // Valida se é um número e se está em uma faixa de tempo realista
            if (int.TryParse(entrada, out anoNascimento) && anoNascimento > 1900 && anoNascimento <= anoAtual)
            {
                break; // Ano válido, sai do laço
            }

            Console.WriteLine($"Entrada inválida! Insira um ano entre 1901 e {anoAtual}.\n");
        }

        int idade = anoAtual - anoNascimento;
        Console.WriteLine("\n-------------------------------------------");
        Console.WriteLine($"Você tem (ou vai completar) {idade} anos em {anoAtual}.");

        // Verifica a liberação da CNH baseado na idade mínima de 18 anos
        if (idade >= 18)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Status: Autorizado! Você já tem idade para tirar a CNH.");
        }
        else
        {
            int anosRestantes = 18 - idade;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Status: Bloqueado. Você precisa esperar mais {anosRestantes} ano(s) para tirar a CNH.");
        }

        Console.ResetColor();
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("\nPressione qualquer tecla para encerrar...");
        Console.ReadKey();
    }
}
