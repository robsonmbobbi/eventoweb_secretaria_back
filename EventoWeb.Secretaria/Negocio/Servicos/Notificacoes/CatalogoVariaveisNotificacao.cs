using EventoWeb.Comum.Negocio.Entidades.Notificacoes;

namespace EventoWeb.Secretaria.Negocio.Servicos.Notificacoes
{
    /// <summary>Variável que um serviço de notificação envia no JSON da mensagem.</summary>
    public record VariavelNotificacao(string Chave, string Descricao, string Exemplo);

    /// <summary>
    /// Variáveis disponíveis para cada tipo de notificação e meio, usadas pela secretaria para montar os modelos.
    /// As chaves precisam ser as mesmas que os serviços (SrvNotificacao*) gravam no JSON.
    /// E-mail usa as chaves do template Scriban ({{ Nome }}); WhatsApp, as variáveis nomeadas do template da Meta.
    /// </summary>
    public static class CatalogoVariaveisNotificacao
    {
        private static readonly VariavelNotificacao[] EmailInscricao =
        [
            new("Nome", "Nome completo do inscrito", "Ana Clara Ribeiro"),
            new("Evento", "Nome do evento", "Encontro de Jovens 2027"),
            new("Tipo", "Participante ou Infantil", "Participante"),
            new("NomeCracha", "Nome no crachá", "Aninha"),
            new("DormeEvento", "Se dorme no evento (true ou false)", "true"),
            new("Email", "E-mail do inscrito", "ana.ribeiro@email.com"),
            new("Celular", "Celular com WhatsApp", "31987654321"),
            new("CPF", "CPF do inscrito", "12345678909"),
            new("Observacoes", "Observações da inscrição", "Chega no sábado"),
            new("AlergiaAlimentos", "Alergia a alimentos", "Amendoim"),
            new("EhVegetariano", "Se é vegetariano (true ou false)", "false"),
            new("EhDiabetico", "Se é diabético (true ou false)", "false"),
            new("UsaAdocanteDiariamente", "Se usa adoçante (true ou false)", "false"),
            new("ContatoSecretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] EmailInscricaoInfantil =
        [
            .. EmailInscricao,
            new("Responsavel1", "Nome do primeiro responsável", "Carla Ribeiro"),
            new("Responsavel2", "Nome do segundo responsável", "Paulo Ribeiro"),
        ];

        private static readonly VariavelNotificacao[] WhatsappInscricao =
        [
            new("primeiro_nome", "Primeiro nome do inscrito", "Ana"),
            new("evento", "Nome do evento", "Encontro de Jovens 2027"),
            new("tipo", "Tipo da inscrição", "Participante"),
            new("nome_cracha", "Nome no crachá", "Aninha"),
            new("dorme_evento", "Se dorme no evento", "Sim"),
            new("observacoes", "Observações da inscrição", "Nenhuma"),
            new("nome_completo", "Nome completo do inscrito", "Ana Clara Ribeiro"),
            new("cpf", "CPF mascarado", "***.456.789-**"),
            new("email", "E-mail do inscrito", "ana.ribeiro@email.com"),
            new("celular", "Celular com WhatsApp", "(31) 9 8765-4321"),
            new("alergia_alimentos", "Alergia a alimentos", "Nenhuma"),
            new("diabetico", "Se é diabético", "Não"),
            new("vegetariano", "Se é vegetariano", "Não"),
            new("usa_adocante", "Se usa adoçante", "Não"),
            new("contato_secretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] WhatsappInscricaoInfantil =
        [
            .. WhatsappInscricao,
            new("responsaveis", "Nomes dos responsáveis", "Carla Ribeiro e Paulo Ribeiro"),
        ];

        private static readonly VariavelNotificacao[] EmailPedido =
        [
            new("NomeEvento", "Nome do evento", "Encontro de Jovens 2027"),
            new("Valor", "Valor do pedido", "350.00"),
            new("TipoPedido", "Débito, solicitação de desconto ou de isenção", "Débito"),
            new("FormaPagamento", "Forma de pagamento escolhida", "Pix"),
            new("ContatoSecretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] WhatsappPedido =
        [
            new("evento", "Nome do evento", "Encontro de Jovens 2027"),
            new("valor", "Valor do pedido", "350,00"),
            new("tipo_pedido", "Débito, solicitação de desconto ou de isenção", "Débito"),
            new("forma_pagamento", "Forma de pagamento escolhida", "Pix"),
            new("contato_secretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] EmailPagamentoRecebido =
        [
            new("NomeEvento", "Nome do evento", "Encontro de Jovens 2027"),
            new("Valor", "Valor pago", "350.00"),
            new("TipoTransacao", "PIX ou Cartão Crédito", "PIX"),
            new("ContatoSecretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] WhatsappPagamentoRecebido =
        [
            new("evento", "Nome do evento", "Encontro de Jovens 2027"),
            new("valor", "Valor pago", "350,00"),
            new("forma_pagamento", "PIX ou Cartão Crédito", "PIX"),
            new("contato_secretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] EmailNovoPagamento =
        [
            new("NomeEvento", "Nome do evento", "Encontro de Jovens 2027"),
            new("Valor", "Valor da cobrança", "350.00"),
            new("TipoTransacao", "PIX ou Cartão Crédito", "PIX"),
            new("LinkPagamento", "Link para pagar", "https://pagamento.exemplo.com/abc123"),
            new("PixCopiaECola", "Código Pix copia e cola", "00020126580014br.gov.bcb.pix…"),
            new("ContatoSecretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        private static readonly VariavelNotificacao[] WhatsappNovoPagamento =
        [
            new("evento", "Nome do evento", "Encontro de Jovens 2027"),
            new("valor", "Valor da cobrança", "350,00"),
            new("forma_pagamento", "PIX ou Cartão Crédito", "PIX"),
            new("link_pagamento", "Link para pagar", "https://pagamento.exemplo.com/abc123"),
            new("pix_copia_cola", "Código Pix copia e cola", "00020126580014br.gov.bcb.pix…"),
            new("contato_secretaria", "Contato da secretaria do evento", "secretaria@encontrojovens.org"),
        ];

        public static IReadOnlyList<VariavelNotificacao> Listar(EnumTipoNotificacao tipo, EnumMeioNotificacao meio)
        {
            var email = meio == EnumMeioNotificacao.EMail;
            return tipo switch
            {
                EnumTipoNotificacao.InscricaoRecebidaInfantil => email ? EmailInscricaoInfantil : WhatsappInscricaoInfantil,
                EnumTipoNotificacao.InscricaoRecebidaAdulto or EnumTipoNotificacao.InscricaoAceita or EnumTipoNotificacao.InscricaoRejeitada
                    => email ? EmailInscricao : WhatsappInscricao,
                EnumTipoNotificacao.PedidoRealizado => email ? EmailPedido : WhatsappPedido,
                EnumTipoNotificacao.PagamentoRecebido => email ? EmailPagamentoRecebido : WhatsappPagamentoRecebido,
                EnumTipoNotificacao.NovoPagamento => email ? EmailNovoPagamento : WhatsappNovoPagamento,
                _ => []
            };
        }
    }
}
