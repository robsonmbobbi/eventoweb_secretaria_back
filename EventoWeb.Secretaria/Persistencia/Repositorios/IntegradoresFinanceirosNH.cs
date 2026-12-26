using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class IntegradoresFinanceirosNH(ISession sessao) : PersistenciaNH<IntegradorFinanceiro>(sessao), IIntegradoresFinanceiros
{
    public IList<IntegradorFinanceiro> ListarPorEvento(int idEvento) =>
        Sessao.Query<IntegradorFinanceiro>()
            .Where(i => i.Evento.Id == idEvento)
            .Fetch(i => i.ContaBancaria)
            .ToList();

    public IList<IntegracaoFinanceiraPorFormaPag> ListarVinculosPorEvento(int idEvento) =>
        Sessao.Query<IntegracaoFinanceiraPorFormaPag>()
            .Where(v => v.Evento.Id == idEvento)
            .Fetch(v => v.FormaPagamento)
            .ToList();

    public IList<IntegracaoFinanceiraPorFormaPag> ListarVinculos(int idIntegrador) =>
        Sessao.Query<IntegracaoFinanceiraPorFormaPag>()
            .Where(v => v.Integrador.Id == idIntegrador)
            .Fetch(v => v.FormaPagamento)
            .ToList();

    public IntegracaoFinanceiraPorFormaPag? ObterVinculoPorForma(int idFormaPagamento) =>
        Sessao.Query<IntegracaoFinanceiraPorFormaPag>()
            .FirstOrDefault(v => v.FormaPagamento.Id == idFormaPagamento);

    public void IncluirVinculo(IntegracaoFinanceiraPorFormaPag vinculo) => Sessao.Save(vinculo);

    public void ExcluirVinculo(IntegracaoFinanceiraPorFormaPag vinculo) => Sessao.Delete(vinculo);

    public int ContarRegistros(int idIntegrador) =>
        Sessao.Query<RegistroIntegracaoFinanceira>().Count(r => r.Integrador.Id == idIntegrador);

    public IReadOnlyDictionary<int, int> ContarPedidosPorFormaPagamento(int idEvento) =>
        Sessao.Query<Pedido>()
            .Where(p => p.Evento.Id == idEvento && p.FormaPagamento != null)
            .Select(p => p.FormaPagamento!.Id)
            .ToList()
            .GroupBy(id => id)
            .ToDictionary(g => g.Key, g => g.Count());
}
