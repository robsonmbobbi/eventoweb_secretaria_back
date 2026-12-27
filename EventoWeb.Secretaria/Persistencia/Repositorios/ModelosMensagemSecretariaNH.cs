using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class ModelosMensagemSecretariaNH(ISession sessao) : ModelosMensagemNotificacaoNH(sessao), IModelosMensagemSecretaria
{
    public IList<ModeloMensagemNotificacao> ListarPorEvento(int idEvento)
    {
        return Sessao
            .QueryOver<ModeloMensagemNotificacao>()
            .Where(modelo => modelo.Evento.Id == idEvento)
            .List();
    }

    public IReadOnlyDictionary<int, int> ContarMensagensPorModelo(int idEvento)
    {
        return Sessao.Query<MensagemNotificacao>()
            .Where(m => m.Modelo.Evento.Id == idEvento)
            .GroupBy(m => m.Modelo.Id)
            .Select(g => new { IdModelo = g.Key, Quantidade = g.Count() })
            .ToList()
            .ToDictionary(x => x.IdModelo, x => x.Quantidade);
    }
}
