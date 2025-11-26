namespace Roteiro02.Exercicio01;

public class Animal
{
    public string Nome { get; }

    public Animal(string nome)
    {
        Nome = nome;
    }

    public virtual void EmitirSom()
    {
        Console.WriteLine("Som generico do animal");
    }
}

public class Cachorro : Animal
{
    public Cachorro(string nome) : base(nome)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine($"{Nome} diz: Au au!");
    }
}

public class Gato : Animal
{
    public Gato(string nome) : base(nome)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine($"{Nome} diz: Miau!");
    }
}

public static class Program
{
    public static void Main()
    {
        Animal generico = new("Animalzinho");
        generico.EmitirSom();

        Animal cachorro = new Cachorro("Rex");
        cachorro.EmitirSom();

        Animal gato = new Gato("Mimi");
        gato.EmitirSom();
    }
}
