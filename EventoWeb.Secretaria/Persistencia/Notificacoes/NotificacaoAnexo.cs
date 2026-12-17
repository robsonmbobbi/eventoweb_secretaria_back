namespace EventoWeb.Secretaria.Persistencia.Notificacoes
{
    internal sealed class NotificacaoAnexo
    {
        public string NomeArquivo { get; set; } = "";
        public string? MimeType { get; set; }
        public byte[] Conteudo { get; set; } = [];
    }
}
