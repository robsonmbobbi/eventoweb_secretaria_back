using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.ContasBancarias;
using EventoWeb.Secretaria.Aplicacao.Contas;
using EventoWeb.Secretaria.Aplicacao.Movimentacoes;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Financeiro;

public class DTOTotaisContas
{
    public decimal SaldoEmAberto { get; set; }
    public int QuantidadeEmAberto { get; set; }
    public decimal SaldoVencido { get; set; }
    public int QuantidadeVencidas { get; set; }
}

public class DTOResumoFinanceiro
{
    public decimal SaldoContasBancarias { get; set; }
    public List<DTOContaBancaria> ContasBancarias { get; set; } = [];
    public DTOTotaisContas Receber { get; set; } = new();
    public DTOTotaisContas Pagar { get; set; } = new();

    /// <summary>Saldo das contas bancárias + a receber − a pagar.</summary>
    public decimal ResultadoPrevisto { get; set; }

    /// <summary>Contas não liquidadas vencidas ou que vencem nos próximos dias.</summary>
    public List<DTOContaResumo> ProximosVencimentos { get; set; } = [];
    public List<DTOLancamento> UltimasMovimentacoes { get; set; } = [];
}

/// <summary>Visão geral do financeiro do evento.</summary>
public class AppFinanceiroResumo(
    IContexto contexto,
    IContasBancarias contasBancarias,
    IIntegradoresFinanceiros integradores,
    IContasFinanceiras contas,
    ITransacoes transacoes) : AppBase(contexto)
{
    public const int DiasProximosVencimentos = 7;

    public DTOResumoFinanceiro Obter(int idEvento)
    {
        DTOResumoFinanceiro? resultado = null;
        ExecutarSeguramente(() =>
        {
            var hoje = DateTime.Today;
            var resumos = contasBancarias.ResumirPorEvento(idEvento);
            var integracoesPorConta = integradores.ListarPorEvento(idEvento)
                .GroupBy(i => i.ContaBancaria.Id)
                .ToDictionary(g => g.Key, g => g.Count());
            var bancarias = contasBancarias.ListarPorEvento(idEvento)
                .Select(c => c.Converter(resumos.GetValueOrDefault(c.Id), integracoesPorConta.GetValueOrDefault(c.Id)))
                .OrderBy(c => c.NomeConta)
                .ToList();

            var pedidos = contas.MapearPedidosPorConta(idEvento);
            var abertas = contas.ListarPorEvento(idEvento).Where(c => !c.Liquidado).ToList();

            DTOTotaisContas Totais(EnumTipoTransacao tipo)
            {
                var doTipo = abertas.Where(c => c.Tipo == tipo).ToList();
                var vencidas = doTipo.Where(c => c.Situacao(hoje) == EnumSituacaoConta.Vencida).ToList();
                return new DTOTotaisContas
                {
                    SaldoEmAberto = doTipo.Sum(c => c.Saldo),
                    QuantidadeEmAberto = doTipo.Count,
                    SaldoVencido = vencidas.Sum(c => c.Saldo),
                    QuantidadeVencidas = vencidas.Count
                };
            }

            var receber = Totais(EnumTipoTransacao.Receita);
            var pagar = Totais(EnumTipoTransacao.Despesa);
            var saldo = bancarias.Sum(c => c.Saldo);

            var limite = hoje.AddDays(DiasProximosVencimentos);
            var proximos = abertas
                .Where(c => c.DataVencimento.Date <= limite)
                .OrderBy(c => c.DataVencimento)
                .Take(10)
                .Select(c => c.ConverterResumo(pedidos.TryGetValue(c.Id, out var p) ? p : null, hoje))
                .ToList();

            var ultimas = transacoes.ListarUltimas(idEvento, 6);
            var origens = transacoes.ObterOrigens(ultimas.Select(t => t.Id).ToList());

            resultado = new DTOResumoFinanceiro
            {
                SaldoContasBancarias = saldo,
                ContasBancarias = bancarias,
                Receber = receber,
                Pagar = pagar,
                ResultadoPrevisto = saldo + receber.SaldoEmAberto - pagar.SaldoEmAberto,
                ProximosVencimentos = proximos,
                UltimasMovimentacoes = ultimas.Select(t => t.Converter(origens.GetValueOrDefault(t.Id))).ToList()
            };
        });
        return resultado!;
    }
}
