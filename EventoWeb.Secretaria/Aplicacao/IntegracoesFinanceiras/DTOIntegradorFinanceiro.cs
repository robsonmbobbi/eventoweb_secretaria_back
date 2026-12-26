using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;

namespace EventoWeb.Secretaria.Aplicacao.IntegracoesFinanceiras;

/// <summary>Integrador financeiro para leitura: o token nunca é devolvido, só os 4 últimos caracteres.</summary>
public class DTOIntegradorFinanceiro
{
    public int Id { get; set; }
    public EnumIntegracaoExterna IntegracaoExterna { get; set; }
    public EnumAmbienteIntegracao Ambiente { get; set; }
    public int IdContaBancaria { get; set; }
    public string NomeContaBancaria { get; set; } = "";
    public string FinalToken { get; set; } = "";
    public int QuantidadeRegistros { get; set; }
    public List<DTOFormaPagamentoVinculada> FormasPagamento { get; set; } = [];
}

public class DTOFormaPagamentoVinculada
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public EnumTipoPagamento Tipo { get; set; }
    public int NrParcelasMinima { get; set; }
    public int NrParcelasMaxima { get; set; }
}

public class DTOIntegradorFinanceiroCadastro
{
    public EnumIntegracaoExterna IntegracaoExterna { get; set; }
    public EnumAmbienteIntegracao Ambiente { get; set; }
    public int IdContaBancaria { get; set; }

    /// <summary>Obrigatório na inclusão; na alteração, vazio mantém o token atual.</summary>
    public string? TokenAcesso { get; set; }

    public List<int> IdsFormasPagamento { get; set; } = [];
}

public class DTOTrocaToken
{
    public string TokenAcesso { get; set; } = "";
}
