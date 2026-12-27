using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Modelos de mensagem com as consultas do cadastro da secretaria.</summary>
public interface IModelosMensagemSecretaria : IModelosMensagemNotificacao
{
    /// <summary>Todos os modelos do evento, ativos ou não.</summary>
    IList<ModeloMensagemNotificacao> ListarPorEvento(int idEvento);

    /// <summary>Quantas mensagens cada modelo do evento já gerou (id do modelo → quantidade).</summary>
    IReadOnlyDictionary<int, int> ContarMensagensPorModelo(int idEvento);
}
