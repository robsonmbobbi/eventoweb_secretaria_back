namespace EventoWeb.Secretaria.Aplicacao.Estatisticas;

/// <summary>Números da faixa de resumo da tela inicial do evento.</summary>
public class DTOResumoEvento
{
    public int Aceitas { get; set; }
    public int Pendentes { get; set; }

    /// <summary>Inscrições aceitas que dormem no evento.</summary>
    public int Dormem { get; set; }

    /// <summary>Inscrições infantis aceitas.</summary>
    public int Criancas { get; set; }
}

/// <summary>Quantidade de inscrições e, delas, quantas têm presença confirmada no evento.</summary>
public class DTOContagem
{
    public int Total { get; set; }
    public int Presentes { get; set; }
}

/// <summary>Estatísticas do evento. Consideram somente as inscrições aceitas.</summary>
public class DTOEstatisticasEvento
{
    public DTOContagem Inscricoes { get; set; } = new();
    public DTOContagem Dormem { get; set; } = new();
    public DTOContagem NaoDormem { get; set; } = new();
    public DTOEstatisticaTipo Tipos { get; set; } = new();
    public DTOEstatisticaSexo Sexo { get; set; } = new();
    public DTOContagem Vegetarianos { get; set; } = new();
    public DTOContagem Diabeticos { get; set; } = new();
    public DTOContagem UsamAdocante { get; set; } = new();

    /// <summary>Textos distintos de alergia a alimentos, em ordem alfabética.</summary>
    public List<string> Alergias { get; set; } = [];
    public DTOEstatisticaEvangelizacao Evangelizacao { get; set; } = new();

    /// <summary>Da maior para a menor quantidade; as sem cidade informada ficam por último.</summary>
    public List<DTOEstatisticaCidade> Cidades { get; set; } = [];
}

public class DTOEstatisticaTipo
{
    public DTOContagem Participantes { get; set; } = new();
    public DTOContagem ParticipantesTrabalhadores { get; set; } = new();
    public DTOContagem Trabalhadores { get; set; } = new();
    public DTOContagem Criancas { get; set; } = new();
    public DTOContagem NaoInformado { get; set; } = new();
}

public class DTOEstatisticaSexo
{
    public DTOContagem Feminino { get; set; } = new();
    public DTOContagem Masculino { get; set; } = new();
    public DTOContagem NaoInformado { get; set; } = new();
}

/// <summary>Só as inscrições infantis. A idade é a do primeiro dia do evento.</summary>
public class DTOEstatisticaEvangelizacao
{
    public DTOContagem Criancas { get; set; } = new();
    public DTOEstatisticaSexo Sexo { get; set; } = new();
    public DTOContagem De0a3Anos { get; set; } = new();
    public DTOContagem De4a6Anos { get; set; } = new();
    public DTOContagem De7a9Anos { get; set; } = new();
    public DTOContagem De10AnosOuMais { get; set; } = new();
    public DTOContagem IdadeNaoInformada { get; set; } = new();
}

public class DTOEstatisticaCidade : DTOContagem
{
    /// <summary>Nulo quando a cidade não foi informada.</summary>
    public string? Cidade { get; set; }
    public string? UF { get; set; }
}
