using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Filtros da consulta de mensagens. O período considera a data da situação.</summary>
public class FiltroMensagensNotificacao
{
    public EnumSituacaoEnvioNotificacao? Situacao { get; set; }
    public EnumMeioNotificacao? Meio { get; set; }
    public EnumTipoNotificacao? Tipo { get; set; }
    public DateTime? DataInicial { get; set; }
    public DateTime? DataFinal { get; set; }
    public string? Destinatario { get; set; }
}

public class PaginaMensagensNotificacao
{
    public IList<MensagemNotificacao> Itens { get; set; } = [];
    public int Total { get; set; }
}

/// <summary>Mensagens de notificação com as consultas da gestão na secretaria.</summary>
public interface IMensagensNotificacaoSecretaria : IMensagens
{
    /// <summary>Mensagem com o modelo já carregado (sem proxy), para identificar o meio.</summary>
    MensagemNotificacao? ObterComModelo(int id);

    /// <summary>Página das mensagens do evento, das mais recentes para as mais antigas.</summary>
    PaginaMensagensNotificacao Consultar(int idEvento, FiltroMensagensNotificacao filtro, int pagina, int tamanhoPagina);

    /// <summary>Quantidade por situação com os filtros, ignorando o filtro de situação.</summary>
    IReadOnlyDictionary<EnumSituacaoEnvioNotificacao, int> ContarPorSituacao(int idEvento, FiltroMensagensNotificacao filtro);
}
