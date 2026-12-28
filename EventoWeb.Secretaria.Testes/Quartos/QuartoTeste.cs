using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Testes.Quartos;

public class QuartoTeste
{
    private readonly CenarioQuartos m_Cenario = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void NomeVazio_DeveLancarExcecao(string? nome) =>
        Assert.Throws<ArgumentException>(() => m_Cenario.Quarto(nome!, EnumSexoQuarto.Feminino));

    [Fact]
    public void QuartoGeralMisto_DeveLancarExcecao() =>
        Assert.Throws<ArgumentException>(() => m_Cenario.Quarto("Q", EnumSexoQuarto.Misto));

    [Fact]
    public void CapacidadeMenorQueOcupacao_DeveLancarExcecaoEManterValor()
    {
        var quarto = m_Cenario.Quarto("Q", EnumSexoQuarto.Feminino, 3);
        quarto.AdicionarInscrito(m_Cenario.Adulto("Ana"));
        quarto.AdicionarInscrito(m_Cenario.Adulto("Bia"));

        Assert.Throws<ArgumentException>(() => quarto.Capacidade = 1);
        Assert.Equal(3, quarto.Capacidade);

        quarto.Capacidade = 2;
        quarto.Capacidade = null;
        Assert.Null(quarto.Capacidade);
    }

    [Fact]
    public void AlterarSexo_ComOcupanteIncompativel_DeveLancarExcecao()
    {
        var quarto = m_Cenario.Quarto("Q", EnumSexoQuarto.Feminino);
        quarto.AdicionarInscrito(m_Cenario.Adulto("Ana"));

        Assert.Throws<ArgumentException>(() => quarto.AtribuirSexoEEhFamilia(false, EnumSexoQuarto.Masculino));
        Assert.Equal(EnumSexoQuarto.Feminino, quarto.Sexo);

        quarto.AtribuirSexoEEhFamilia(true, EnumSexoQuarto.Misto);
        Assert.Equal(EnumSexoQuarto.Misto, quarto.Sexo);
    }

    [Fact]
    public void SexoNaoInformado_SoEntraEmQuartoMisto()
    {
        var pessoa = m_Cenario.Adulto("Alex", null);
        Assert.False(m_Cenario.Quarto("F", EnumSexoQuarto.Feminino).AceitaSexoDe(pessoa));
        Assert.False(m_Cenario.Quarto("M", EnumSexoQuarto.Masculino).AceitaSexoDe(pessoa));
        Assert.True(m_Cenario.Quarto("X", EnumSexoQuarto.Misto, familia: true).AceitaSexoDe(pessoa));
    }
}
