using System.Globalization;

namespace Roteiro01.Exercicio01;

public class Pessoa
{
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public string Cargo { get; set; } = string.Empty;

    public void Apresentar()
    {
        Console.WriteLine($"Ola, meu nome e {Nome} e tenho {Idade} anos.");
    }

    public decimal ObterSalario()
    {
        return Cargo.ToLowerInvariant() switch
        {
            "gerente" => 10000m,
            "desenvolvedor" => 5000m,
            "estagiario" => 100m,
            _ => 0m
        };
    }

    public void ExibirSalario()
    {
        decimal salario = ObterSalario();
        if (salario <= 0)
        {
            Console.WriteLine($"Cargo '{Cargo}' nao possui salario configurado.");
            return;
        }

        string salarioFormatado = salario.ToString("C", new CultureInfo("pt-BR"));
        Console.WriteLine($"Cargo: {Cargo} | Salario: {salarioFormatado}");
    }
}

public static class Program
{
    public static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

        Pessoa gerente = new()
        {
            Nome = "Alice",
            Idade = 38,
            Cargo = "Gerente"
        };

        Pessoa desenvolvedor = new()
        {
            Nome = "Bruno",
            Idade = 29,
            Cargo = "Desenvolvedor"
        };

        Pessoa estagiario = new()
        {
            Nome = "Carla",
            Idade = 19,
            Cargo = "Estagiario"
        };

        foreach (Pessoa pessoa in new[] { gerente, desenvolvedor, estagiario })
        {
            pessoa.Apresentar();
            pessoa.ExibirSalario();
            Console.WriteLine();
        }
    }
}
