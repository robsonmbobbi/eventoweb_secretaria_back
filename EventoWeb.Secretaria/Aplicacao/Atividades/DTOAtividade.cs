using EventoWeb.Comum.Negocio.Entidades;

namespace EventoWeb.Secretaria.Aplicacao.Atividades;

public class DTOAtividadeCadastro
{
    public string? Nome { get; set; }
    public EnumTipoInscricao TipoInscricao { get; set; }

    /// <summary>Quem participa. Ignorado na atividade infantil.</summary>
    public IList<EnumTipoParticipante> TiposParticipante { get; set; } = [];
}

public class DTODivisaoCadastro
{
    public string? Nome { get; set; }

    /// <summary>Idades nulas quando a divisão aceita todas.</summary>
    public int? IdadeMinima { get; set; }
    public int? IdadeMaxima { get; set; }

    /// <summary>Vagas para participantes; nula quando não há limite.</summary>
    public int? Vagas { get; set; }
    public bool NumeroPar { get; set; }
}

public class DTODivisao
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public int? IdadeMinima { get; set; }
    public int? IdadeMaxima { get; set; }
    public int? Vagas { get; set; }
    public bool NumeroPar { get; set; }

    /// <summary>Quantidade de participantes, sem os coordenadores.</summary>
    public int Participantes { get; set; }
    public int Coordenadores { get; set; }
}

public class DTOAtividade
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public EnumTipoInscricao TipoInscricao { get; set; }
    public required IList<EnumTipoParticipante> TiposParticipante { get; set; }
    public required IList<DTODivisao> Divisoes { get; set; }
}

public class DTOPessoaAtividade
{
    /// <summary>Id da inscrição.</summary>
    public int Id { get; set; }
    public required string Nome { get; set; }

    /// <summary>Idade na data de início do evento.</summary>
    public int? Idade { get; set; }
    public string? Cidade { get; set; }
    public string? UF { get; set; }
    public EnumTipoInscricao Tipo { get; set; }

    /// <summary>Nulo na inscrição infantil.</summary>
    public EnumTipoParticipante? TipoParticipante { get; set; }
    public bool EhCoordenador { get; set; }

    /// <summary>Se é do público da atividade. O coordenador pode não ser.</summary>
    public bool PodeParticipar { get; set; }
}

public class DTODivisaoComPessoas : DTODivisao
{
    public required IList<DTOPessoaAtividade> Pessoas { get; set; }
}

public class DTODivisaoAtividade
{
    public required IList<DTODivisaoComPessoas> Divisoes { get; set; }

    /// <summary>Quem pode participar da atividade e ainda não está em uma divisão.</summary>
    public required IList<DTOPessoaAtividade> SemDivisao { get; set; }

    /// <summary>Adultos aceitos que não estão em nenhuma divisão, de qualquer tipo.</summary>
    public required IList<DTOPessoaAtividade> Coordenaveis { get; set; }
}

public class DTOAlocacaoAtividade
{
    public int IdDivisao { get; set; }
    public int IdInscricao { get; set; }
}

public class DTOMovimentacaoAtividade
{
    public int IdDivisaoOrigem { get; set; }
    public int IdDivisaoDestino { get; set; }
    public int IdInscricao { get; set; }
}

public class DTOCoordenadorAtividade
{
    public int IdDivisao { get; set; }
    public int IdInscricao { get; set; }
    public bool EhCoordenador { get; set; }
}
