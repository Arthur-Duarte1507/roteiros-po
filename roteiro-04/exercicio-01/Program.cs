namespace Roteiro04.Exercicio01;

public abstract class Pagamento
{
    public string Descricao { get; }

    protected Pagamento(string descricao)
    {
        Descricao = descricao;
    }

    public virtual void ProcessarPagamento()
    {
        Console.WriteLine($"Processando pagamento: {Descricao}");
    }
}

public class CartaoCredito : Pagamento
{
    public CartaoCredito(string descricao) : base(descricao)
    {
    }

    public override void ProcessarPagamento()
    {
        Console.WriteLine($"Pagamento no cartao de credito aprovado: {Descricao}");
    }
}

public class BoletoBancario : Pagamento
{
    public BoletoBancario(string descricao) : base(descricao)
    {
    }

    public override void ProcessarPagamento()
    {
        Console.WriteLine($"Boleto gerado e aguardando compensacao: {Descricao}");
    }
}

public class Pix : Pagamento
{
    public Pix(string descricao) : base(descricao)
    {
    }

    public override void ProcessarPagamento()
    {
        Console.WriteLine($"Pagamento via Pix concluido: {Descricao}");
    }
}

public static class Program
{
    public static void Main()
    {
        List<Pagamento> pagamentos = new()
        {
            new CartaoCredito("Compra 1"),
            new BoletoBancario("Compra 2"),
            new Pix("Compra 3")
        };

        foreach (Pagamento pagamento in pagamentos)
        {
            pagamento.ProcessarPagamento();
        }
    }
}
