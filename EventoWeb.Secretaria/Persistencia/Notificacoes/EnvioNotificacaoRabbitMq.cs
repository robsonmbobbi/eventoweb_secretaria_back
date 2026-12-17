using System.Text.Json;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using RabbitMQ.Client;

namespace EventoWeb.Secretaria.Persistencia.Notificacoes
{
    public class EnvioNotificacaoRabbitMq : IEnvioNotificacao, IAsyncDisposable
    {
        private readonly ConfiguracaoRabbitMqNotificacao m_Configuracao;
        private readonly SemaphoreSlim m_SemaforoConexao = new(1, 1);
        private readonly SemaphoreSlim m_SemaforoPublicacao = new(1, 1);

        private IConnection? m_Conexao;
        private IChannel? m_Canal;

        public EnvioNotificacaoRabbitMq(ConfiguracaoRabbitMqNotificacao configuracao)
        {
            m_Configuracao = configuracao;
        }

        // Não é async de propósito: o chamador não aguarda a Task. As entidades (incl. lazy load dos
        // anexos) são lidas aqui, com a sessão NHibernate ainda aberta, e um erro de montagem é lançado
        // direto para o EnviarERegistrar gravá-lo como FilaErro.
        public Task Enviar(MensagemNotificacao mensagem)
        {
            var corpo = JsonSerializer.SerializeToUtf8Bytes(CriarRequest(mensagem));
            var propriedades = new BasicProperties
            {
                CorrelationId = mensagem.Id.ToString(),
                ReplyTo = m_Configuracao.ResponseQueueName
            };

            return PublicarAsync(propriedades, corpo);
        }

        private static NotificacaoRequest CriarRequest(MensagemNotificacao mensagem)
        {
            var modelo = mensagem.Modelo;
            var request = new NotificacaoRequest
            {
                Id = Guid.NewGuid(),
                Meio = modelo.Meio,
                Destinatario = mensagem.Destinatario.Valor,
                DadosJson = mensagem.VariaveisJson?.Valor,
                Anexos = [.. modelo.Anexos.Select(anexo => new NotificacaoAnexo
                {
                    NomeArquivo = anexo.NomeArquivo.Valor,
                    MimeType = ObterMimeType(anexo.Arquivo.Tipo),
                    Conteudo = anexo.Arquivo.Arquivo
                })]
            };

            switch (modelo)
            {
                case ModeloMensagemEmail email:
                    request.TemplateAssunto = email.Assunto?.Valor;
                    request.TemplateConteudo = email.Mensagem.Valor;
                    break;
                case ModeloMensagemWhatsapp whatsapp:
                    // O texto vive no template aprovado na Meta; o worker ignora TemplateConteudo.
                    // Modelos anteriores à Migracao04 podem estar sem o nome do template.
                    request.TemplateWhatsapp = whatsapp.NomeTemplate?.Valor
                        ?? throw new InvalidOperationException($"O modelo de WhatsApp '{modelo.Nome.Valor}' não tem o nome do template da Meta.");
                    request.IdiomaTemplateWhatsapp = whatsapp.IdiomaTemplate?.Valor ?? ModeloMensagemWhatsapp.IdiomaPadrao;
                    request.Destinatario = "55" + request.Destinatario;
                    break;
                default:
                    throw new NotSupportedException($"Modelo de mensagem não suportado: {modelo.GetType().Name}");
            }

            return request;
        }

        private static string ObterMimeType(EnumTipoArquivoBinario tipo) => tipo switch
        {
            EnumTipoArquivoBinario.PDF => "application/pdf",
            EnumTipoArquivoBinario.ImagemPNG => "image/png",
            EnumTipoArquivoBinario.ImagemJPEG => "image/jpeg",
            _ => "application/octet-stream"
        };

        private async Task PublicarAsync(BasicProperties propriedades, byte[] corpo)
        {
            var canal = await ObterCanalAsync();

            await m_SemaforoPublicacao.WaitAsync();
            try
            {
                await canal.BasicPublishAsync(
                    exchange: "",
                    routingKey: m_Configuracao.RequestQueueName,
                    mandatory: false,
                    basicProperties: propriedades,
                    body: corpo);
            }
            finally
            {
                m_SemaforoPublicacao.Release();
            }
        }

        private async Task<IChannel> ObterCanalAsync()
        {
            if (m_Canal is { IsOpen: true })
            {
                return m_Canal;
            }

            await m_SemaforoConexao.WaitAsync();
            try
            {
                if (m_Canal is { IsOpen: true })
                {
                    return m_Canal;
                }

                if (m_Conexao is not { IsOpen: true })
                {
                    var factory = new ConnectionFactory
                    {
                        HostName = m_Configuracao.HostName,
                        Port = m_Configuracao.Port,
                        UserName = m_Configuracao.UserName,
                        Password = m_Configuracao.Password,
                        VirtualHost = m_Configuracao.VirtualHost,
                        AutomaticRecoveryEnabled = true
                    };
                    m_Conexao = await factory.CreateConnectionAsync();
                }

                m_Canal = await m_Conexao.CreateChannelAsync();

                // Declaração idempotente: o listener (NotificacaoRespostaListenerService) também a
                // declara de forma independente, sem depender de ordem entre os dois serviços.
                await m_Canal.QueueDeclareAsync(
                    queue: m_Configuracao.ResponseQueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false);

                return m_Canal;
            }
            finally
            {
                m_SemaforoConexao.Release();
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (m_Canal is not null)
            {
                await m_Canal.CloseAsync();
                m_Canal.Dispose();
            }

            if (m_Conexao is not null)
            {
                await m_Conexao.CloseAsync();
                m_Conexao.Dispose();
            }

            m_SemaforoConexao.Dispose();
            m_SemaforoPublicacao.Dispose();
        }
    }
}
