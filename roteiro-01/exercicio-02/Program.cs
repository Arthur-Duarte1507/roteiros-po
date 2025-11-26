namespace Roteiro01.Exercicio02;

public class Fantasma
{
    public string Nick { get; }
    public string Cor { get; }
    public string Habilidade { get; }

    public Fantasma(string nick, string cor, string habilidade)
    {
        Nick = nick;
        Cor = cor;
        Habilidade = habilidade;
    }

    public void GerarFantasma()
    {
        Console.WriteLine($"Fantasma gerado -> Nick: {Nick}, Cor: {Cor}, Habilidade: {Habilidade}");
    }

    public void Mover(string destino)
    {
        if (string.IsNullOrWhiteSpace(destino))
        {
            Console.WriteLine($"{Nick} nao se moveu porque o destino estava vazio.");
            return;
        }

        Console.WriteLine($"{Nick} se moveu para {destino}.");
    }
}

public static class Program
{
    public static void Main()
    {
        Fantasma rapido = new("Blink", "Vermelho", "Velocidade");
        Fantasma furtivo = new("Shade", "Azul", "Furtividade");

        rapido.GerarFantasma();
        furtivo.GerarFantasma();

        rapido.Mover("direita");
        rapido.Mover("cima");
        furtivo.Mover("a base");
    }
}
