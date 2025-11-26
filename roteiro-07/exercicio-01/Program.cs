namespace Roteiro07.Exercicio01;

public static class Program
{
    public static void Main()
    {
        List<string> itens = new();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\nEscolha uma opcao: (a)dicionar, (r)emover, (l)istar, (t)otal, (s)air");
            string? opcao = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (opcao)
            {
                case "a":
                    Console.Write("Digite o item: ");
                    string? itemAdd = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(itemAdd))
                    {
                        itens.Add(itemAdd.Trim());
                        Console.WriteLine("Item adicionado.");
                    }
                    else
                    {
                        Console.WriteLine("Item invalido.");
                    }
                    break;

                case "r":
                    Console.Write("Digite o item para remover: ");
                    string? itemRem = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(itemRem) && itens.Remove(itemRem.Trim()))
                    {
                        Console.WriteLine("Item removido.");
                    }
                    else
                    {
                        Console.WriteLine("Item nao encontrado.");
                    }
                    break;

                case "l":
                    if (itens.Count == 0)
                    {
                        Console.WriteLine("Lista vazia.");
                    }
                    else
                    {
                        Console.WriteLine("Itens na lista:");
                        foreach (string item in itens)
                        {
                            Console.WriteLine($"- {item}");
                        }
                    }
                    break;

                case "t":
                    Console.WriteLine($"Total de itens: {itens.Count}");
                    break;

                case "s":
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }
        }

        Console.WriteLine("Programa encerrado.");
    }
}
