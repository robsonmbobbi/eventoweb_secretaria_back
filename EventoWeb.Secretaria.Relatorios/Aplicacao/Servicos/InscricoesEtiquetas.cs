using System.Globalization;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using EventoWeb.Secretaria.Relatorios.Relatorios.Implementacoes;

namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;

/// <summary>Inscrições que podem ter etiqueta (as aceitas), sempre em ordem alfabética de nome.</summary>
public class InscricoesEtiquetas(IInscricoes inscricoes, IQuartos quartos, IAtividades atividades)
{
    private static readonly StringComparer ORDEM_NOME =
        StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true);

    public IList<Inscricao> ListarAceitas(int idEvento)
    {
        atividades.PrecarregarPessoas(idEvento);
        return [.. inscricoes.ListarPorSituacao(idEvento, EnumSituacaoInscricao.Aceita)
            .OrderBy(x => x.Pessoa.Nome.Valor.Trim(), ORDEM_NOME)
            .ThenBy(x => x.Id)];
    }

    /// <summary>Valida o pedido de impressão e devolve as inscrições escolhidas.</summary>
    public IList<Inscricao> Selecionar(int idEvento, DTOImpressaoEtiquetas dto)
    {
        if (dto.PosicaoInicial < 1 || dto.PosicaoInicial > FolhaEtiquetas.TotalPorFolha)
            throw new ArgumentException(
                $"A etiqueta inicial deve ser de 1 a {FolhaEtiquetas.TotalPorFolha}.");

        var ids = dto.IdsInscricoes.ToHashSet();
        if (ids.Count == 0)
            throw new ArgumentException("Escolha ao menos uma inscrição para imprimir.");

        var escolhidas = ListarAceitas(idEvento).Where(x => ids.Contains(x.Id)).ToList();
        if (escolhidas.Count != ids.Count)
            throw new ArgumentException(
                "Há inscrições selecionadas que não estão mais aceitas. Confira a seleção.");

        return escolhidas;
    }

    /// <summary>Quarto e atividades de cada inscrição, na mesma ordem recebida.</summary>
    public IList<DadosCadernoInscrito> Detalhar(int idEvento, IEnumerable<Inscricao> escolhidas)
    {
        var quartoPorInscricao = quartos.ListarTodosQuartosPorEventoComParticipantes(idEvento)
            .SelectMany(x => x.Inscritos)
            .ToLookup(x => x.Inscricao.Id, x => x.Quarto.Nome);

        var atividadesPorInscricao = atividades.ListarPorEvento(idEvento)
            .SelectMany(x => x.Divisoes)
            .SelectMany(x => x.Participantes)
            .ToLookup(x => x.Inscricao.Id, x => new DadosAtividadeInscrito
            {
                NomeAtividade = x.Divisao.Atividade.Nome.Valor,
                NomeDivisao = x.Divisao.Nome
            });

        return [.. escolhidas.Select(x => new DadosCadernoInscrito
        {
            Id = x.Id,
            Nome = x.Pessoa.Nome.Valor,
            Cidade = x.Pessoa.Cidade?.Valor ?? string.Empty,
            UF = x.Pessoa.UF?.Sigla ?? string.Empty,
            Quarto = x.DormeEvento ? quartoPorInscricao[x.Id].FirstOrDefault() : null,
            Atividades = [.. atividadesPorInscricao[x.Id]]
        })];
    }
}
