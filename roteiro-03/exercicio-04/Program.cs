namespace Roteiro02.Exercicio04;

public interface IVoar
{
    void Voar();
}

public interface INadar
{
    void Nadar();
}

public abstract class Animal
{
    protected Animal(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; }
}

public class Pato : Animal, IVoar, INadar
{
    public Pato(string nome) : base(nome)
    {
    }

    public void Voar()
    {
        Console.WriteLine($"{Nome} esta voando.");
    }

    public void Nadar()
    {
        Console.WriteLine($"{Nome} esta nadando.");
    }
}

public class Aguia : Animal, IVoar
{
    public Aguia(string nome) : base(nome)
    {
    }

    public void Voar()
    {
        Console.WriteLine($"{Nome} esta voando alto.");
    }
}

public class Peixe : Animal, INadar
{
    public Peixe(string nome) : base(nome)
    {
    }

    public void Nadar()
    {
        Console.WriteLine($"{Nome} esta nadando.");
    }
}

public static class Program
{
    public static void Main()
    {
        Pato pato = new("Patolino");
        Aguia aguia = new("Falcao");
        Peixe peixe = new("Nemo");

        pato.Voar();
        pato.Nadar();

        aguia.Voar();

        peixe.Nadar();
    }
}
