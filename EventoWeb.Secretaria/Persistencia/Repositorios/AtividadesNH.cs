using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class AtividadesNH : PersistenciaNH<Atividade>, IAtividades
{
    public AtividadesNH(ISession sessao) : base(sessao)
    {
    }

    public IList<Atividade> ListarPorEvento(int idEvento)
    {
        return Sessao.QueryOver<Atividade>()
            .Where(x => x.Evento.Id == idEvento)
            .OrderBy(x => x.Id).Asc
            .List();
    }

    public void PrecarregarPessoas(int idEvento)
    {
        Sessao.QueryOver<Pessoa>()
            .WithSubquery.WhereProperty(x => x.Id).In(
                NHibernate.Criterion.QueryOver.Of<Inscricao>()
                    .Where(x => x.Evento.Id == idEvento && x.Situacao == EnumSituacaoInscricao.Aceita)
                    .Select(x => x.Pessoa.Id))
            .List();
    }

    public IList<DivisaoAtividadeParticipante> ObterDivisaoParticipante(int idInscricao)
    {
        return Sessao.QueryOver<DivisaoAtividadeParticipante>()
            .Where(x => x.Inscricao.Id == idInscricao)
            .List();
    }
}
