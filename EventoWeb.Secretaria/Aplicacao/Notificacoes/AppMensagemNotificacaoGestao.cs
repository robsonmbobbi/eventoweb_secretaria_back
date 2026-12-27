using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Notificacoes;

public class DTOMensagemNotificacao
{
    public int Id { get; set; }
    public string Destinatario { get; set; } = "";
    public EnumMeioNotificacao Meio { get; set; }
    public EnumTipoNotificacao Tipo { get; set; }
    public int IdModelo { get; set; }
    public string NomeModelo { get; set; } = "";
    public EnumSituacaoEnvioNotificacao Situacao { get; set; }
    /// <summary>Data do envio ou da falha; nula enquanto está em fila.</summary>
    public DateTime? DataSituacao { get; set; }
    public string Descricao { get; set; } = "";
}

/// <summary>Detalhe com as variáveis enviadas e o modelo atual, para a prévia.</summary>
public class DTOMensagemNotificacaoDetalhe : DTOMensagemNotificacao
{
    public string? VariaveisJson { get; set; }
    public DTOModeloMensagem Modelo { get; set; } = new();
}

public class DTOConsultaMensagensNotificacao
{
    public List<DTOMensagemNotificacao> Itens { get; set; } = [];
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }

    // Contagens com os demais filtros, ignorando a situação filtrada.
    public int QuantidadeEnviadas { get; set; }
    public int QuantidadeEmFila { get; set; }
    public int QuantidadeErroEnvio { get; set; }
    public int QuantidadeErroFila { get; set; }
}

/// <summary>Consulta das mensagens geradas pelos modelos do evento. Somente leitura.</summary>
public class AppMensagemNotificacaoGestao(
    IContexto contexto,
    IEventos eventos,
    IMensagensNotificacaoSecretaria mensagens) : AppEventoBase(contexto, eventos)
{
    public const int TamanhoPaginaPadrao = 50;
    public const int TamanhoPaginaMaximo = 200;

    public DTOConsultaMensagensNotificacao Consultar(int idEvento, FiltroMensagensNotificacao filtro, int pagina, int tamanhoPagina)
    {
        DTOConsultaMensagensNotificacao? resultado = null;
        var tamanho = tamanhoPagina <= 0 ? TamanhoPaginaPadrao : Math.Min(tamanhoPagina, TamanhoPaginaMaximo);
        var paginaValida = Math.Max(pagina, 1);

        ExecutarSeguramente(() =>
        {
            var consulta = mensagens.Consultar(idEvento, filtro, paginaValida, tamanho);
            var contagem = mensagens.ContarPorSituacao(idEvento, filtro);

            resultado = new DTOConsultaMensagensNotificacao
            {
                Itens = consulta.Itens.Select(m => Converter(m, new DTOMensagemNotificacao())).ToList(),
                Total = consulta.Total,
                Pagina = paginaValida,
                TamanhoPagina = tamanho,
                QuantidadeEnviadas = contagem.GetValueOrDefault(EnumSituacaoEnvioNotificacao.Enviado),
                QuantidadeEmFila = contagem.GetValueOrDefault(EnumSituacaoEnvioNotificacao.EmFila),
                QuantidadeErroEnvio = contagem.GetValueOrDefault(EnumSituacaoEnvioNotificacao.EnvioErro),
                QuantidadeErroFila = contagem.GetValueOrDefault(EnumSituacaoEnvioNotificacao.FilaErro),
            };
        });
        return resultado!;
    }

    public DTOMensagemNotificacaoDetalhe Obter(int id)
    {
        DTOMensagemNotificacaoDetalhe? resultado = null;
        ExecutarSeguramente(() =>
        {
            var mensagem = mensagens.ObterComModelo(id) ?? throw new Exception($"Mensagem não encontrada com o id {id}");
            var dto = Converter(mensagem, new DTOMensagemNotificacaoDetalhe());
            dto.VariaveisJson = mensagem.VariaveisJson?.Valor;
            dto.Modelo = AppModeloMensagemCadastro.Converter(mensagem.Modelo, 0);
            resultado = dto;
        });
        return resultado!;
    }

    public static string Descrever(MensagemNotificacao mensagem) => mensagem.Situacao switch
    {
        EnumSituacaoEnvioNotificacao.Enviado => mensagem.Modelo.Meio == EnumMeioNotificacao.WhatsApp
            ? "Aceita pela Meta"
            : "Aceita pelo provedor",
        EnumSituacaoEnvioNotificacao.EmFila => "Aguardando envio",
        _ => string.IsNullOrWhiteSpace(mensagem.Erro?.Valor) ? "Falha sem descrição" : mensagem.Erro!.Valor
    };

    private static T Converter<T>(MensagemNotificacao mensagem, T dto) where T : DTOMensagemNotificacao
    {
        dto.Id = mensagem.Id;
        dto.Destinatario = mensagem.Destinatario.Valor;
        dto.Meio = mensagem.Modelo.Meio;
        dto.Tipo = mensagem.Modelo.Tipo;
        dto.IdModelo = mensagem.Modelo.Id;
        dto.NomeModelo = mensagem.Modelo.Nome.Valor;
        dto.Situacao = mensagem.Situacao;
        dto.DataSituacao = mensagem.DataSituacao;
        dto.Descricao = Descrever(mensagem);
        return dto;
    }
}
