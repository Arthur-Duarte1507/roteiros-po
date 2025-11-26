using System.Globalization;

namespace Roteiro05.Exercicio01;

public static class Program
{
    public static void Main()
    {
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
        List<decimal> numeros = new();

        Console.WriteLine("Digite 5 numeros decimais:");

        while (numeros.Count < 5)
        {
            Console.Write($"Numero {numeros.Count + 1}: ");
            string? entrada = Console.ReadLine();

            if (decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal valor))
            {
                numeros.Add(valor);
            }
            else
            {
                Console.WriteLine("Valor invalido. Tente novamente utilizando virgula para decimais.");
            }
        }

        Console.WriteLine("\nResultados:");
        foreach (decimal numero in numeros)
        {
            Console.WriteLine($"Numero original: {numero}");
            Console.WriteLine($"Arredondamento padrao (Math.Round): {Math.Round(numero)}");
            Console.WriteLine($"Arredondamento para baixo (Math.Floor): {Math.Floor(numero)}");
            Console.WriteLine($"Arredondamento para cima (Math.Ceiling): {Math.Ceiling(numero)}");
            Console.WriteLine($"Truncamento (Math.Truncate): {Math.Truncate(numero)}");
            Console.WriteLine();
        }
    }
}
