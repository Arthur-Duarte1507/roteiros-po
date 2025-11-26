namespace Roteiro03.Exercicio03;

public class Elevador
{
    private int andarAtual;
    private int totalAndares;

    public Elevador(int totalAndares)
    {
        TotalAndares = totalAndares;
        AndarAtual = 0;
    }

    public int TotalAndares
    {
        get => totalAndares;
        private set => totalAndares = value < 0 ? 0 : value;
    }

    public int AndarAtual
    {
        get => andarAtual;
        private set
        {
            if (value < 0)
            {
                andarAtual = 0;
            }
            else if (value > TotalAndares)
            {
                andarAtual = TotalAndares;
            }
            else
            {
                andarAtual = value;
            }
        }
    }

    public void Subir()
    {
        if (AndarAtual < TotalAndares)
        {
            AndarAtual++;
        }
    }

    public void Descer()
    {
        if (AndarAtual > 0)
        {
            AndarAtual--;
        }
    }
}

public static class Program
{
    public static void Main()
    {
        Elevador e = new(10); // 10 andares
        e.Subir();
        e.Subir();
        Console.WriteLine(e.AndarAtual); // Deve exibir 2

        e.Descer();
        Console.WriteLine(e.AndarAtual); // Deve exibir 1

        e.Descer();
        e.Descer(); // Deve continuar em 0
        Console.WriteLine(e.AndarAtual);
    }
}
