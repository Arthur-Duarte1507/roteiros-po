namespace Roteiro06.Exercicio01;

public static class Program
{
    public static void Main()
    {
        while (true)
        {
            try
            {
                Console.Write("Digite o nome do produto: ");
                string? nome = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nome))
                {
                    throw new ArgumentException("O nome nao pode estar em branco.");
                }

                Console.Write("Digite o preco do produto: ");
                string? precoEntrada = Console.ReadLine();
                if (!decimal.TryParse(precoEntrada, out decimal preco))
                {
                    throw new FormatException("Preco invalido. Digite um numero.");
                }

                if (preco <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(preco), "O preco deve ser maior que zero.");
                }

                Console.WriteLine($"Produto cadastrado: {nome} - Preco: {preco:C}");
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}
