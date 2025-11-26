namespace Roteiro03.Exercicio02;

public class Carro
{
    private string modelo;
    private int velocidadeAtual;

    public Carro(string modelo)
    {
        Modelo = modelo;
        VelocidadeAtual = 0;
    }

    public string Modelo
    {
        get => modelo;
        private set => modelo = value;
    }

    public int VelocidadeAtual
    {
        get => velocidadeAtual;
        private set => velocidadeAtual = value < 0 ? 0 : value;
    }

    public void Acelerar(int valor)
    {
        if (valor < 0)
        {
            Console.WriteLine("Valor de aceleracao invalido.");
            return;
        }

        VelocidadeAtual += valor;
    }

    public void Frear(int valor)
    {
        if (valor < 0)
        {
            Console.WriteLine("Valor de frenagem invalido.");
            return;
        }

        int novaVelocidade = VelocidadeAtual - valor;
        VelocidadeAtual = novaVelocidade < 0 ? 0 : novaVelocidade;
    }
}

public static class Program
{
    public static void Main()
    {
        Carro c = new("Ferrari");
        c.Acelerar(50);
        Console.WriteLine(c.VelocidadeAtual);

        c.Frear(30);
        Console.WriteLine(c.VelocidadeAtual);

        c.Frear(50);
        Console.WriteLine(c.VelocidadeAtual);
    }
}
