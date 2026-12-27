using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class MensagensNotificacaoSecretariaNH(ISession sessao) : MensagensNH(sessao), IMensagensNotificacaoSecretaria
{
    public MensagemNotificacao? ObterComModelo(int id)
    {
        return Sessao.Query<MensagemNotificacao>()
            .Where(m => m.Id == id)
            .Fetch(m => m.Modelo)
            .SingleOrDefault();
    }

    public PaginaMensagensNotificacao Consultar(int idEvento, FiltroMensagensNotificacao filtro, int pagina, int tamanhoPagina)
    {
        var consulta = Filtrar(idEvento, filtro);
        if (filtro.Situacao.HasValue)
            consulta = consulta.Where(m => m.Situacao == filtro.Situacao.Value);

        var total = consulta.Count();
        var itens = consulta
            .OrderByDescending(m => m.Id)
            .Skip((Math.Max(pagina, 1) - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Fetch(m => m.Modelo)
            .ToList();

        return new PaginaMensagensNotificacao { Itens = itens, Total = total };
    }

    public IReadOnlyDictionary<EnumSituacaoEnvioNotificacao, int> ContarPorSituacao(int idEvento, FiltroMensagensNotificacao filtro)
    {
        return Filtrar(idEvento, filtro)
            .GroupBy(m => m.Situacao)
            .Select(g => new { Situacao = g.Key, Quantidade = g.Count() })
            .ToList()
            .ToDictionary(x => x.Situacao, x => x.Quantidade);
    }

    private IQueryable<MensagemNotificacao> Filtrar(int idEvento, FiltroMensagensNotificacao filtro)
    {
        var consulta = Sessao.Query<MensagemNotificacao>().Where(m => m.Modelo.Evento.Id == idEvento);

        if (filtro.Meio.HasValue)
            consulta = consulta.Where(m => m.Modelo.Meio == filtro.Meio.Value);
        if (filtro.Tipo.HasValue)
            consulta = consulta.Where(m => m.Modelo.Tipo == filtro.Tipo.Value);
        if (filtro.DataInicial.HasValue)
        {
            var inicio = filtro.DataInicial.Value.Date;
            consulta = consulta.Where(m => m.DataSituacao >= inicio);
        }
        if (filtro.DataFinal.HasValue)
        {
            var fimExclusivo = filtro.DataFinal.Value.Date.AddDays(1);
            consulta = consulta.Where(m => m.DataSituacao < fimExclusivo);
        }
        if (!string.IsNullOrWhiteSpace(filtro.Destinatario))
        {
            var termo = filtro.Destinatario.Trim().ToLower();
            consulta = consulta.Where(m => m.Destinatario.Valor.ToLower().Contains(termo));
        }

        return consulta;
    }
}
