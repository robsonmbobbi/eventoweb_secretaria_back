using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Aplicacao.Quartos;

public class DTOQuartoCadastro
{
    public string? Nome { get; set; }

    /// <summary>Nula quando o quarto não tem limite.</summary>
    public int? Capacidade { get; set; }
    public bool EhFamilia { get; set; }
    public EnumSexoQuarto Sexo { get; set; }
}

public class DTOQuarto
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public int? Capacidade { get; set; }
    public bool EhFamilia { get; set; }
    public EnumSexoQuarto Sexo { get; set; }
    public int Ocupacao { get; set; }
}

public class DTOResponsavelQuarto
{
    /// <summary>Id da inscrição do responsável.</summary>
    public int Id { get; set; }
    public required string Nome { get; set; }
}

public class DTOInscritoQuarto
{
    /// <summary>Id da inscrição.</summary>
    public int Id { get; set; }
    public required string Nome { get; set; }

    /// <summary>Idade na data de início do evento.</summary>
    public int? Idade { get; set; }
    public EnumSexo? Sexo { get; set; }
    public string? Cidade { get; set; }
    public string? UF { get; set; }
    public EnumTipoInscricao Tipo { get; set; }
    public bool EhCoordenador { get; set; }
    public IList<DTOResponsavelQuarto> Responsaveis { get; set; } = [];
}

public class DTOQuartoDivisao : DTOQuarto
{
    public required IList<DTOInscritoQuarto> Inscritos { get; set; }
}

public class DTODivisaoQuartos
{
    public required IList<DTOQuartoDivisao> Quartos { get; set; }
    public required IList<DTOInscritoQuarto> SemQuarto { get; set; }
}

public class DTOAlocacaoQuarto
{
    public int IdQuarto { get; set; }
    public IList<int> IdsInscricoes { get; set; } = [];
}

public class DTOMovimentacaoQuarto
{
    public int IdQuartoOrigem { get; set; }
    public int IdQuartoDestino { get; set; }
    public IList<int> IdsInscricoes { get; set; } = [];
}

public class DTOCoordenadorQuarto
{
    public int IdQuarto { get; set; }
    public int IdInscricao { get; set; }
    public bool EhCoordenador { get; set; }
}
