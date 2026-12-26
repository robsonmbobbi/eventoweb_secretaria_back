using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;

namespace EventoWeb.Secretaria.Aplicacao.FormasPagamento;

/// <summary>Forma de pagamento com a integração vinculada e o uso em pedidos.</summary>
public class DTOFormaPagamentoDetalhe
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public EnumTipoPagamento Tipo { get; set; }
    public int NrParcelasMinima { get; set; }
    public int NrParcelasMaxima { get; set; }
    public int? IdIntegrador { get; set; }
    public EnumIntegracaoExterna? IntegracaoExterna { get; set; }
    public EnumAmbienteIntegracao? AmbienteIntegracao { get; set; }
    public int QuantidadePedidos { get; set; }
}

public class DTOFormaPagamentoCadastro
{
    public string Nome { get; set; } = "";
    public EnumTipoPagamento Tipo { get; set; }
    public int NrParcelasMinima { get; set; } = 1;
    public int NrParcelasMaxima { get; set; } = 1;
}
