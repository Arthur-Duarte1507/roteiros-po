using System.Globalization;

namespace Roteiro03.Exercicio01;

public class Produto
{
    private string nome;
    private decimal preco;

    public Produto(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }

    public string Nome
    {
        get => nome;
        private set => nome = value;
    }

    public decimal Preco
    {
        get => preco;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Erro: o preco nao pode ser negativo.");
                return;
            }

            preco = value;
        }
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Produto: {Nome} | Preco: {Preco.ToString("C", CultureInfo.CurrentCulture)}");
    }
}

public static class Program
{
    public static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

        Produto p = new("Celular", 1500m);
        p.ExibirDetalhes();

        p.Preco = -200m;
    }
}
