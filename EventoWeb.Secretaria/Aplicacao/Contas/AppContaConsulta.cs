using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Contas;

/// <summary>Listagem com filtros e detalhe das contas a receber e a pagar.</summary>
public class AppContaConsulta(IContexto contexto, IContasFinanceiras contas) : AppBase(contexto)
{
    public DTOListagemContas Listar(int idEvento, DTOFiltroContas filtro)
    {
        DTOListagemContas? resultado = null;
        ExecutarSeguramente(() =>
        {
            var hoje = DateTime.Today;
            var pedidos = contas.MapearPedidosPorConta(idEvento);

            // Filtros que valem para tudo (período e busca).
            var base_ = contas.ListarPorEvento(idEvento)
                .Where(c => !filtro.VencimentoInicio.HasValue || c.DataVencimento.Date >= filtro.VencimentoInicio.Value.Date)
                .Where(c => !filtro.VencimentoFim.HasValue || c.DataVencimento.Date <= filtro.VencimentoFim.Value.Date)
                .Where(c => Corresponde(c, pedidos.GetValueOrDefault(c.Id), filtro.Busca))
                .ToList();

            var doTipo = filtro.Tipo.HasValue ? base_.Where(c => c.Tipo == filtro.Tipo.Value).ToList() : base_;
            var filtradas = doTipo.Where(c => AtendeSituacao(c, filtro.Situacao, hoje)).ToList();

            var dtos = filtradas
                .Select(c => c.ConverterResumo(pedidos.TryGetValue(c.Id, out var p) ? p : null, hoje))
                .OrderBy(c => c.Liquidado)
                .ThenBy(c => c.DataVencimento)
                .ThenBy(c => c.Id)
                .ToList();

            resultado = new DTOListagemContas
            {
                Contas = dtos,
                ValorTotal = dtos.Sum(c => c.Valor),
                ValorAbatido = dtos.Sum(c => c.ValorAbatido),
                Saldo = dtos.Sum(c => c.Saldo),
                ValorVencido = dtos.Where(c => c.Situacao == EnumSituacaoConta.Vencida).Sum(c => c.Saldo),
                QuantidadeTodas = doTipo.Count,
                QuantidadeEmAberto = doTipo.Count(c => c.Situacao(hoje) == EnumSituacaoConta.EmAberto),
                QuantidadeVencidas = doTipo.Count(c => c.Situacao(hoje) == EnumSituacaoConta.Vencida),
                QuantidadeLiquidadas = doTipo.Count(c => c.Liquidado),
                QuantidadeReceber = base_.Count(c => c.Tipo == EnumTipoTransacao.Receita && AtendeSituacao(c, filtro.Situacao, hoje)),
                QuantidadePagar = base_.Count(c => c.Tipo == EnumTipoTransacao.Despesa && AtendeSituacao(c, filtro.Situacao, hoje)),
            };
        });
        return resultado!;
    }

    public DTOContaDetalhe? Obter(int idConta)
    {
        DTOContaDetalhe? resultado = null;
        ExecutarSeguramente(() =>
        {
            var conta = contas.Obter(idConta);
            if (conta == null)
                return;

            var idPedido = contas.ObterIdPedido(idConta);
            var registros = contas.ListarRegistrosIntegracao(idConta);
            var dto = new DTOContaDetalhe().Preencher(conta, idPedido, DateTime.Today);

            dto.Transacoes = conta.Transacoes
                .OrderBy(t => t.Data)
                .Select(t => new DTOTransacaoConta
                {
                    Id = t.Id,
                    Data = t.Data,
                    IdContaBancaria = t.Transacao?.ContaBancaria.Id,
                    NomeContaBancaria = t.Transacao?.ContaBancaria.NomeConta.Valor,
                    Valor = t.ValorTransacao.Valor,
                    Multa = t.Multa.Valor,
                    Juros = t.Juros.Valor,
                    Desconto = t.Desconto.Valor
                })
                .ToList();

            dto.Cobrancas = registros
                .Select(r => new DTOCobrancaIntegracao
                {
                    Id = r.Id,
                    IntegracaoExterna = r.Integrador.IntegracaoExterna,
                    Tipo = r.Tipo,
                    Valor = r.Valor.Valor,
                    DataRegistro = r.DataRegistro,
                    Situacao = r.Situacao
                })
                .ToList();

            var regras = new RegrasConta(conta, idPedido, registros);
            dto.PodeAlterarValor = regras.MotivoNaoPodeAlterarValor == null;
            dto.MotivoNaoPodeReabrir = regras.MotivoNaoPodeReabrir;
            dto.PodeReabrir = regras.MotivoNaoPodeReabrir == null;
            dto.MotivoNaoPodeExcluir = regras.MotivoNaoPodeExcluir;
            dto.PodeExcluir = regras.MotivoNaoPodeExcluir == null;

            resultado = dto;
        });
        return resultado;
    }

    private static bool AtendeSituacao(Conta conta, EnumFiltroSituacaoConta filtro, DateTime hoje) => filtro switch
    {
        EnumFiltroSituacaoConta.EmAberto => conta.Situacao(hoje) == EnumSituacaoConta.EmAberto,
        EnumFiltroSituacaoConta.Vencidas => conta.Situacao(hoje) == EnumSituacaoConta.Vencida,
        EnumFiltroSituacaoConta.Liquidadas => conta.Liquidado,
        EnumFiltroSituacaoConta.NaoLiquidadas => !conta.Liquidado,
        _ => true
    };

    /// <summary>Busca por nome da pessoa, descrição ou número da conta/pedido (com ou sem #).</summary>
    private static bool Corresponde(Conta conta, int idPedido, string? busca)
    {
        if (string.IsNullOrWhiteSpace(busca))
            return true;

        var termo = busca.Trim();
        var numero = termo.TrimStart('#');
        if (int.TryParse(numero, out var n) && (conta.Id == n || idPedido == n))
            return true;

        return conta.Pessoa.Nome.Valor.Contains(termo, StringComparison.CurrentCultureIgnoreCase)
            || (conta.Descricao?.Valor?.Contains(termo, StringComparison.CurrentCultureIgnoreCase) ?? false);
    }
}

/// <summary>O que pode ser feito com uma conta, e por que não.</summary>
public class RegrasConta(Conta conta, int? idPedido, IEnumerable<RegistroIntegracaoFinanceira> registros)
{
    public string? MotivoNaoPodeAlterarValor =>
        conta.Liquidado ? "A conta está liquidada. Reabra para alterar."
        : idPedido.HasValue ? $"O valor é definido pelo pedido #{idPedido}."
        : null;

    public string? MotivoNaoPodeReabrir =>
        !conta.Liquidado ? "A conta não está liquidada."
        : registros.Any(r => r.Situacao == EnumSituacaoIntegracao.Concluido)
            ? "A conta foi liquidada por uma cobrança da integração e não pode ser reaberta."
        : null;

    public string? MotivoNaoPodeExcluir =>
        idPedido.HasValue ? $"A conta pertence ao pedido #{idPedido}."
        : conta.Transacoes.Any() ? "A conta tem transações. Reabra a conta antes de excluir."
        : registros.Any() ? "A conta tem cobranças na integração."
        : null;
}
