using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Movimentacoes;

/// <summary>Extrato das contas bancárias e lançamentos avulsos.</summary>
public class AppMovimentacao(IContexto contexto, IContasBancarias contasBancarias, ITransacoes transacoes) : AppBase(contexto)
{
    /// <param name="inicio">Primeiro dia do período (inclusive); nulo = desde o início.</param>
    /// <param name="fim">Último dia do período (inclusive); nulo = até hoje e além.</param>
    public DTOExtrato Extrato(int idContaBancaria, DateTime? inicio, DateTime? fim)
    {
        DTOExtrato? resultado = null;
        ExecutarSeguramente(() =>
        {
            var conta = contasBancarias.Obter(idContaBancaria)
                ?? throw new Exception($"Conta bancária não encontrada com o id {idContaBancaria}");

            var de = inicio?.Date;
            var ateExclusivo = fim?.Date.AddDays(1);

            var saldoAnterior = de.HasValue ? transacoes.CalcularSaldo(idContaBancaria, de) : 0;
            var lista = transacoes.ListarPorContaBancaria(idContaBancaria, de, ateExclusivo);
            var origens = transacoes.ObterOrigens(lista.Select(t => t.Id).ToList());

            var saldo = saldoAnterior;
            var lancamentos = new List<DTOLancamento>();
            foreach (var t in lista)
            {
                saldo += t.Tipo == EnumTipoTransacao.Receita ? t.Valor.Valor : -t.Valor.Valor;
                var dto = t.Converter(origens.GetValueOrDefault(t.Id));
                dto.SaldoAcumulado = saldo;
                lancamentos.Add(dto);
            }

            var entradas = lancamentos.Where(l => l.Tipo == EnumTipoTransacao.Receita).ToList();
            var saidas = lancamentos.Where(l => l.Tipo == EnumTipoTransacao.Despesa).ToList();

            resultado = new DTOExtrato
            {
                IdContaBancaria = conta.Id,
                NomeContaBancaria = conta.NomeConta.Valor,
                Inicio = de,
                Fim = fim?.Date,
                SaldoAnterior = saldoAnterior,
                TotalEntradas = entradas.Sum(l => l.Valor),
                QuantidadeEntradas = entradas.Count,
                TotalSaidas = saidas.Sum(l => l.Valor),
                QuantidadeSaidas = saidas.Count,
                SaldoFinal = saldo,
                Lancamentos = lancamentos
            };
        });
        return resultado!;
    }

    public DTOLancamento IncluirAvulso(DTOLancamentoAvulso dto)
    {
        DTOLancamento? resultado = null;
        ExecutarSeguramente(() =>
        {
            var conta = contasBancarias.Obter(dto.IdContaBancaria)
                ?? throw new Exception("Informe a conta bancária.");

            var transacao = new Transacao(
                conta.Evento,
                dto.Tipo,
                conta,
                dto.DataHora == default ? DateTime.Now : dto.DataHora,
                new ValorMonetario(Validacao.Positivo(dto.Valor, "o valor")),
                new String200(Validacao.Obrigatorio(dto.Descricao, "a descrição do lançamento")));

            transacoes.Incluir(transacao);
            resultado = transacao.Converter(OrigemTransacao.Avulsa);
        });
        return resultado!;
    }

    public void ExcluirAvulso(int idTransacao)
    {
        ExecutarSeguramente(() =>
        {
            var transacao = transacoes.Obter(idTransacao)
                ?? throw new Exception($"Lançamento não encontrado com o id {idTransacao}");

            var origem = transacoes.ObterOrigens([idTransacao]).GetValueOrDefault(idTransacao);
            if (origem != null && origem.Tipo != EnumOrigemTransacao.Avulso)
                throw new Exception(
                    $"Este lançamento foi gerado pela conta #{origem.IdConta} e não pode ser excluído aqui. " +
                    "Reabra a conta para desfazer a liquidação.");

            transacoes.Excluir(transacao);
        });
    }
}
