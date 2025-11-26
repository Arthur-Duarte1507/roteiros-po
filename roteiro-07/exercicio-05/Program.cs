namespace Roteiro07.Exercicio05;

public static class Program
{
    public static void Main()
    {
        Console.Write("Digite uma palavra: ");
        string palavra = Console.ReadLine() ?? string.Empty;

        Stack<char> pilha = new();
        foreach (char c in palavra)
        {
            pilha.Push(c);
        }

        string invertida = string.Concat(pilha);
        Console.WriteLine($"Palavra invertida: {invertida}");
    }
}
