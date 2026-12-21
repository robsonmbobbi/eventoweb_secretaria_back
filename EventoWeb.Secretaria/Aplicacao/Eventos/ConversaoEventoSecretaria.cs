using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

internal static class ConversaoEventoSecretaria
{
    public const int TamanhoMaximoLogotipo = 1024 * 1024;

    public static Evento CriarEvento(this DTOEvento dto)
    {
        Validar(dto);

        var evento = new Evento(
            new String200(dto.Nome.Trim()),
            new Periodo(dto.DataInicialInscricao, dto.DataFinalInscricao),
            new Periodo(dto.DataInicialRealizacao, dto.DataFinalRealizacao));

        AtribuirDadosComplementares(evento, dto);

        return evento;
    }

    public static void AtualizarEvento(this DTOEvento dto, Evento evento)
    {
        Validar(dto);

        evento.Nome = new String200(dto.Nome.Trim());
        evento.PeriodoInscricaoOnLine = new Periodo(dto.DataInicialInscricao, dto.DataFinalInscricao);
        evento.PeriodoRealizacaoEvento = new Periodo(dto.DataInicialRealizacao, dto.DataFinalRealizacao);

        AtribuirDadosComplementares(evento, dto);
    }

    private static void Validar(DTOEvento dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto), "Dados do evento não foram informados.");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw new Exception("Informe o nome do evento.");

        if (dto.Nome.Trim().Length > 200)
            throw new Exception("O nome do evento deve ter até 200 caracteres.");

        if (dto.DataFinalInscricao < dto.DataInicialInscricao)
            throw new Exception("A data final das inscrições on-line deve ser igual ou posterior à inicial.");

        if (dto.DataFinalRealizacao < dto.DataInicialRealizacao)
            throw new Exception("A data final de realização do evento deve ser igual ou posterior à inicial.");

        if (dto.IdadeMinimaAdulto < 1 || dto.IdadeMinimaAdulto > 120)
            throw new Exception("A idade mínima para inscrição de adulto deve ser de 1 a 120 anos.");

        if ((dto.ContatoSecretaria?.Trim().Length ?? 0) > 200)
            throw new Exception("O contato da secretaria deve ter até 200 caracteres.");
    }

    private static void AtribuirDadosComplementares(Evento evento, DTOEvento dto)
    {
        evento.IdadeMinimaInscricaoAdulto = new InteiroPositivo(dto.IdadeMinimaAdulto);
        evento.Regulamento = string.IsNullOrWhiteSpace(dto.Regulamento) ? null : new StringClob(dto.Regulamento);
        evento.ContatoSecretaria = string.IsNullOrWhiteSpace(dto.ContatoSecretaria)
            ? null
            : new String200(dto.ContatoSecretaria.Trim());
        AtribuirLogotipo(evento, dto.Logotipo);
    }

    private static void AtribuirLogotipo(Evento evento, string? logotipoBase64)
    {
        if (string.IsNullOrWhiteSpace(logotipoBase64))
        {
            evento.Logotipo = null;
            return;
        }

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(logotipoBase64);
        }
        catch (FormatException)
        {
            throw new Exception("O logotipo enviado não é uma imagem válida.");
        }

        if (bytes.Length > TamanhoMaximoLogotipo)
            throw new Exception("O logotipo deve ter até 1 MB.");

        var tipo = ObterTipoImagem(bytes)
                   ?? throw new Exception("O logotipo deve ser uma imagem PNG ou JPEG.");

        // Sem mudança na imagem, mantém o registro atual para não recriar o arquivo a cada alteração.
        if (evento.Logotipo != null && evento.Logotipo.Arquivo.AsSpan().SequenceEqual(bytes))
            return;

        if (evento.Logotipo == null)
            evento.Logotipo = new ArquivoBinario(bytes, tipo);
        else
        {
            evento.Logotipo.Arquivo = bytes;
            evento.Logotipo.Tipo = tipo;
        }
    }

    private static EnumTipoArquivoBinario? ObterTipoImagem(byte[] bytes)
    {
        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return EnumTipoArquivoBinario.ImagemPNG;

        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return EnumTipoArquivoBinario.ImagemJPEG;

        return null;
    }
}
