using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Saldo e uso de uma conta bancária, calculados a partir das transações.</summary>
public record ResumoContaBancaria(decimal Saldo, int QuantidadeMovimentacoes, DateTime? UltimaMovimentacao)
{
    public static readonly ResumoContaBancaria Vazio = new(0, 0, null);
}

public interface IContasBancarias : IPersistencia<ContaBancaria>
{
    IList<ContaBancaria> ListarPorEvento(int idEvento);

    /// <summary>Resumo de cada conta bancária do evento que tem transações, indexado pelo id.</summary>
    IReadOnlyDictionary<int, ResumoContaBancaria> ResumirPorEvento(int idEvento);

    int ContarTransacoes(int idContaBancaria);

    int ContarIntegradores(int idContaBancaria);
}
