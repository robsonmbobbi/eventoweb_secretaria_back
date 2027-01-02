using System.Reflection;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;
using EventoWeb.Secretaria.Testes.Quartos;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

namespace EventoWeb.Secretaria.Testes.Etiquetas;

/// <summary>Inscrições aceitas com id, quartos e atividades em memória, no lugar dos repositórios.</summary>
internal class CenarioEtiquetas
{
    private const int ID_EVENTO = 1;

    private readonly CenarioQuartos m_Cenario = new();
    private readonly List<Inscricao> m_Aceitas = [];

    public int IdEvento => ID_EVENTO;
    public Evento Evento => m_Cenario.Evento;
    public List<Quarto> Quartos { get; } = [];
    public List<Atividade> Atividades { get; } = [];

    public InscricoesEtiquetas Inscricoes => new(
        Repositorio<IInscricoes>(nameof(IInscricoes.ListarPorSituacao), args =>
            args[0] is ID_EVENTO && args[1] is EnumSituacaoInscricao.Aceita ? m_Aceitas : []),
        Repositorio<IQuartos>(nameof(IQuartos.ListarTodosQuartosPorEventoComParticipantes), _ => Quartos),
        Repositorio<IAtividades>(nameof(IAtividades.ListarPorEvento), _ => Atividades));

    public InscricaoParticipante Adulto(int id, string nome, string? cracha = null, string? cidade = null) =>
        Aceitar(id, m_Cenario.Adulto(nome, cidade: cidade), cracha);

    public InscricaoInfantil Crianca(int id, string nome, InscricaoParticipante responsavel, int idade) =>
        Aceitar(id, m_Cenario.Crianca(nome, responsavel, idade), null);

    public Quarto Quarto(string nome) => m_Cenario.Quarto(nome, EnumSexoQuarto.Feminino);

    private T Aceitar<T>(int id, T inscricao, string? cracha) where T : Inscricao
    {
        typeof(Entidade).GetField("m_Id", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(inscricao, id);
        if (cracha != null)
            inscricao.NomeCracha = new String200(cracha);
        m_Aceitas.Add(inscricao);
        return inscricao;
    }

    private static T Repositorio<T>(string metodo, Func<object?[], object> resposta) where T : class
    {
        var repositorio = DispatchProxy.Create<T, RepositorioFalso>();
        ((RepositorioFalso)(object)repositorio).Respostas[metodo] = resposta;
        return repositorio;
    }
}

internal static class PdfExtensoes
{
    /// <summary>Texto de cada página do PDF.</summary>
    public static string[] Paginas(this byte[] pdf)
    {
        using var documento = new PdfDocument(new PdfReader(new MemoryStream(pdf)));
        return [.. Enumerable.Range(1, documento.GetNumberOfPages())
            .Select(x => PdfTextExtractor.GetTextFromPage(documento.GetPage(x)))];
    }
}
