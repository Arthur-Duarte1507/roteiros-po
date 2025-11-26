namespace Roteiro06.Exercicio04;

public class IdadeInvalidaException : Exception
{
    public IdadeInvalidaException(string message) : base(message)
    {
    }
}

public static class ValidadorIdade
{
    public static void VerificarIdade(int idade)
    {
        if (idade < 18)
        {
            throw new IdadeInvalidaException("Idade invalida. Acesso negado.");
        }

        Console.WriteLine("Acesso permitido.");
    }
}

public static class Program
{
    public static void Main()
    {
        Console.Write("Digite sua idade: ");
        string? entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out int idade))
        {
            Console.WriteLine("Valor invalido. Digite um numero inteiro.");
            return;
        }

        try
        {
            ValidadorIdade.VerificarIdade(idade);
        }
        catch (IdadeInvalidaException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
