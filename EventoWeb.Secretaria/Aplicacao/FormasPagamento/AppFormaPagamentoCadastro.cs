using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.FormasPagamento;

/// <summary>Listagem detalhada, inclusão, alteração e exclusão de formas de pagamento.</summary>
public class AppFormaPagamentoCadastro(
    IContexto contexto,
    IEventos eventos,
    IFormasPagamento formas,
    IIntegradoresFinanceiros integradores) : AppEventoBase(contexto, eventos)
{
    public IList<DTOFormaPagamentoDetalhe> Listar(int idEvento)
    {
        var resultado = new List<DTOFormaPagamentoDetalhe>();
        ExecutarSeguramente(() =>
        {
            var vinculos = integradores.ListarVinculosPorEvento(idEvento)
                .ToDictionary(v => v.FormaPagamento.Id, v => v.Integrador);
            var pedidos = integradores.ContarPedidosPorFormaPagamento(idEvento);

            resultado = formas.ListarTodas(idEvento)
                .Select(f => Converter(f, vinculos.GetValueOrDefault(f.Id), pedidos.GetValueOrDefault(f.Id)))
                .OrderBy(f => f.Nome)
                .ToList();
        });
        return resultado;
    }

    public DTOFormaPagamentoDetalhe Incluir(int idEvento, DTOFormaPagamentoCadastro dto)
    {
        DTOFormaPagamentoDetalhe? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(idEvento);
            var forma = new FormaPagamento(evento, new String200(Validacao.Obrigatorio(dto.Nome, "o nome da forma de pagamento")), dto.Tipo);
            forma.DefinirParcelas(Parcelas(dto));
            formas.Incluir(forma);
            resultado = Converter(forma, null, 0);
        });
        return resultado!;
    }

    public DTOFormaPagamentoDetalhe Alterar(int id, DTOFormaPagamentoCadastro dto)
    {
        DTOFormaPagamentoDetalhe? resultado = null;
        ExecutarSeguramente(() =>
        {
            var forma = ObterForma(id);
            forma.Nome = new String200(Validacao.Obrigatorio(dto.Nome, "o nome da forma de pagamento"));
            forma.Tipo = dto.Tipo;
            forma.DefinirParcelas(Parcelas(dto));
            formas.Atualizar(forma);

            var vinculo = integradores.ObterVinculoPorForma(id);
            var pedidos = integradores.ContarPedidosPorFormaPagamento(forma.Evento.Id);
            resultado = Converter(forma, vinculo?.Integrador, pedidos.GetValueOrDefault(id));
        });
        return resultado!;
    }

    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var forma = ObterForma(id);

            var pedidos = integradores.ContarPedidosPorFormaPagamento(forma.Evento.Id).GetValueOrDefault(id);
            if (pedidos > 0)
                throw new Exception(
                    $"A forma de pagamento \"{forma.Nome.Valor}\" não pode ser excluída porque foi usada em " +
                    (pedidos == 1 ? "1 pedido." : $"{pedidos} pedidos."));

            var vinculo = integradores.ObterVinculoPorForma(id);
            if (vinculo != null)
                integradores.ExcluirVinculo(vinculo);

            formas.Excluir(forma);
        });
    }

    private static IntervaloInteiroPositivo Parcelas(DTOFormaPagamentoCadastro dto)
    {
        // Pix é sempre à vista.
        if (dto.Tipo == EnumTipoPagamento.PIX)
            return new IntervaloInteiroPositivo(1, 1);

        if (dto.NrParcelasMinima < 1)
            throw new Exception("As parcelas mínimas devem ser pelo menos 1.");
        if (dto.NrParcelasMaxima < dto.NrParcelasMinima)
            throw new Exception($"As parcelas máximas devem ser maiores ou iguais às parcelas mínimas ({dto.NrParcelasMinima}).");

        return new IntervaloInteiroPositivo(dto.NrParcelasMinima, dto.NrParcelasMaxima);
    }

    private FormaPagamento ObterForma(int id) =>
        formas.Obter(id) ?? throw new Exception($"Forma de pagamento não encontrada com o id {id}");

    private static DTOFormaPagamentoDetalhe Converter(FormaPagamento forma, IntegradorFinanceiro? integrador, int pedidos) => new()
    {
        Id = forma.Id,
        Nome = forma.Nome.Valor,
        Tipo = forma.Tipo,
        NrParcelasMinima = forma.Parcelas?.Minimo ?? 1,
        NrParcelasMaxima = forma.Parcelas?.Maximo ?? 1,
        IdIntegrador = integrador?.Id,
        IntegracaoExterna = integrador?.IntegracaoExterna,
        AmbienteIntegracao = integrador?.Ambiente,
        QuantidadePedidos = pedidos
    };
}
