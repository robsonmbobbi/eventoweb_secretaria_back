using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using System.Text.Json;

namespace EventoWeb.Secretaria.Negocio.Servicos.Notificacoes.Pagamentos
{
    public class SrvNotificacaoNovoPagamento(IModelosMensagemNotificacao modelosNotificacao, IMensagens mensagens, IEnvioNotificacao envioNotificacao)
    {
        private readonly IModelosMensagemNotificacao m_ModelosNotificacao = modelosNotificacao;
        private readonly IMensagens m_Mensagens = mensagens;
        private readonly IEnvioNotificacao m_EnvioNotificacao = envioNotificacao;

        public void Notificar(Pessoa pessoa, int idEvento, DadosRetornoIntegracaoExterna dadosRetorno)
        {
            var modelos = m_ModelosNotificacao.ListarPorTipo(idEvento, EnumTipoNotificacao.NovoPagamento);
            foreach (var modelo in modelos)
            {
                var tipoTransacao = "";
                switch (dadosRetorno.TipoTransacao)
                {
                    case EnumTipoPagamento.CartaoCredito:
                        tipoTransacao = "Cartão Crédito";
                        break;
                    case EnumTipoPagamento.PIX:
                        tipoTransacao = "PIX";
                        break;
                }

                var variaveis = modelo is ModeloMensagemWhatsapp
                    ? GerarVariaveisWhatsapp(modelo.Evento, tipoTransacao, dadosRetorno)
                    : GerarVariaveisEmail(modelo.Evento, tipoTransacao, dadosRetorno);

                var mensagem = new MensagemNotificacao(
                    modelo,
                    new String500(modelo.ObterDestinatario(pessoa)),
                    new StringClob(variaveis)
                );
                m_Mensagens.Incluir(mensagem);
                m_EnvioNotificacao.EnviarERegistrar(m_Mensagens, mensagem);
            }
        }

        private static string GerarVariaveisEmail(Evento evento, string tipoTransacao, DadosRetornoIntegracaoExterna dadosRetorno)
        {
            return JsonSerializer.Serialize(
                new
                {
                    NomeEvento = evento.Nome.Valor,
                    TipoTransacao = tipoTransacao,
                    dadosRetorno.Valor,
                    dadosRetorno.LinkPagamento,
                    dadosRetorno.ImagemQRCodePixBase64,
                    dadosRetorno.PixCopiaECola,
                    ContatoSecretaria = evento.ContatoSecretaria?.Valor
                }
            );
        }

        // As chaves precisam coincidir com as variáveis nomeadas do template cadastrado na Meta.
        private static string GerarVariaveisWhatsapp(Evento evento, string tipoTransacao, DadosRetornoIntegracaoExterna dadosRetorno)
        {
            return FormatacaoVariaveis.Serializar(new Dictionary<string, string>
            {
                ["evento"] = FormatacaoVariaveis.Texto(evento.Nome.Valor),
                ["valor"] = FormatacaoVariaveis.Valor(dadosRetorno.Valor),
                ["forma_pagamento"] = FormatacaoVariaveis.Texto(tipoTransacao),
                ["link_pagamento"] = FormatacaoVariaveis.Texto(dadosRetorno.LinkPagamento),
                ["pix_copia_cola"] = FormatacaoVariaveis.Texto(dadosRetorno.PixCopiaECola),
                ["contato_secretaria"] = FormatacaoVariaveis.Texto(evento.ContatoSecretaria?.Valor)
            });
        }
    }
}
