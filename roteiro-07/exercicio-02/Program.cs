namespace Roteiro07.Exercicio02;

public static class Program
{
    public static void Main()
    {
        Dictionary<int, string> catalogo = new();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\nEscolha: (a)dicionar, (b)uscar, (l)istar, (s)air");
            string? opcao = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (opcao)
            {
                case "a":
                    Console.Write("Codigo do produto: ");
                    if (!int.TryParse(Console.ReadLine(), out int codigo))
                    {
                        Console.WriteLine("Codigo invalido.");
                        break;
                    }

                    if (catalogo.ContainsKey(codigo))
                    {
                        Console.WriteLine("Codigo ja existente. Nao adicionado.");
                        break;
                    }

                    Console.Write("Nome do produto: ");
                    string? nome = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(nome))
                    {
                        Console.WriteLine("Nome invalido.");
                        break;
                    }

                    catalogo[codigo] = nome.Trim();
                    Console.WriteLine("Produto adicionado.");
                    break;

                case "b":
                    Console.Write("Codigo para buscar: ");
                    if (int.TryParse(Console.ReadLine(), out int codBusca) && catalogo.TryGetValue(codBusca, out string? nomeEncontrado))
                    {
                        Console.WriteLine($"Produto encontrado: {codBusca} - {nomeEncontrado}");
                    }
                    else
                    {
                        Console.WriteLine("Produto nao encontrado.");
                    }
                    break;

                case "l":
                    if (catalogo.Count == 0)
                    {
                        Console.WriteLine("Catalogo vazio.");
                    }
                    else
                    {
                        Console.WriteLine("Produtos cadastrados:");
                        foreach (var par in catalogo)
                        {
                            Console.WriteLine($"Codigo: {par.Key} - Nome: {par.Value}");
                        }
                    }
                    break;

                case "s":
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }
        }

        Console.WriteLine("Encerrando catalogo.");
    }
}
