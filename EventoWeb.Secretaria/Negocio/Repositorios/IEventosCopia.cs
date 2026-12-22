using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Leitura e gravação dos dados de configuração de um evento usados na cópia de eventos.</summary>
public interface IEventosCopia
{
    IList<ContaBancaria> ListarContasBancarias(int idEvento);
    IList<FormaPagamento> ListarFormasPagamento(int idEvento);
    IList<IntegradorFinanceiro> ListarIntegradores(int idEvento);
    IList<IntegracaoFinanceiraPorFormaPag> ListarIntegracoesPorFormaPagamento(int idEvento);
    IList<ModeloMensagemNotificacao> ListarModelosMensagem(int idEvento);

    void Incluir(Entidade entidade);
}
