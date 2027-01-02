using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using EventoWeb.Secretaria.Relatorios.Relatorios.Implementacoes;

namespace EventoWeb.Secretaria.Testes.Etiquetas;

public class PdfEtiquetasTeste
{
    private readonly CenarioEtiquetas m_Cenario = new();

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(20, 1, 1)]
    [InlineData(21, 1, 2)]
    [InlineData(1, 20, 1)]
    [InlineData(2, 20, 2)]
    public void Usa_so_as_folhas_necessarias(int etiquetas, int posicaoInicial, int folhas)
    {
        var cracha = new RelatorioEtiquetaCracha().GerarPdf(
            Enumerable.Range(1, etiquetas).Select(x => m_Cenario.Adulto(x, $"Pessoa {x}")).ToList(), posicaoInicial);
        var caderno = new RelatorioEtiquetaCaderno().GerarPdf(
            Enumerable.Range(1, etiquetas).Select(x => Caderno($"Pessoa {x}")), posicaoInicial);

        Assert.Equal(folhas, cracha.Paginas().Length);
        Assert.Equal(folhas, caderno.Paginas().Length);
    }

    [Fact]
    public void Cracha_tem_nome_em_destaque_cidade_e_nome_completo()
    {
        var texto = Cracha(m_Cenario.Adulto(1, "Ana Beatriz Campos", "Bia", "São João del-Rei"));

        Assert.Equal(["Bia", "São João del-Rei", "Ana Beatriz Campos"], texto);
    }

    [Fact]
    public void Cracha_sem_nome_proprio_repete_o_nome_completo() =>
        Assert.Equal(["João Gonçalves", "João Gonçalves"], Cracha(m_Cenario.Adulto(1, "João Gonçalves")));

    [Fact]
    public void Cracha_com_nome_longo_mantem_a_cidade()
    {
        const string nome = "Maria Aparecida da Conceição Vasconcelos de Albuquerque";
        var texto = Cracha(m_Cenario.Adulto(1, nome, cidade: "Lavras"));

        Assert.Contains("Lavras", texto);
        Assert.Equal(nome, texto[^1]);
        Assert.Equal(nome, string.Join(" ", texto[..^2]));
    }

    [Fact]
    public void Caderninho_com_muitas_atividades_nao_perde_nenhuma()
    {
        var dados = Caderno("Ana");
        dados.Atividades = [.. Enumerable.Range(1, 12).Select(x => new DadosAtividadeInscrito
        {
            NomeAtividade = $"Atividade número {x}", NomeDivisao = $"Divisão com nome comprido {x}"
        })];

        var texto = string.Join(" ", new RelatorioEtiquetaCaderno().GerarPdf([dados]).Paginas()[0].Split((char[]?)null));

        Assert.All(Enumerable.Range(1, 12), x => Assert.Contains($"comprido {x}", texto));
    }

    private static string[] Cracha(Inscricao inscricao) =>
        [.. new RelatorioEtiquetaCracha().GerarPdf([inscricao]).Paginas()[0].Split('\n').Select(x => x.Trim())];

    private static DadosCadernoInscrito Caderno(string nome) =>
        new() { Id = 1, Nome = nome, Cidade = "", UF = "", Quarto = "Quarto 1" };
}
