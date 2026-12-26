namespace EventoWeb.Secretaria.Aplicacao.Contas;

public class DTOLiquidacaoConta
{
    public int IdConta { get; set; }
    public int IdContaBancaria { get; set; }

    /// <summary>Valor efetivamente recebido (ou pago) na conta bancária.</summary>
    public decimal Valor { get; set; }

    /// <summary>Data do recebimento/pagamento; nula = agora.</summary>
    public DateTime? Data { get; set; }

    // Encargos e desconto explícitos. Se os três forem nulos, a diferença entre o valor
    // e o saldo da conta vira juros (a mais) ou desconto (a menos), como antes.
    public decimal? Multa { get; set; }
    public decimal? Juros { get; set; }
    public decimal? Desconto { get; set; }
}
