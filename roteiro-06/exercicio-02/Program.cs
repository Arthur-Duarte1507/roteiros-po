namespace Roteiro06.Exercicio02;

public static class ConversorTemperatura
{
    public static float ConverterParaCelsius(string entrada)
    {
        if (!float.TryParse(entrada, out float valor))
        {
            throw new FormatException("Valor invalido para temperatura.");
        }

        return valor;
    }
}

public static class Program
{
    public static void Main()
    {
        while (true)
        {
            try
            {
                Console.Write("Digite a temperatura em Celsius: ");
                string? entrada = Console.ReadLine() ?? string.Empty;
                float temperatura = ConversorTemperatura.ConverterParaCelsius(entrada);
                Console.WriteLine($"Temperatura valida: {temperatura}C");
                break;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Erro: {ex.Message} Tente novamente.");
            }
        }
    }
}
