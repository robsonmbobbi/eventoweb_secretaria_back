using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;

namespace EventoWeb.Secretaria.Aplicacao.Notificacoes;

/// <summary>Modelo de mensagem com os campos do seu meio e o uso em mensagens.</summary>
public class DTOModeloMensagem
{
    public int Id { get; set; }
    public EnumMeioNotificacao Meio { get; set; }
    public EnumTipoNotificacao Tipo { get; set; }
    public string Nome { get; set; } = "";
    public bool Ativo { get; set; }

    /// <summary>Só e-mail.</summary>
    public string? Assunto { get; set; }
    /// <summary>Só e-mail: HTML do corpo.</summary>
    public string? Mensagem { get; set; }

    /// <summary>Só WhatsApp.</summary>
    public string? NomeTemplate { get; set; }
    /// <summary>Só WhatsApp.</summary>
    public string? IdiomaTemplate { get; set; }

    public List<DTOAnexoModeloMensagem> Anexos { get; set; } = [];
    public int QuantidadeMensagens { get; set; }
}

public class DTOAnexoModeloMensagem
{
    public int Id { get; set; }
    public string NomeArquivo { get; set; } = "";
    public EnumTipoArquivoBinario TipoArquivo { get; set; }
    public int Tamanho { get; set; }
}

public class DTOModeloEmailCadastro
{
    public EnumTipoNotificacao Tipo { get; set; }
    public string Nome { get; set; } = "";
    public string Assunto { get; set; } = "";
    public string Mensagem { get; set; } = "";
    public bool Ativo { get; set; } = true;
    public List<DTOAnexoInclusao> Anexos { get; set; } = [];
}

public class DTOModeloWhatsappCadastro
{
    public EnumTipoNotificacao Tipo { get; set; }
    public string Nome { get; set; } = "";
    public string NomeTemplate { get; set; } = "";
    public string? IdiomaTemplate { get; set; }
    public bool Ativo { get; set; } = true;
    /// <summary>Mídia do cabeçalho do template (opcional; o WhatsApp aceita uma só).</summary>
    public DTOAnexoInclusao? Anexo { get; set; }
}

public class DTOAnexoInclusao
{
    public string NomeArquivo { get; set; } = "";
    /// <summary>Conteúdo do arquivo em base64.</summary>
    public string Conteudo { get; set; } = "";
}

public class DTOVariavelNotificacao
{
    public string Chave { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Exemplo { get; set; } = "";
}
