using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.ContasBancarias;

public static class ConversaoContaBancaria
{
    public static DTOContaBancaria Converter(this ContaBancaria contaBancaria,
        ResumoContaBancaria? resumo = null, int quantidadeIntegracoes = 0)
    {
        resumo ??= ResumoContaBancaria.Vazio;
        return new DTOContaBancaria
        {
            Id = contaBancaria.Id,
            NomeConta = contaBancaria.NomeConta.Valor,
            Saldo = resumo.Saldo,
            QuantidadeMovimentacoes = resumo.QuantidadeMovimentacoes,
            UltimaMovimentacao = resumo.UltimaMovimentacao,
            QuantidadeIntegracoes = quantidadeIntegracoes
        };
    }
}
