namespace Roteiro06.Exercicio03;

public static class Program
{
    public static void Main()
    {
        Console.Write("Digite um numero inteiro: ");
        string? entrada = Console.ReadLine();

        try
        {
            int numero = int.Parse(entrada ?? string.Empty);
            Console.WriteLine($"Valor digitado: {numero}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Valor invalido. Por favor, digite um numero inteiro.");
        }
    }
}
