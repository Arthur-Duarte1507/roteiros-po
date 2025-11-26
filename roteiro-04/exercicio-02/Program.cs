namespace Roteiro04.Exercicio02;

public abstract class Funcionario
{
    public string Nome { get; }

    protected Funcionario(string nome)
    {
        Nome = nome;
    }

    public abstract decimal CalcularSalario();
}

public class Gerente : Funcionario
{
    private readonly decimal bonusMensal;
    private readonly decimal salarioBase;

    public Gerente(string nome, decimal salarioBase, decimal bonusMensal) : base(nome)
    {
        this.salarioBase = salarioBase;
        this.bonusMensal = bonusMensal;
    }

    public override decimal CalcularSalario()
    {
        return salarioBase + bonusMensal;
    }
}

public class Programador : Funcionario
{
    private readonly decimal salarioBase;
    private readonly int horasExtras;
    private readonly decimal valorHoraExtra;

    public Programador(string nome, decimal salarioBase, int horasExtras, decimal valorHoraExtra) : base(nome)
    {
        this.salarioBase = salarioBase;
        this.horasExtras = horasExtras;
        this.valorHoraExtra = valorHoraExtra;
    }

    public override decimal CalcularSalario()
    {
        return salarioBase + horasExtras * valorHoraExtra;
    }
}

public static class Program
{
    public static void Main()
    {
        Funcionario gerente = new Gerente("Alice", 8000m, 2000m);
        Funcionario programador = new Programador("Bruno", 5000m, 20, 50m);

        Console.WriteLine($"{gerente.Nome} - Salario: {gerente.CalcularSalario():C}");
        Console.WriteLine($"{programador.Nome} - Salario: {programador.CalcularSalario():C}");
    }
}
