using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Servicos.Quartos;

namespace EventoWeb.Secretaria.Testes.Quartos;

public class DivisaoManualTeste
{
    private readonly CenarioQuartos m_Cenario = new();

    private static DivisaoManualInscricaoPorQuarto Divisao(params Quarto[] quartos) => new(quartos);

    [Fact]
    public void Mover_ParaQuartoComCapacidade_EPerdeCoordenacao()
    {
        var origem = m_Cenario.Quarto("1", EnumSexoQuarto.Feminino, 2);
        var destino = m_Cenario.Quarto("2", EnumSexoQuarto.Feminino, 2);
        var ana = m_Cenario.Adulto("Ana");
        origem.AdicionarInscrito(ana, true);

        Divisao(origem, destino).Mover(origem, destino, [ana]);

        Assert.Empty(origem.Inscritos);
        Assert.False(Assert.Single(destino.Inscritos).EhCoordenador);
    }

    [Fact]
    public void Mover_APartirDeQuartoMisto()
    {
        var origem = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 4, true);
        var destino = m_Cenario.Quarto("2", EnumSexoQuarto.Feminino);
        var ana = m_Cenario.Adulto("Ana");
        origem.AdicionarInscrito(ana);

        Divisao(origem, destino).Mover(origem, destino, [ana]);

        Assert.Equal(["Ana"], destino.Nomes());
    }

    [Fact]
    public void Mover_GrupoSemVaga_NaoAlteraNenhumQuarto()
    {
        var origem = m_Cenario.Quarto("X", EnumSexoQuarto.Misto, 4, true);
        var destino = m_Cenario.Quarto("2", EnumSexoQuarto.Feminino, 1);
        var mae = m_Cenario.Adulto("Mãe");
        var filha = m_Cenario.Crianca("Filha", mae);
        origem.AdicionarInscrito(mae);
        origem.AdicionarInscrito(filha);

        Assert.Throws<Exception>(() => Divisao(origem, destino).Mover(origem, destino, [mae, filha]));

        Assert.Equal(["Filha", "Mãe"], origem.Nomes());
        Assert.Empty(destino.Inscritos);
    }

    [Fact]
    public void Mover_ParaOMesmoQuarto_DeveLancarExcecao()
    {
        var quarto = m_Cenario.Quarto("1", EnumSexoQuarto.Feminino);
        var ana = m_Cenario.Adulto("Ana");
        quarto.AdicionarInscrito(ana);

        Assert.Throws<Exception>(() => Divisao(quarto).Mover(quarto, quarto, [ana]));
        Assert.Single(quarto.Inscritos);
    }

    [Fact]
    public void Incluir_EmQuartoDeOutroSexo_SoCriancaPode()
    {
        var quarto = m_Cenario.Quarto("F", EnumSexoQuarto.Feminino);
        var mae = m_Cenario.Adulto("Mãe");
        var filho = m_Cenario.Crianca("Filho", mae, 8, EnumSexo.Masculino);
        var pai = m_Cenario.Adulto("Pai", EnumSexo.Masculino);

        Divisao(quarto).Incluir(quarto, [mae, filho]);
        var erro = Assert.Throws<Exception>(() => Divisao(quarto).Incluir(quarto, [pai]));

        Assert.Contains("feminino", erro.Message);
        Assert.Equal(["Filho", "Mãe"], quarto.Nomes());
    }

    [Fact]
    public void Incluir_QuemJaTemQuarto_DeveLancarExcecao()
    {
        var q1 = m_Cenario.Quarto("1", EnumSexoQuarto.Feminino);
        var q2 = m_Cenario.Quarto("2", EnumSexoQuarto.Feminino);
        var ana = m_Cenario.Adulto("Ana");
        q1.AdicionarInscrito(ana);

        Assert.Throws<Exception>(() => Divisao(q1, q2).Incluir(q2, [ana]));
        Assert.Empty(q2.Inscritos);
    }

    [Fact]
    public void Incluir_QuemNaoDorme_NaoFoiAceitoOuEDeOutroEvento_DeveLancarExcecao()
    {
        var quarto = m_Cenario.Quarto("1", EnumSexoQuarto.Feminino);
        var naoDorme = m_Cenario.Adulto("Ana");
        naoDorme.DormeEvento = false;
        var pendente = new InscricaoParticipante(m_Cenario.Evento, m_Cenario.Adulto("Bia").Pessoa, DateTime.Now);
        var deFora = new CenarioQuartos().Adulto("Cida");

        foreach (var inscricao in new[] { naoDorme, pendente, deFora })
            Assert.Throws<Exception>(() => Divisao(quarto).Incluir(quarto, [inscricao]));

        Assert.Empty(quarto.Inscritos);
    }

    [Fact]
    public void Remover_QuemNaoEstaNoQuarto_NaoAlteraNada()
    {
        var quarto = m_Cenario.Quarto("1", EnumSexoQuarto.Feminino);
        var ana = m_Cenario.Adulto("Ana");
        quarto.AdicionarInscrito(ana);

        Assert.Throws<Exception>(() => Divisao(quarto).Remover(quarto, [ana, m_Cenario.Adulto("Bia")]));
        Assert.Single(quarto.Inscritos);

        Divisao(quarto).Remover(quarto, [ana]);
        Assert.Empty(quarto.Inscritos);
    }

    [Fact]
    public void Coordenador_CriancaNaoPode()
    {
        var quarto = m_Cenario.Quarto("F", EnumSexoQuarto.Feminino);
        var mae = m_Cenario.Adulto("Mãe");
        var filha = m_Cenario.Crianca("Filha", mae);
        quarto.AdicionarInscrito(mae);
        quarto.AdicionarInscrito(filha);

        Divisao(quarto).DefinirCoordenador(quarto, mae, true);
        Assert.Throws<Exception>(() => Divisao(quarto).DefinirCoordenador(quarto, filha, true));

        Assert.Equal("Mãe", Assert.Single(quarto.Inscritos, x => x.EhCoordenador).Inscricao.Pessoa.Nome.Valor);
    }
}
