namespace Roteiro05.Exercicio02;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Digite uma frase com espacos no inicio e no fim, e palavras separadas por virgulas:");
        string? fraseEntrada = Console.ReadLine() ?? string.Empty;

        string fraseSemEspacos = fraseEntrada.Trim();
        Console.WriteLine($"\nFrase sem espacos extras: \"{fraseSemEspacos}\"");

        string[] partes = fraseSemEspacos.Split(',', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("Palavras separadas:");
        foreach (string parte in partes)
        {
            Console.WriteLine($"- {parte.Trim()}");
        }

        if (partes.Length > 0)
        {
            Console.Write("\nEscolha uma palavra a substituir: ");
            string? alvo = Console.ReadLine();
            Console.Write("Digite a nova palavra: ");
            string? nova = Console.ReadLine();

            if (!string.IsNullOrEmpty(alvo) && nova is not null)
            {
                fraseSemEspacos = fraseSemEspacos.Replace(alvo, nova);
                Console.WriteLine($"Frase apos Replace: \"{fraseSemEspacos}\"");
            }
            else
            {
                Console.WriteLine("Substituicao ignorada por falta de valores.");
            }
        }

        Console.Write("\nDigite uma palavra para testar StartsWith: ");
        string? inicio = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Comeca com \"{inicio}\": {fraseSemEspacos.StartsWith(inicio, StringComparison.OrdinalIgnoreCase)}");

        Console.Write("Digite uma palavra para testar EndsWith: ");
        string? fim = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Termina com \"{fim}\": {fraseSemEspacos.EndsWith(fim, StringComparison.OrdinalIgnoreCase)}");
    }
}
