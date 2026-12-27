using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Servicos.Notificacoes;

namespace EventoWeb.Secretaria.Aplicacao.Notificacoes;

/// <summary>
/// Cadastro dos modelos de mensagem (e-mail e WhatsApp) de um evento.
/// O conteúdo de um modelo não muda depois de incluído (anexos vão na inclusão);
/// só se ativa/inativa ou exclui (se ainda não gerou mensagens).
/// </summary>
public class AppModeloMensagemCadastro(
    IContexto contexto,
    IEventos eventos,
    IModelosMensagemSecretaria modelos) : AppEventoBase(contexto, eventos)
{
    public const int TamanhoMaximoAnexo = 5 * 1024 * 1024;

    public IList<DTOModeloMensagem> Listar(int idEvento)
    {
        var resultado = new List<DTOModeloMensagem>();
        ExecutarSeguramente(() =>
        {
            var quantidades = modelos.ContarMensagensPorModelo(idEvento);
            resultado = modelos.ListarPorEvento(idEvento)
                .OrderBy(m => m.Tipo).ThenBy(m => m.Meio).ThenBy(m => m.Nome.Valor)
                .Select(m => Converter(m, quantidades.GetValueOrDefault(m.Id)))
                .ToList();
        });
        return resultado;
    }

    public DTOModeloMensagem Obter(int id)
    {
        DTOModeloMensagem? resultado = null;
        ExecutarSeguramente(() =>
        {
            var modelo = ObterModelo(id);
            resultado = Converter(modelo, Quantidade(modelo));
        });
        return resultado!;
    }

    public DTOModeloMensagem IncluirEmail(int idEvento, DTOModeloEmailCadastro dto)
    {
        var id = 0;
        ExecutarSeguramente(() =>
        {
            var modelo = new ModeloMensagemEmail(ObterOuExcecao(idEvento), dto.Tipo, Nome(dto.Nome), Assunto(dto.Assunto), Mensagem(dto.Mensagem))
            {
                Ativo = dto.Ativo
            };
            foreach (var anexo in dto.Anexos ?? [])
                modelo.IncluirAnexo(CriarAnexo(anexo));
            modelos.Incluir(modelo);
            id = modelo.Id;
        });
        // Os ids dos anexos só existem depois da gravação; relê para devolvê-los.
        return Obter(id);
    }

    public DTOModeloMensagem IncluirWhatsapp(int idEvento, DTOModeloWhatsappCadastro dto)
    {
        var id = 0;
        ExecutarSeguramente(() =>
        {
            var modelo = new ModeloMensagemWhatsapp(ObterOuExcecao(idEvento), dto.Tipo, Nome(dto.Nome), Template(dto.NomeTemplate), Idioma(dto.IdiomaTemplate))
            {
                Ativo = dto.Ativo
            };
            if (dto.Anexo != null)
                modelo.DefinirAnexo(CriarAnexo(dto.Anexo));
            modelos.Incluir(modelo);
            id = modelo.Id;
        });
        // Os ids dos anexos só existem depois da gravação; relê para devolvê-los.
        return Obter(id);
    }

    public DTOModeloMensagem DefinirAtivo(int id, bool ativo)
    {
        DTOModeloMensagem? resultado = null;
        ExecutarSeguramente(() =>
        {
            var modelo = ObterModelo(id);
            modelo.Ativo = ativo;
            modelos.Atualizar(modelo);
            resultado = Converter(modelo, Quantidade(modelo));
        });
        return resultado!;
    }

    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var modelo = ObterModelo(id);
            var quantidade = Quantidade(modelo);
            if (quantidade > 0)
                throw new Exception(
                    $"O modelo \"{modelo.Nome.Valor}\" não pode ser excluído porque já foi usado em " +
                    (quantidade == 1 ? "1 mensagem" : $"{quantidade} mensagens") +
                    ". Para parar de enviar, inative o modelo.");

            modelos.Excluir(modelo);
        });
    }

    public static IList<DTOVariavelNotificacao> ListarVariaveis(EnumTipoNotificacao tipo, EnumMeioNotificacao meio) =>
        CatalogoVariaveisNotificacao.Listar(tipo, meio)
            .Select(v => new DTOVariavelNotificacao { Chave = v.Chave, Descricao = v.Descricao, Exemplo = v.Exemplo })
            .ToList();

    private ModeloMensagemNotificacao ObterModelo(int id) =>
        modelos.Obter(id) ?? throw new Exception($"Modelo de mensagem não encontrado com o id {id}");

    private int Quantidade(ModeloMensagemNotificacao modelo) =>
        modelos.ContarMensagensPorModelo(modelo.Evento.Id).GetValueOrDefault(modelo.Id);

    private static String200 Nome(string? nome) => Texto200(nome, "o nome do modelo");
    private static String200 Assunto(string? assunto) => Texto200(assunto, "o assunto do e-mail");

    private static String200 Template(string? template)
    {
        var valor = Texto200(template, "o nome do template na Meta").Valor;
        // A Meta só aceita minúsculas, números e sublinhado no nome do template.
        if (valor.Any(c => !(char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_')))
            throw new Exception("O nome do template deve ter só letras minúsculas, números e _ (como no WhatsApp Manager).");
        return new String200(valor);
    }

    private static String100? Idioma(string? idioma)
    {
        if (string.IsNullOrWhiteSpace(idioma))
            return null;
        var valor = idioma.Trim();
        if (valor.Length > 100)
            throw new Exception("O idioma do template deve ter até 100 caracteres.");
        return new String100(valor);
    }

    private static StringClob Mensagem(string? mensagem)
    {
        // O editor devolve HTML; sem texto visível a mensagem está vazia.
        var semTags = System.Text.RegularExpressions.Regex.Replace(mensagem ?? "", "<[^>]*>", "").Replace("&nbsp;", " ");
        if (string.IsNullOrWhiteSpace(semTags))
            throw new Exception("Escreva a mensagem do e-mail.");
        return new StringClob(mensagem!);
    }

    private static String200 Texto200(string? valor, string descricao)
    {
        var texto = Validacao.Obrigatorio(valor, descricao);
        if (texto.Length > 200)
            throw new Exception($"Informe {descricao} com até 200 caracteres.");
        return new String200(texto);
    }

    private static AnexoModeloMensagem CriarAnexo(DTOAnexoInclusao dto)
    {
        var nome = Path.GetFileName(Validacao.Obrigatorio(dto.NomeArquivo, "o nome do arquivo"));
        if (nome.Length > 200)
            nome = nome[^200..];

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(dto.Conteudo ?? "");
        }
        catch (FormatException)
        {
            throw new Exception($"Não foi possível ler o arquivo \"{nome}\".");
        }

        if (bytes.Length == 0)
            throw new Exception($"O arquivo \"{nome}\" está vazio.");
        if (bytes.Length > TamanhoMaximoAnexo)
            throw new Exception($"O arquivo \"{nome}\" passa de 5 MB.");

        var tipo = TipoArquivo(bytes)
            ?? throw new Exception($"\"{nome}\" não é PDF, PNG ou JPEG.");

        return new AnexoModeloMensagem(new String200(nome), new ArquivoBinario(bytes, tipo));
    }

    private static EnumTipoArquivoBinario? TipoArquivo(byte[] b)
    {
        if (b.Length >= 4 && b[0] == 0x25 && b[1] == 0x50 && b[2] == 0x44 && b[3] == 0x46)
            return EnumTipoArquivoBinario.PDF;
        if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47)
            return EnumTipoArquivoBinario.ImagemPNG;
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF)
            return EnumTipoArquivoBinario.ImagemJPEG;
        return null;
    }

    internal static DTOModeloMensagem Converter(ModeloMensagemNotificacao modelo, int quantidadeMensagens)
    {
        var dto = new DTOModeloMensagem
        {
            Id = modelo.Id,
            Meio = modelo.Meio,
            Tipo = modelo.Tipo,
            Nome = modelo.Nome.Valor,
            Ativo = modelo.Ativo,
            QuantidadeMensagens = quantidadeMensagens,
            Anexos = modelo.Anexos.Select(a => new DTOAnexoModeloMensagem
            {
                Id = a.Id,
                NomeArquivo = a.NomeArquivo.Valor,
                TipoArquivo = a.Arquivo.Tipo,
                Tamanho = a.Arquivo.Arquivo.Length
            }).ToList()
        };

        switch (modelo)
        {
            case ModeloMensagemEmail email:
                dto.Meio = EnumMeioNotificacao.EMail;
                dto.Assunto = email.Assunto?.Valor;
                dto.Mensagem = email.Mensagem?.Valor;
                break;
            case ModeloMensagemWhatsapp whatsapp:
                dto.Meio = EnumMeioNotificacao.WhatsApp;
                dto.NomeTemplate = whatsapp.NomeTemplate?.Valor;
                dto.IdiomaTemplate = whatsapp.IdiomaTemplate?.Valor;
                break;
        }

        return dto;
    }
}
