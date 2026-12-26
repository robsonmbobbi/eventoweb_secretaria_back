namespace EventoWeb.Secretaria.Aplicacao.ContasBancarias;

public class DTOContaBancaria
{
    public int Id { get; set; }
    public string NomeConta { get; set; } = "";
    public decimal Saldo { get; set; }
    public int QuantidadeMovimentacoes { get; set; }
    public DateTime? UltimaMovimentacao { get; set; }
    public int QuantidadeIntegracoes { get; set; }
}

public class DTOContaBancariaCadastro
{
    public string NomeConta { get; set; } = "";
}
