using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Integradores financeiros, seus vínculos com formas de pagamento e consultas de uso.</summary>
public interface IIntegradoresFinanceiros : IPersistencia<IntegradorFinanceiro>
{
    IList<IntegradorFinanceiro> ListarPorEvento(int idEvento);

    IList<IntegracaoFinanceiraPorFormaPag> ListarVinculosPorEvento(int idEvento);

    IList<IntegracaoFinanceiraPorFormaPag> ListarVinculos(int idIntegrador);

    IntegracaoFinanceiraPorFormaPag? ObterVinculoPorForma(int idFormaPagamento);

    void IncluirVinculo(IntegracaoFinanceiraPorFormaPag vinculo);

    void ExcluirVinculo(IntegracaoFinanceiraPorFormaPag vinculo);

    int ContarRegistros(int idIntegrador);

    /// <summary>Quantidade de pedidos de cada forma de pagamento do evento.</summary>
    IReadOnlyDictionary<int, int> ContarPedidosPorFormaPagamento(int idEvento);
}
