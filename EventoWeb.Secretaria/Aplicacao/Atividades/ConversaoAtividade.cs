using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Aplicacao.Atividades;

public static class ConversaoAtividade
{
    public static DTOAtividade Converter(this Atividade atividade) => new()
    {
        Id = atividade.Id,
        Nome = atividade.Nome.Valor,
        TipoInscricao = atividade.TipoInscricao,
        TiposParticipante = [.. atividade.TiposAceitos],
        Divisoes = [.. atividade.Divisoes.Select(x => x.Converter())]
    };

    public static DTODivisao Converter(this DivisaoAtividade divisao) => new()
    {
        Id = divisao.Id,
        Nome = divisao.Nome,
        IdadeMinima = divisao.FaixaEtaria?.Minimo,
        IdadeMaxima = divisao.FaixaEtaria?.Maximo,
        Vagas = divisao.NumeroTotalParticipantes,
        NumeroPar = divisao.DeveSerParNumeroTotalParticipantes,
        Participantes = divisao.ParticipantesNaoCoordenadores.Count(),
        Coordenadores = divisao.Coordenadores.Count()
    };

    public static DTODivisaoComPessoas ConverterComPessoas(this DivisaoAtividade divisao)
    {
        var dto = divisao.Converter();
        return new DTODivisaoComPessoas
        {
            Id = dto.Id,
            Nome = dto.Nome,
            IdadeMinima = dto.IdadeMinima,
            IdadeMaxima = dto.IdadeMaxima,
            Vagas = dto.Vagas,
            NumeroPar = dto.NumeroPar,
            Participantes = dto.Participantes,
            Coordenadores = dto.Coordenadores,
            Pessoas = divisao.Participantes
                .Select(x => x.Inscricao.ConverterParaAtividade(divisao.Atividade, x.EhCoordenador))
                .OrdenarPorNome()
        };
    }

    public static DTOPessoaAtividade ConverterParaAtividade(
        this Inscricao inscricao, Atividade atividade, bool ehCoordenador = false)
    {
        var pessoa = inscricao.Pessoa;
        return new DTOPessoaAtividade
        {
            Id = inscricao.Id,
            Nome = pessoa.Nome.Valor,
            Idade = pessoa.DataNascimento?.CalcularIdadeEmAnos(inscricao.Evento.PeriodoRealizacaoEvento.DataInicial),
            Cidade = pessoa.Cidade?.Valor,
            UF = pessoa.UF?.Sigla,
            Tipo = inscricao is InscricaoInfantil ? EnumTipoInscricao.Infantil : EnumTipoInscricao.Adulto,
            TipoParticipante = (inscricao as InscricaoParticipante)?.Tipo,
            EhCoordenador = ehCoordenador,
            PodeParticipar = atividade.AceitaParticipante(inscricao)
        };
    }

    public static IList<DTOPessoaAtividade> OrdenarPorNome(this IEnumerable<DTOPessoaAtividade> pessoas) =>
        [.. pessoas.OrderBy(x => x.Nome, StringComparer.CurrentCultureIgnoreCase)];
}
