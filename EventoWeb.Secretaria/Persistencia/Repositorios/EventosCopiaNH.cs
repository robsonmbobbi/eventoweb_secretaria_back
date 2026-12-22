using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class EventosCopiaNH(ISession sessao) : IEventosCopia
{
    public IList<ContaBancaria> ListarContasBancarias(int idEvento) =>
        sessao.QueryOver<ContaBancaria>().Where(x => x.Evento.Id == idEvento).OrderBy(x => x.Id).Asc.List();

    public IList<FormaPagamento> ListarFormasPagamento(int idEvento) =>
        sessao.QueryOver<FormaPagamento>().Where(x => x.Evento.Id == idEvento).OrderBy(x => x.Id).Asc.List();

    public IList<IntegradorFinanceiro> ListarIntegradores(int idEvento) =>
        sessao.QueryOver<IntegradorFinanceiro>().Where(x => x.Evento.Id == idEvento).OrderBy(x => x.Id).Asc.List();

    public IList<IntegracaoFinanceiraPorFormaPag> ListarIntegracoesPorFormaPagamento(int idEvento) =>
        sessao.QueryOver<IntegracaoFinanceiraPorFormaPag>().Where(x => x.Evento.Id == idEvento).OrderBy(x => x.Id).Asc.List();

    public IList<ModeloMensagemNotificacao> ListarModelosMensagem(int idEvento) =>
        sessao.QueryOver<ModeloMensagemNotificacao>().Where(x => x.Evento.Id == idEvento).OrderBy(x => x.Id).Asc.List();

    public void Incluir(Entidade entidade) => sessao.Save(entidade);
}
