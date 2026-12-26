using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.IntegracoesFinanceiras;

/// <summary>Cadastro dos integradores financeiros (Asaas) e dos vínculos com formas de pagamento.</summary>
public class AppIntegradorFinanceiroCadastro(
    IContexto contexto,
    IEventos eventos,
    IIntegradoresFinanceiros integradores,
    IContasBancarias contasBancarias,
    IFormasPagamento formas) : AppEventoBase(contexto, eventos)
{
    public IList<DTOIntegradorFinanceiro> Listar(int idEvento)
    {
        var resultado = new List<DTOIntegradorFinanceiro>();
        ExecutarSeguramente(() =>
        {
            var vinculos = integradores.ListarVinculosPorEvento(idEvento)
                .GroupBy(v => v.Integrador.Id)
                .ToDictionary(g => g.Key, g => g.ToList());

            resultado = integradores.ListarPorEvento(idEvento)
                .Select(i => Converter(i, vinculos.GetValueOrDefault(i.Id) ?? [], integradores.ContarRegistros(i.Id)))
                .ToList();
        });
        return resultado;
    }

    public DTOIntegradorFinanceiro Incluir(int idEvento, DTOIntegradorFinanceiroCadastro dto)
    {
        DTOIntegradorFinanceiro? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(idEvento);
            var contaBancaria = ObterContaBancaria(dto.IdContaBancaria, evento);
            var token = new String1000(Validacao.Obrigatorio(dto.TokenAcesso, "o token de acesso"));

            var integrador = new IntegradorFinanceiro(evento, contaBancaria, token, dto.IntegracaoExterna, dto.Ambiente);
            integradores.Incluir(integrador);

            var vinculos = SincronizarVinculos(integrador, dto.IdsFormasPagamento);
            resultado = Converter(integrador, vinculos, 0);
        });
        return resultado!;
    }

    public DTOIntegradorFinanceiro Alterar(int id, DTOIntegradorFinanceiroCadastro dto)
    {
        DTOIntegradorFinanceiro? resultado = null;
        ExecutarSeguramente(() =>
        {
            var integrador = ObterIntegrador(id);
            integrador.ContaBancaria = ObterContaBancaria(dto.IdContaBancaria, integrador.Evento);
            integrador.IntegracaoExterna = dto.IntegracaoExterna;
            integrador.Ambiente = dto.Ambiente;
            if (!string.IsNullOrWhiteSpace(dto.TokenAcesso))
                integrador.TokenAcesso = new String1000(dto.TokenAcesso.Trim());
            integradores.Atualizar(integrador);

            var vinculos = SincronizarVinculos(integrador, dto.IdsFormasPagamento);
            resultado = Converter(integrador, vinculos, integradores.ContarRegistros(id));
        });
        return resultado!;
    }

    public void TrocarToken(int id, DTOTrocaToken dto)
    {
        ExecutarSeguramente(() =>
        {
            var integrador = ObterIntegrador(id);
            integrador.TokenAcesso = new String1000(Validacao.Obrigatorio(dto.TokenAcesso, "o novo token"));
            integradores.Atualizar(integrador);
        });
    }

    public void VincularForma(int id, int idFormaPagamento)
    {
        ExecutarSeguramente(() =>
        {
            var integrador = ObterIntegrador(id);
            var ids = integradores.ListarVinculos(id).Select(v => v.FormaPagamento.Id).Append(idFormaPagamento).ToList();
            SincronizarVinculos(integrador, ids);
        });
    }

    public void DesvincularForma(int id, int idFormaPagamento)
    {
        ExecutarSeguramente(() =>
        {
            var vinculo = integradores.ListarVinculos(id).FirstOrDefault(v => v.FormaPagamento.Id == idFormaPagamento)
                ?? throw new Exception("A forma de pagamento não está vinculada a esta integração.");
            integradores.ExcluirVinculo(vinculo);
        });
    }

    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var integrador = ObterIntegrador(id);

            var registros = integradores.ContarRegistros(id);
            if (registros > 0)
                throw new Exception(
                    "A integração não pode ser excluída porque já gerou " +
                    (registros == 1 ? "1 cobrança." : $"{registros} cobranças.") +
                    " Desvincule as formas de pagamento para deixar de usá-la.");

            foreach (var vinculo in integradores.ListarVinculos(id))
                integradores.ExcluirVinculo(vinculo);

            integradores.Excluir(integrador);
        });
    }

    /// <summary>
    /// Deixa o integrador vinculado exatamente às formas informadas. Uma forma vinculada a outro
    /// integrador é movida para este (cada forma tem no máximo um integrador).
    /// </summary>
    private List<IntegracaoFinanceiraPorFormaPag> SincronizarVinculos(IntegradorFinanceiro integrador, IEnumerable<int> idsFormas)
    {
        var desejadas = idsFormas.Distinct().ToHashSet();
        var atuais = integradores.ListarVinculos(integrador.Id);

        foreach (var vinculo in atuais.Where(v => !desejadas.Contains(v.FormaPagamento.Id)))
            integradores.ExcluirVinculo(vinculo);

        var resultado = atuais.Where(v => desejadas.Contains(v.FormaPagamento.Id)).ToList();
        foreach (var idForma in desejadas.Where(id => resultado.All(v => v.FormaPagamento.Id != id)))
        {
            var forma = formas.Obter(idForma) ?? throw new Exception($"Forma de pagamento não encontrada com o id {idForma}");
            if (forma.Evento.Id != integrador.Evento.Id)
                throw new Exception("A forma de pagamento deve ser do mesmo evento da integração.");

            var deOutro = integradores.ObterVinculoPorForma(idForma);
            if (deOutro != null)
                integradores.ExcluirVinculo(deOutro);

            var novo = new IntegracaoFinanceiraPorFormaPag(integrador.Evento, integrador, forma);
            integradores.IncluirVinculo(novo);
            resultado.Add(novo);
        }

        return resultado;
    }

    private IntegradorFinanceiro ObterIntegrador(int id) =>
        integradores.Obter(id) ?? throw new Exception($"Integração financeira não encontrada com o id {id}");

    private ContaBancaria ObterContaBancaria(int id, Evento evento)
    {
        var conta = contasBancarias.Obter(id) ?? throw new Exception("Informe a conta bancária de destino.");
        if (conta.Evento.Id != evento.Id)
            throw new Exception("A conta bancária deve ser do mesmo evento da integração.");
        return conta;
    }

    private static DTOIntegradorFinanceiro Converter(IntegradorFinanceiro i, IEnumerable<IntegracaoFinanceiraPorFormaPag> vinculos, int registros) => new()
    {
        Id = i.Id,
        IntegracaoExterna = i.IntegracaoExterna,
        Ambiente = i.Ambiente,
        IdContaBancaria = i.ContaBancaria.Id,
        NomeContaBancaria = i.ContaBancaria.NomeConta.Valor,
        FinalToken = Validacao.FinalSegredo(i.TokenAcesso?.Valor),
        QuantidadeRegistros = registros,
        FormasPagamento = vinculos
            .Select(v => new DTOFormaPagamentoVinculada
            {
                Id = v.FormaPagamento.Id,
                Nome = v.FormaPagamento.Nome.Valor,
                Tipo = v.FormaPagamento.Tipo,
                NrParcelasMinima = v.FormaPagamento.Parcelas?.Minimo ?? 1,
                NrParcelasMaxima = v.FormaPagamento.Parcelas?.Maximo ?? 1
            })
            .OrderBy(f => f.Nome)
            .ToList()
    };
}
