using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class ContasBancariasNH : PersistenciaNH<ContaBancaria>, IContasBancarias
{
    public ContasBancariasNH(ISession sessao) : base(sessao)
    {
    }

    public IList<ContaBancaria> ListarPorEvento(int idEvento)
    {
        return Sessao
            .QueryOver<ContaBancaria>()
            .Where(c => c.Evento.Id == idEvento)
            .List();
    }

    public IReadOnlyDictionary<int, ResumoContaBancaria> ResumirPorEvento(int idEvento)
    {
        var transacoes = Sessao.Query<Transacao>()
            .Where(t => t.Evento.Id == idEvento)
            .Select(t => new { IdConta = t.ContaBancaria.Id, t.Tipo, t.Valor.Valor, t.DataHora })
            .ToList();

        return transacoes
            .GroupBy(t => t.IdConta)
            .ToDictionary(
                g => g.Key,
                g => new ResumoContaBancaria(
                    g.Sum(t => t.Tipo == EnumTipoTransacao.Receita ? t.Valor : -t.Valor),
                    g.Count(),
                    g.Max(t => (DateTime?)t.DataHora)));
    }

    public int ContarTransacoes(int idContaBancaria) =>
        Sessao.Query<Transacao>().Count(t => t.ContaBancaria.Id == idContaBancaria);

    public int ContarIntegradores(int idContaBancaria) =>
        Sessao.Query<IntegradorFinanceiro>().Count(i => i.ContaBancaria.Id == idContaBancaria);
}
