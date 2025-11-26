using System.Globalization;

namespace Roteiro05.Exercicio03;

public static class Program
{
    public static void Main()
    {
        CultureInfo culture = new("pt-BR");
        CultureInfo.CurrentCulture = culture;

        Console.Write("Informe seu nome: ");
        string nome = Console.ReadLine() ?? "Usuario";

        Console.Write("Informe a data e hora do compromisso (dd/MM/yyyy HH:mm): ");
        string? entradaData = Console.ReadLine();

        if (!DateTime.TryParseExact(entradaData, "dd/MM/yyyy HH:mm", culture, DateTimeStyles.None, out DateTime compromisso))
        {
            Console.WriteLine("Data/hora invalida. Formato esperado: dd/MM/yyyy HH:mm");
            return;
        }

        TimeSpan diferenca = compromisso - DateTime.Now;
        int diasRestantes = (int)Math.Ceiling(diferenca.TotalDays);
        if (diasRestantes < 0)
        {
            diasRestantes = 0;
        }

        string diaSemana = compromisso.ToString("dddd", culture);

        string mensagem = string.Format(
            culture,
            "\nOla, {0}!\nSeu compromisso sera em {1} dias, na {2}.\nData marcada: {3}",
            nome,
            diasRestantes,
            diaSemana,
            compromisso.ToString("dd/MM/yyyy 'as' HH:mm", culture));

        Console.WriteLine(mensagem);
    }
}
