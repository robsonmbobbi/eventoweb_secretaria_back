using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class TransacoesNH(ISession sessao) : PersistenciaNH<Transacao>(sessao), ITransacoes
{
    public IList<Transacao> ListarPorContaBancaria(int idContaBancaria, DateTime? inicio, DateTime? fimExclusivo)
    {
        var consulta = Sessao.Query<Transacao>().Where(t => t.ContaBancaria.Id == idContaBancaria);

        if (inicio.HasValue)
            consulta = consulta.Where(t => t.DataHora >= inicio.Value);
        if (fimExclusivo.HasValue)
            consulta = consulta.Where(t => t.DataHora < fimExclusivo.Value);

        return consulta.OrderBy(t => t.DataHora).ThenBy(t => t.Id).ToList();
    }

    public decimal CalcularSaldo(int idContaBancaria, DateTime? antesDe)
    {
        var consulta = Sessao.Query<Transacao>().Where(t => t.ContaBancaria.Id == idContaBancaria);
        if (antesDe.HasValue)
            consulta = consulta.Where(t => t.DataHora < antesDe.Value);

        return consulta
            .Select(t => new { t.Tipo, t.Valor.Valor })
            .ToList()
            .Sum(t => t.Tipo == EnumTipoTransacao.Receita ? t.Valor : -t.Valor);
    }

    public IList<Transacao> ListarUltimas(int idEvento, int quantidade) =>
        Sessao.Query<Transacao>()
            .Where(t => t.Evento.Id == idEvento)
            .Fetch(t => t.ContaBancaria)
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .Take(quantidade)
            .ToList();

    public IReadOnlyDictionary<int, OrigemTransacao> ObterOrigens(ICollection<int> idsTransacoes)
    {
        var resultado = new Dictionary<int, OrigemTransacao>();
        if (idsTransacoes.Count == 0)
            return resultado;

        var deContas = Sessao.Query<TransacaoConta>()
            .Where(tc => tc.Transacao != null && idsTransacoes.Contains(tc.Transacao.Id))
            .Select(tc => new { IdTransacao = tc.Transacao!.Id, IdConta = tc.Conta.Id, Nome = tc.Conta.Pessoa.Nome.Valor })
            .ToList();

        var deIntegracoes = Sessao.Query<RegistroIntegracaoFinanceira>()
            .Where(r => r.Transacao != null && idsTransacoes.Contains(r.Transacao.Id))
            .Select(r => r.Transacao.Id)
            .ToList()
            .ToHashSet();

        foreach (var tc in deContas)
        {
            var tipo = deIntegracoes.Contains(tc.IdTransacao) ? EnumOrigemTransacao.Integracao : EnumOrigemTransacao.Conta;
            resultado[tc.IdTransacao] = new OrigemTransacao(tipo, tc.IdConta, tc.Nome);
        }

        // Registro de integração sem transação de conta (não deveria ocorrer, mas não é avulso).
        foreach (var id in deIntegracoes.Where(id => !resultado.ContainsKey(id)))
            resultado[id] = new OrigemTransacao(EnumOrigemTransacao.Integracao, null, null);

        return resultado;
    }
}
