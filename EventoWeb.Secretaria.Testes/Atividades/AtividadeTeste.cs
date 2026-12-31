using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Testes.Atividades;

public class AtividadeTeste
{
    private readonly CenarioAtividade m_Cenario = new();

    [Fact]
    public void AtividadeAdulta_SemTipos_DeveLancarExcecao() =>
        Assert.Throws<ArgumentException>(() => m_Cenario.Atividade.AlterarPublico(EnumTipoInscricao.Adulto, []));

    [Fact]
    public void AlterarPublico_ParaInfantil_LimpaOsTipos()
    {
        m_Cenario.Atividade.AlterarPublico(EnumTipoInscricao.Infantil, [EnumTipoParticipante.Participante]);

        Assert.Empty(m_Cenario.Atividade.TipoParticipantes);
        Assert.True(m_Cenario.Atividade.AceitaParticipante(m_Cenario.Crianca("Leo")));
        Assert.False(m_Cenario.Atividade.AceitaParticipante(m_Cenario.Adulto("Ana")));
    }

    [Fact]
    public void AlterarPublico_ComParticipanteQueSairia_NaoAlteraNada()
    {
        m_Cenario.Divisao("1").AdicionarParticipante(m_Cenario.Adulto("Ana"));

        Assert.Throws<ArgumentException>(() =>
            m_Cenario.Atividade.AlterarPublico(EnumTipoInscricao.Adulto, [EnumTipoParticipante.Trabalhador]));

        Assert.Equal(
            [EnumTipoParticipante.Participante, EnumTipoParticipante.ParticipanteTrabalhador],
            m_Cenario.Atividade.TiposAceitos);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Divisao_SemNome_DeveLancarExcecao(string nome) =>
        Assert.Throws<ArgumentException>(() => new DivisaoAtividade(m_Cenario.Atividade, nome));

    [Fact]
    public void Divisao_ComNomeMaiorQueOLimite_DeveLancarExcecao() =>
        Assert.Throws<ArgumentException>(() => new DivisaoAtividade(m_Cenario.Atividade, new string('a', 201)));

    [Theory]
    [InlineData(0, false)]
    [InlineData(-2, true)]
    [InlineData(5, true)]
    public void Divisao_ComVagasInvalidas_DeveLancarExcecao(int vagas, bool par) =>
        Assert.Throws<ArgumentException>(() => m_Cenario.Divisao("1").DefinirVagas(vagas, par));

    [Fact]
    public void Coordenador_NaoOcupaVaga()
    {
        var divisao = m_Cenario.Divisao("1", vagas: 1);

        divisao.AdicionarParticipante(m_Cenario.Adulto("Ana"));

        Assert.False(divisao.TemVaga);
        Assert.Throws<ArgumentException>(() => divisao.AdicionarParticipante(m_Cenario.Adulto("Bia")));
        Assert.Equal(["Ana"], divisao.Nomes());
    }

    [Fact]
    public void AlterarVagasOuFaixa_QueDeixariaAlguemDeFora_NaoAltera()
    {
        var divisao = m_Cenario.Divisao("1", vagas: 4);
        divisao.AdicionarParticipante(m_Cenario.Adulto("Ana", 30));
        divisao.AdicionarParticipante(m_Cenario.Adulto("Bia", 40));

        Assert.Throws<ArgumentException>(() => divisao.DefinirVagas(1, false));
        Assert.Throws<ArgumentException>(() => divisao.FaixaEtaria = new IntervaloInteiroPositivo(30, 35));

        Assert.Equal(4, divisao.NumeroTotalParticipantes);
        Assert.Null(divisao.FaixaEtaria);
    }

    [Fact]
    public void SemDataDeNascimento_SoEntraEmDivisaoSemFaixa()
    {
        var ana = m_Cenario.Adulto("Ana");
        ana.Pessoa.DataNascimento = null;

        Assert.Throws<ArgumentException>(() =>
            m_Cenario.Divisao("Jovens", faixa: (14, 40)).AdicionarParticipante(ana));

        var livre = m_Cenario.Divisao("Livre");
        livre.AdicionarParticipante(ana);
        Assert.Equal(["Ana"], livre.Nomes());
    }
}
