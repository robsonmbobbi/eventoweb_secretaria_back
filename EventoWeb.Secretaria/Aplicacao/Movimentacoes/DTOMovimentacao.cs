using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Movimentacoes;

public class DTOLancamento
{
    public int Id { get; set; }
    public int IdContaBancaria { get; set; }
    public string NomeContaBancaria { get; set; } = "";
    public DateTime DataHora { get; set; }
    public string Descricao { get; set; } = "";
    public EnumTipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }

    /// <summary>Saldo da conta bancária logo após este lançamento (só no extrato).</summary>
    public decimal? SaldoAcumulado { get; set; }

    public EnumOrigemTransacao Origem { get; set; }
    public int? IdConta { get; set; }
    public string? NomePessoa { get; set; }
}

public class DTOExtrato
{
    public int IdContaBancaria { get; set; }
    public string NomeContaBancaria { get; set; } = "";
    public DateTime? Inicio { get; set; }
    public DateTime? Fim { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal TotalEntradas { get; set; }
    public int QuantidadeEntradas { get; set; }
    public decimal TotalSaidas { get; set; }
    public int QuantidadeSaidas { get; set; }
    public decimal SaldoFinal { get; set; }
    public List<DTOLancamento> Lancamentos { get; set; } = [];
}

public class DTOLancamentoAvulso
{
    public int IdContaBancaria { get; set; }
    public EnumTipoTransacao Tipo { get; set; }
    public DateTime DataHora { get; set; }
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = "";
}
