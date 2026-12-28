using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Aplicacao.Quartos;

public static class ConversaoQuarto
{
    public static DTOQuarto Converter(this Quarto quarto) => new()
    {
        Id = quarto.Id,
        Nome = quarto.Nome,
        Capacidade = quarto.Capacidade,
        EhFamilia = quarto.EhFamilia,
        Sexo = quarto.Sexo,
        Ocupacao = quarto.Inscritos.Count()
    };

    public static DTOQuartoDivisao ConverterParaDivisao(this Quarto quarto) => new()
    {
        Id = quarto.Id,
        Nome = quarto.Nome,
        Capacidade = quarto.Capacidade,
        EhFamilia = quarto.EhFamilia,
        Sexo = quarto.Sexo,
        Ocupacao = quarto.Inscritos.Count(),
        Inscritos = [.. quarto.Inscritos
            .Select(x => x.Inscricao.ConverterParaQuarto(x.EhCoordenador))
            .OrderBy(x => x.Nome, StringComparer.CurrentCultureIgnoreCase)]
    };

    public static DTOInscritoQuarto ConverterParaQuarto(this Inscricao inscricao, bool ehCoordenador = false)
    {
        var pessoa = inscricao.Pessoa;
        var infantil = inscricao as InscricaoInfantil;
        Inscricao?[] responsaveis = [infantil?.InscricaoResponsavel1, infantil?.InscricaoResponsavel2];

        return new DTOInscritoQuarto
        {
            Id = inscricao.Id,
            Nome = pessoa.Nome.Valor,
            Idade = pessoa.DataNascimento?.CalcularIdadeEmAnos(inscricao.Evento.PeriodoRealizacaoEvento.DataInicial),
            Sexo = pessoa.Sexo,
            Cidade = pessoa.Cidade?.Valor,
            UF = pessoa.UF?.Sigla,
            Tipo = infantil == null ? EnumTipoInscricao.Adulto : EnumTipoInscricao.Infantil,
            EhCoordenador = ehCoordenador,
            Responsaveis = [.. responsaveis
                .OfType<Inscricao>()
                .Select(x => new DTOResponsavelQuarto { Id = x.Id, Nome = x.Pessoa.Nome.Valor })]
        };
    }
}
