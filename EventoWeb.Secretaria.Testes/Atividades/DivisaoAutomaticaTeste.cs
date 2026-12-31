using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Servicos.Atividades;

namespace EventoWeb.Secretaria.Testes.Atividades;

public class DivisaoAutomaticaTeste
{
    private readonly CenarioAtividade m_Cenario = new();

    private static void Dividir(CenarioAtividade cenario, params Inscricao[] inscricoes) =>
        new DivisaoAutomaticaAtividades(cenario.Atividade).Dividir(inscricoes);

    private Inscricao[] Adultos(int quantidade) =>
        [.. Enumerable.Range(1, quantidade).Select(x => m_Cenario.Adulto($"P{x}", 20 + x))];

    [Fact]
    public void SemDivisoes_DeveLancarExcecao() =>
        Assert.Throws<Exception>(() => Dividir(m_Cenario, m_Cenario.Adulto("Ana")));

    [Fact]
    public void ComDivisaoSemCoordenador_NaoAlteraNada()
    {
        var sala1 = m_Cenario.Divisao("Sala 1");
        sala1.AdicionarParticipante(m_Cenario.Adulto("Ana"));
        m_Cenario.Divisao("Sala 2", coordenada: false);

        var erro = Assert.Throws<Exception>(() => Dividir(m_Cenario, m_Cenario.Adulto("Bia")));

        Assert.Contains("Sala 2", erro.Message);
        Assert.Equal(["Ana"], sala1.Nomes());
    }

    [Fact]
    public void Equilibra_DosMaisNovosParaOsMaisVelhos()
    {
        var sala1 = m_Cenario.Divisao("1");
        var sala2 = m_Cenario.Divisao("2");

        Dividir(m_Cenario, [.. Adultos(5).Reverse()]);

        Assert.Equal(["P1", "P3", "P5"], sala1.Nomes());
        Assert.Equal(["P2", "P4"], sala2.Nomes());
    }

    [Fact]
    public void MesmaIdade_OrdenaPelaCidade()
    {
        var sala1 = m_Cenario.Divisao("1");
        m_Cenario.Divisao("2");

        Dividir(m_Cenario,
            m_Cenario.Adulto("C", cidade: "Contagem"),
            m_Cenario.Adulto("A", cidade: "Araxá"),
            m_Cenario.Adulto("B", cidade: "Betim"));

        Assert.Equal(["A", "C"], sala1.Nomes());
    }

    [Fact]
    public void SoEntramOsTiposMarcados()
    {
        var sala = m_Cenario.Divisao("1");

        Dividir(m_Cenario,
            m_Cenario.Adulto("Ana"),
            m_Cenario.Adulto("Bia", tipo: EnumTipoParticipante.ParticipanteTrabalhador),
            m_Cenario.Adulto("Caio", tipo: EnumTipoParticipante.Trabalhador),
            m_Cenario.Crianca("Leo"));

        Assert.Equal(["Ana", "Bia"], sala.Nomes());
    }

    [Fact]
    public void Infantil_SoEntramCriancas()
    {
        var infantil = new CenarioAtividade(EnumTipoInscricao.Infantil);
        var sala = infantil.Divisao("1");

        Dividir(infantil, infantil.Adulto("Ana"), infantil.Crianca("Leo"));

        Assert.Equal(["Leo"], sala.Nomes());
    }

    [Fact]
    public void FaixaEtaria_TemPreferencia_EQuemSobraVaiParaSemFaixa()
    {
        var livre = m_Cenario.Divisao("Livre");
        var jovens = m_Cenario.Divisao("Jovens", vagas: 1, faixa: (14, 17));

        Dividir(m_Cenario, m_Cenario.Adulto("J1", 14), m_Cenario.Adulto("J2", 17), m_Cenario.Adulto("Ana", 40));

        Assert.Equal(["J1"], jovens.Nomes());
        Assert.Equal(["Ana", "J2"], livre.Nomes());
    }

    [Fact]
    public void SemVagaOuForaDaFaixa_FicaSemDivisao()
    {
        var jovens = m_Cenario.Divisao("Jovens", vagas: 1, faixa: (14, 17));

        Dividir(m_Cenario, m_Cenario.Adulto("J1", 14), m_Cenario.Adulto("J2", 15), m_Cenario.Adulto("Ana", 40));

        Assert.Equal(["J1"], jovens.Nomes());
    }

    [Fact]
    public void NumeroPar_PassaOUltimoParaOutraDivisao()
    {
        var par = m_Cenario.Divisao("Par", par: true);
        var livre = m_Cenario.Divisao("Livre");

        Dividir(m_Cenario, Adultos(6));

        Assert.Equal(["P1", "P3"], par.Nomes());
        Assert.Equal(["P2", "P4", "P5", "P6"], livre.Nomes());
    }

    [Fact]
    public void NumeroPar_DuasImpares_SeCompletam()
    {
        var par1 = m_Cenario.Divisao("1", par: true);
        var par2 = m_Cenario.Divisao("2", par: true);

        Dividir(m_Cenario, Adultos(6));

        Assert.Equal(2, par1.Nomes().Length);
        Assert.Equal(4, par2.Nomes().Length);
    }

    [Fact]
    public void NumeroPar_SemOutraDivisao_DeixaUmDeFora()
    {
        var par = m_Cenario.Divisao("Par", par: true);

        Dividir(m_Cenario, Adultos(3));

        Assert.Equal(["P1", "P2"], par.Nomes());
    }

    [Fact]
    public void Refaz_MantendoCoordenadores()
    {
        var sala1 = m_Cenario.Divisao("1");
        var sala2 = m_Cenario.Divisao("2");
        var ana = m_Cenario.Adulto("Ana", 20);
        var bia = m_Cenario.Adulto("Bia", 25);
        var caio = m_Cenario.Adulto("Caio", 30);
        sala1.AdicionarCoordenador(caio);
        sala2.AdicionarParticipante(ana);
        sala2.AdicionarParticipante(bia);

        Dividir(m_Cenario, ana, bia, caio);

        Assert.Equal(["Ana"], sala1.Nomes());
        Assert.Equal(["Bia"], sala2.Nomes());
        Assert.Equal(2, sala1.Coordenadores.Count());
        Assert.Single(sala2.Coordenadores);
    }
}
