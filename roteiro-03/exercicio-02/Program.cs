namespace Roteiro02.Exercicio02;

public class Item
{
    public string Nome { get; }
    public int Quantidade { get; }

    public Item(string nome, int quantidade)
    {
        Nome = nome;
        Quantidade = quantidade;
    }
}

public class Pedido
{
    public int Numero { get; }
    public Item Item { get; }

    public Pedido(int numero, Item item)
    {
        Numero = numero;
        Item = item;
    }

    public void Exibir()
    {
        Console.WriteLine($"Pedido #{Numero}: {Item.Nome} (Qtd: {Item.Quantidade})");
    }
}

public static class Program
{
    public static void Main()
    {
        Item item = new("Livro de POO", 2);
        Pedido pedido = new(1234, item);
        pedido.Exibir();
    }
}
