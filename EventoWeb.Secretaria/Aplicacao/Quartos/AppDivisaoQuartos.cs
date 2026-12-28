using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Servicos.Quartos;

namespace EventoWeb.Secretaria.Aplicacao.Quartos;

/// <summary>
/// Divisão das inscrições pelos quartos, automática e manual.
/// Toda operação devolve a divisão completa e atualizada.
/// </summary>
public class AppDivisaoQuartos(IContexto contexto, IEventos eventos, IQuartos repQuartos, IInscricoes repInscricoes)
    : AppEventoBase(contexto, eventos)
{
    public const int IdadeCriancaPadrao = 6;

    public DTODivisaoQuartos Obter(int idEvento) => Executar(idEvento, (_, _) => { });

    public DTODivisaoQuartos Dividir(int idEvento, int idadeCrianca)
    {
        if (idadeCrianca < 0)
            throw new Exception("A idade da criança não pode ser negativa.");

        return Executar(idEvento, (quartos, dormem) =>
        {
            if (quartos.Count == 0)
                throw new Exception("Cadastre os quartos do evento antes de fazer a divisão.");

            new DivisaoAutomaticaInscricoesPorQuarto(ObterOuExcecao(idEvento), idadeCrianca)
                .Dividir(quartos, dormem);
            Atualizar(quartos);
        });
    }

    public DTODivisaoQuartos Limpar(int idEvento) => Executar(idEvento, (quartos, _) =>
    {
        foreach (var quarto in quartos)
            quarto.RemoverTodosInscritos();
        Atualizar(quartos);
    });

    public DTODivisaoQuartos Incluir(int idEvento, DTOAlocacaoQuarto dto) => Executar(idEvento, (quartos, _) =>
    {
        var quarto = ObterQuarto(quartos, dto.IdQuarto);
        new DivisaoManualInscricaoPorQuarto(quartos).Incluir(quarto, ObterInscricoes(idEvento, dto.IdsInscricoes));
        Atualizar([quarto]);
    });

    public DTODivisaoQuartos Mover(int idEvento, DTOMovimentacaoQuarto dto) => Executar(idEvento, (quartos, _) =>
    {
        var origem = ObterQuarto(quartos, dto.IdQuartoOrigem);
        var destino = ObterQuarto(quartos, dto.IdQuartoDestino);
        new DivisaoManualInscricaoPorQuarto(quartos).Mover(origem, destino, ObterInscricoes(idEvento, dto.IdsInscricoes));
        Atualizar([origem, destino]);
    });

    public DTODivisaoQuartos Remover(int idEvento, DTOAlocacaoQuarto dto) => Executar(idEvento, (quartos, _) =>
    {
        var quarto = ObterQuarto(quartos, dto.IdQuarto);
        new DivisaoManualInscricaoPorQuarto(quartos).Remover(quarto, ObterInscricoes(idEvento, dto.IdsInscricoes));
        Atualizar([quarto]);
    });

    public DTODivisaoQuartos DefinirCoordenador(int idEvento, DTOCoordenadorQuarto dto) => Executar(idEvento, (quartos, _) =>
    {
        var quarto = ObterQuarto(quartos, dto.IdQuarto);
        var inscricao = ObterInscricoes(idEvento, [dto.IdInscricao])[0];
        new DivisaoManualInscricaoPorQuarto(quartos).DefinirCoordenador(quarto, inscricao, dto.EhCoordenador);
        Atualizar([quarto]);
    });

    private DTODivisaoQuartos Executar(int idEvento, Action<IList<Quarto>, IList<Inscricao>> acao)
    {
        DTODivisaoQuartos? divisao = null;
        ExecutarSeguramente(() =>
        {
            repQuartos.PrecarregarPessoas(idEvento);
            var quartos = repQuartos.ListarTodosQuartosPorEventoComParticipantes(idEvento);
            var dormem = repInscricoes.ListarTodasInscricoesAceitasComPessoasDormemEvento(idEvento);

            acao(quartos, dormem);

            var comQuarto = quartos.SelectMany(x => x.Inscritos).Select(x => x.Inscricao).ToHashSet();
            divisao = new DTODivisaoQuartos
            {
                Quartos = [.. quartos.Select(x => x.ConverterParaDivisao())],
                SemQuarto = [.. dormem
                    .Where(x => !comQuarto.Contains(x))
                    .Select(x => x.ConverterParaQuarto())
                    .OrderBy(x => x.Nome, StringComparer.CurrentCultureIgnoreCase)]
            };
        });
        return divisao!;
    }

    private void Atualizar(IEnumerable<Quarto> quartos)
    {
        foreach (var quarto in quartos)
            repQuartos.Atualizar(quarto);
    }

    private static Quarto ObterQuarto(IEnumerable<Quarto> quartos, int id) =>
        quartos.FirstOrDefault(x => x.Id == id) ??
        throw new Exception("Este quarto não existe mais. Atualize a tela.");

    private List<Inscricao> ObterInscricoes(int idEvento, IEnumerable<int> ids)
    {
        var inscricoes = ids
            .Distinct()
            .Select(id => repInscricoes.Obter(id))
            .Select(x => x != null && x.Evento.Id == idEvento
                ? x
                : throw new Exception("Inscrição não encontrada neste evento. Atualize a tela."))
            .ToList();

        return inscricoes.Count > 0 ? inscricoes : throw new Exception("Informe ao menos uma inscrição.");
    }
}
