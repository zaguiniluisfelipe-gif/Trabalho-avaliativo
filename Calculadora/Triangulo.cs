using System;

class Program
{
    static void Main()
    {
        // Solicita o número ao usuário no terminal
        Console.Write("Digite um número inteiro: ");
        int numero = int.Parse(Console.ReadLine()); 

        if (numero % 2 == 0)
        {
            Console.WriteLine($"O número {numero} é PAR.");
        }
        else
        {
            Console.WriteLine($"O número {numero} é ÍMPAR.");
        }
    }
}
