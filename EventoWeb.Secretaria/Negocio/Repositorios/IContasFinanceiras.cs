using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Consultas de contas a receber e a pagar.</summary>
public interface IContasFinanceiras : IPersistencia<Conta>
{
    /// <summary>Contas do evento (com a pessoa carregada), opcionalmente de um tipo.</summary>
    IList<Conta> ListarPorEvento(int idEvento, EnumTipoTransacao? tipo = null);

    /// <summary>Id do pedido de cada conta do evento que foi gerada por um pedido.</summary>
    IReadOnlyDictionary<int, int> MapearPedidosPorConta(int idEvento);

    int? ObterIdPedido(int idConta);

    IList<RegistroIntegracaoFinanceira> ListarRegistrosIntegracao(int idConta);

    IList<Pessoa> PesquisarPessoas(string texto, int quantidadeMaxima);
}
