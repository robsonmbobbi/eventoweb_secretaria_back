using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Servicos.Quartos;

namespace EventoWeb.Secretaria.Testes.Quartos;

public class DivisaoAutomaticaTeste
{
    private readonly CenarioQuartos m_Cenario = new();

    private void Dividir(Quarto[] quartos, Inscricao[] inscricoes, int idade = 6) =>
        new DivisaoAutomaticaInscricoesPorQuarto(m_Cenario.Evento, idade).Dividir(quartos, inscricoes);

    [Fact]
    public void Familia_FicaInteiraEmUmUnicoQuarto()
    {
        var mae = m_Cenario.Adulto("Mãe");
        Quarto[] quartos =
        [
            m_Cenario.Quarto("F1", EnumSexoQuarto.Feminino, 6, true),
            m_Cenario.Quarto("F2", EnumSexoQuarto.Feminino, 6, true),
            m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 6, true)
        ];

        Dividir(quartos, [mae, m_Cenario.Crianca("Filha 1", mae), m_Cenario.Crianca("Filha 2", mae, 2)]);

        Assert.Equal(["Filha 1", "Filha 2", "Mãe"], quartos[0].Nomes());
        Assert.Empty(quartos[1].Inscritos);
        Assert.Empty(quartos[2].Inscritos);
    }

    [Fact]
    public void Familia_ComSexosDiferentes_VaiParaQuartoMisto()
    {
        var mae = m_Cenario.Adulto("Mãe");
        var feminino = m_Cenario.Quarto("F", EnumSexoQuarto.Feminino, 6, true);
        var misto = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 6, true);

        Dividir([feminino, misto], [mae, m_Cenario.Crianca("Filho", mae, 3, EnumSexo.Masculino)]);

        Assert.Empty(feminino.Inscritos);
        Assert.Equal(["Filho", "Mãe"], misto.Nomes());
    }

    [Fact]
    public void Familia_SemVagaParaTodos_FicaSemQuartoENaoSeSepara()
    {
        var mae = m_Cenario.Adulto("Mãe");
        var familia = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 1, true);
        var geral = m_Cenario.Quarto("G", EnumSexoQuarto.Feminino, 5);

        Dividir([familia, geral], [mae, m_Cenario.Crianca("Filha", mae), m_Cenario.Adulto("Ana")]);

        Assert.Empty(familia.Inscritos);
        Assert.Equal(["Ana"], geral.Nomes());
    }

    [Fact]
    public void Responsavel_QueNaoEstaNaLista_NaoEUsado()
    {
        var pai = m_Cenario.Adulto("Pai", EnumSexo.Masculino);
        var mae = m_Cenario.Adulto("Mãe");
        var filho = m_Cenario.Crianca("Filho", pai, 3, EnumSexo.Masculino, mae);
        var misto = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 6, true);

        Dividir([misto], [mae, filho]);

        Assert.Equal(["Filho", "Mãe"], misto.Nomes());
    }

    [Theory]
    [InlineData(6, 6, true)]
    [InlineData(7, 6, false)]
    [InlineData(7, 7, true)]
    public void IdadeLimite_DefineSeCriancaFicaComResponsavel(int idadeCrianca, int limite, bool comFamilia)
    {
        var mae = m_Cenario.Adulto("Mãe");
        var familia = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 6, true);
        var geral = m_Cenario.Quarto("G", EnumSexoQuarto.Feminino, 6);

        Dividir([familia, geral], [mae, m_Cenario.Crianca("Filha", mae, idadeCrianca)], limite);

        Assert.Equal(["Filha", "Mãe"], (comFamilia ? familia : geral).Nomes());
        Assert.Empty((comFamilia ? geral : familia).Inscritos);
    }

    [Fact]
    public void Rodizio_NaoPulaQuartoQuandoOutroLota()
    {
        Quarto[] quartos =
        [
            m_Cenario.Quarto("1", EnumSexoQuarto.Feminino, 1),
            m_Cenario.Quarto("2", EnumSexoQuarto.Feminino, 5),
            m_Cenario.Quarto("3", EnumSexoQuarto.Feminino, 5)
        ];

        Dividir(quartos, [.. Enumerable.Range(20, 5).Select(i => m_Cenario.Adulto($"P{i}", idade: i))]);

        Assert.Equal(["P20"], quartos[0].Nomes());
        Assert.Equal(["P21", "P23"], quartos[1].Nomes());
        Assert.Equal(["P22", "P24"], quartos[2].Nomes());
    }

    [Fact]
    public void SemVaga_SemQuartoOuSemSexo_FicamDeForaEADivisaoContinua()
    {
        var feminino = m_Cenario.Quarto("F", EnumSexoQuarto.Feminino, 1);
        var masculino = m_Cenario.Quarto("M", EnumSexoQuarto.Masculino);

        Dividir([feminino, masculino],
        [
            m_Cenario.Adulto("Alex", null), m_Cenario.Adulto("Ana", idade: 20), m_Cenario.Adulto("Bia", idade: 21),
            m_Cenario.Adulto("Caio", EnumSexo.Masculino), m_Cenario.Adulto("Davi", EnumSexo.Masculino)
        ]);

        Assert.Equal(["Ana"], feminino.Nomes());
        Assert.Equal(["Caio", "Davi"], masculino.Nomes());
    }

    [Fact]
    public void EmpateDeIdade_OrdenaPelaCidadeEAceitaCidadeVazia()
    {
        Quarto[] quartos = [m_Cenario.Quarto("1", EnumSexoQuarto.Feminino, 1), m_Cenario.Quarto("2", EnumSexoQuarto.Feminino, 1)];

        Dividir(quartos,
            [m_Cenario.Adulto("Lavras", cidade: "Lavras"), m_Cenario.Adulto("Barbacena", cidade: "Barbacena"), m_Cenario.Adulto("Vazia")]);

        Assert.Equal(["Vazia"], quartos[0].Nomes());
        Assert.Equal(["Barbacena"], quartos[1].Nomes());
    }

    [Fact]
    public void Dividir_RefazDoZero()
    {
        var quarto = m_Cenario.Quarto("F", EnumSexoQuarto.Feminino);
        var ana = m_Cenario.Adulto("Ana");
        quarto.AdicionarInscrito(ana, true);
        quarto.AdicionarInscrito(m_Cenario.Adulto("Desistente"));

        Dividir([quarto], [ana]);

        Assert.False(Assert.Single(quarto.Inscritos).EhCoordenador);
    }
}
