using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;

namespace EventoWeb.Secretaria.Aplicacao.Contas;

public enum EnumSituacaoConta { EmAberto, Vencida, Liquidada }

public enum EnumFiltroSituacaoConta { Todas, EmAberto, Vencidas, Liquidadas, NaoLiquidadas }

/// <summary>Conta a receber ou a pagar, como aparece nas listas.</summary>
public class DTOContaResumo
{
    public int Id { get; set; }
    public EnumTipoTransacao Tipo { get; set; }
    public int IdPessoa { get; set; }
    public string NomePessoa { get; set; } = "";
    public string CPFPessoa { get; set; } = "";
    public string? Descricao { get; set; }
    public DateTime DataCriado { get; set; }
    public DateTime DataVencimento { get; set; }
    public decimal Valor { get; set; }

    /// <summary>Soma do que foi efetivamente movimentado nas transações da conta.</summary>
    public decimal ValorTransacoes { get; set; }
    public decimal ValorMulta { get; set; }
    public decimal ValorJuros { get; set; }
    public decimal ValorDesconto { get; set; }

    /// <summary>Quanto do valor já foi quitado (transações − encargos + descontos).</summary>
    public decimal ValorAbatido { get; set; }
    public decimal Saldo { get; set; }
    public bool Liquidado { get; set; }
    public EnumSituacaoConta Situacao { get; set; }
    public int? IdPedido { get; set; }
}

public class DTOTransacaoConta
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public int? IdContaBancaria { get; set; }
    public string? NomeContaBancaria { get; set; }
    public decimal Valor { get; set; }
    public decimal Multa { get; set; }
    public decimal Juros { get; set; }
    public decimal Desconto { get; set; }
}

public class DTOCobrancaIntegracao
{
    public int Id { get; set; }
    public EnumIntegracaoExterna IntegracaoExterna { get; set; }
    public EnumTipoPagamento Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataRegistro { get; set; }
    public EnumSituacaoIntegracao Situacao { get; set; }
}

public class DTOContaDetalhe : DTOContaResumo
{
    public List<DTOTransacaoConta> Transacoes { get; set; } = [];
    public List<DTOCobrancaIntegracao> Cobrancas { get; set; } = [];
    public bool PodeAlterarValor { get; set; }
    public bool PodeReabrir { get; set; }
    public string? MotivoNaoPodeReabrir { get; set; }
    public bool PodeExcluir { get; set; }
    public string? MotivoNaoPodeExcluir { get; set; }
}

public class DTOFiltroContas
{
    public EnumTipoTransacao? Tipo { get; set; }
    public EnumFiltroSituacaoConta Situacao { get; set; } = EnumFiltroSituacaoConta.Todas;
    public DateTime? VencimentoInicio { get; set; }
    public DateTime? VencimentoFim { get; set; }
    public string? Busca { get; set; }
}

public class DTOListagemContas
{
    public List<DTOContaResumo> Contas { get; set; } = [];
    public decimal ValorTotal { get; set; }
    public decimal ValorAbatido { get; set; }
    public decimal Saldo { get; set; }
    public decimal ValorVencido { get; set; }

    // Quantidades por situação (com os demais filtros aplicados), para os chips.
    public int QuantidadeTodas { get; set; }
    public int QuantidadeEmAberto { get; set; }
    public int QuantidadeVencidas { get; set; }
    public int QuantidadeLiquidadas { get; set; }

    // Quantidades por tipo (com os demais filtros aplicados), para as abas.
    public int QuantidadeReceber { get; set; }
    public int QuantidadePagar { get; set; }
}

public class DTOContaCadastro
{
    public EnumTipoTransacao Tipo { get; set; }
    public int IdPessoa { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataVencimento { get; set; }
    public decimal Valor { get; set; }
}

public class DTOPessoaResumo
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string CPF { get; set; } = "";
    public string? Email { get; set; }
}

public class DTOPessoaNova
{
    public string Nome { get; set; } = "";
    public string CPF { get; set; } = "";
    public string Email { get; set; } = "";
    public string Celular { get; set; } = "";
}
