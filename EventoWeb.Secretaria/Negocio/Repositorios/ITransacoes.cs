using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>De onde veio uma transação bancária.</summary>
public enum EnumOrigemTransacao { Avulso, Conta, Integracao }

public record OrigemTransacao(EnumOrigemTransacao Tipo, int? IdConta, string? NomePessoa)
{
    public static readonly OrigemTransacao Avulsa = new(EnumOrigemTransacao.Avulso, null, null);
}

public interface ITransacoes : IPersistencia<Transacao>
{
    /// <summary>Transações da conta bancária no período [inicio, fimExclusivo), em ordem cronológica.</summary>
    IList<Transacao> ListarPorContaBancaria(int idContaBancaria, DateTime? inicio, DateTime? fimExclusivo);

    /// <summary>Saldo da conta bancária com as transações anteriores a <paramref name="antesDe"/> (todas, se nulo).</summary>
    decimal CalcularSaldo(int idContaBancaria, DateTime? antesDe);

    /// <summary>Últimas transações do evento, da mais recente para a mais antiga.</summary>
    IList<Transacao> ListarUltimas(int idEvento, int quantidade);

    /// <summary>Origem de cada transação informada; as que não aparecem são avulsas.</summary>
    IReadOnlyDictionary<int, OrigemTransacao> ObterOrigens(ICollection<int> idsTransacoes);
}
