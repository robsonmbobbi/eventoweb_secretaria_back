using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Movimentacoes;

public static class ConversaoLancamento
{
    public static DTOLancamento Converter(this Transacao t, OrigemTransacao? origem)
    {
        origem ??= OrigemTransacao.Avulsa;
        return new DTOLancamento
        {
            Id = t.Id,
            IdContaBancaria = t.ContaBancaria.Id,
            NomeContaBancaria = t.ContaBancaria.NomeConta.Valor,
            DataHora = t.DataHora,
            Descricao = Descrever(t, origem),
            Tipo = t.Tipo,
            Valor = t.Valor.Valor,
            Origem = origem.Tipo,
            IdConta = origem.IdConta,
            NomePessoa = origem.NomePessoa
        };
    }

    /// <summary>
    /// Lançamentos gerados por contas guardam só "Referente conta id N"; para a tela, a
    /// descrição diz o que aconteceu e com quem.
    /// </summary>
    private static string Descrever(Transacao t, OrigemTransacao origem)
    {
        if (origem.Tipo == EnumOrigemTransacao.Avulso || origem.IdConta == null)
            return t.Descricao?.Valor ?? "";

        var pessoa = string.IsNullOrEmpty(origem.NomePessoa) ? "" : $" · {origem.NomePessoa}";
        if (origem.Tipo == EnumOrigemTransacao.Integracao)
            return $"Recebimento pela integração · conta #{origem.IdConta}{pessoa}";

        var acao = t.Tipo == EnumTipoTransacao.Receita ? "Liquidação" : "Pagamento";
        return $"{acao} da conta #{origem.IdConta}{pessoa}";
    }
}
