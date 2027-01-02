using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Entidades;

namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;

/// <summary>O que imprimir. A ordem dos ids não importa: a impressão sai em ordem alfabética.</summary>
public class DTOImpressaoEtiquetas
{
    public IList<int> IdsInscricoes { get; set; } = [];

    /// <summary>Etiqueta da primeira folha em que a impressão começa, de 1 a 20.</summary>
    public int PosicaoInicial { get; set; } = 1;
}

/// <summary>Inscrição aceita que pode ter etiqueta impressa.</summary>
public class DTOInscritoEtiqueta
{
    /// <summary>Id da inscrição.</summary>
    public int Id { get; set; }
    public required string Nome { get; set; }
    public string? NomeCracha { get; set; }

    /// <summary>Idade na data de início do evento.</summary>
    public int? Idade { get; set; }
    public EnumTipoInscricao Tipo { get; set; }

    /// <summary>Nulo na inscrição infantil.</summary>
    public EnumTipoParticipante? TipoParticipante { get; set; }
    public string? Cidade { get; set; }
    public string? UF { get; set; }
    public string? Quarto { get; set; }
    public IList<DadosAtividadeInscrito> Atividades { get; set; } = [];
}
