namespace Roteiro07.Exercicio03;

public static class Program
{
    public static void Main()
    {
        HashSet<int> numeros = new();
        Console.WriteLine("Digite numeros inteiros (0 para encerrar):");

        while (true)
        {
            Console.Write("Numero: ");
            string? entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int valor))
            {
                Console.WriteLine("Entrada invalida. Tente novamente.");
                continue;
            }

            if (valor == 0)
            {
                break;
            }

            if (numeros.Add(valor))
            {
                Console.WriteLine("Numero armazenado.");
            }
            else
            {
                Console.WriteLine("Numero duplicado, ignorado.");
            }
        }

        Console.WriteLine("\nNumeros unicos digitados:");
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }
    }
}
