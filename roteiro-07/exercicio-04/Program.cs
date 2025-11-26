namespace Roteiro07.Exercicio04;

public static class Program
{
    public static void Main()
    {
        Queue<string> fila = new();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\nEscolha: (a)dicionar cliente, (n) atender proximo, (t)amanho da fila, (s)air");
            string? opcao = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (opcao)
            {
                case "a":
                    Console.Write("Nome do cliente: ");
                    string? nome = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nome))
                    {
                        fila.Enqueue(nome.Trim());
                        Console.WriteLine("Cliente adicionado.");
                    }
                    else
                    {
                        Console.WriteLine("Nome invalido.");
                    }
                    break;

                case "n":
                    if (fila.Count == 0)
                    {
                        Console.WriteLine("Fila vazia.");
                    }
                    else
                    {
                        string cliente = fila.Dequeue();
                        Console.WriteLine($"Atendendo: {cliente}");
                    }
                    break;

                case "t":
                    Console.WriteLine($"Clientes na fila: {fila.Count}");
                    break;

                case "s":
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }
        }

        Console.WriteLine("Fila encerrada.");
    }
}
