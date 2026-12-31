using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Servicos.Atividades;

namespace EventoWeb.Secretaria.Testes.Atividades;

public class DivisaoManualTeste
{
    private readonly CenarioAtividade m_Cenario = new();

    private DivisaoManualAtividade Manual => new(m_Cenario.Atividade);

    [Fact]
    public void SemCoordenador_BloqueiaParticipantes_MasNaoCoordenadoresNemRemocao()
    {
        var sala1 = m_Cenario.Divisao("1");
        var sala2 = m_Cenario.Divisao("2", coordenada: false);
        var ana = m_Cenario.Adulto("Ana");
        sala1.AdicionarParticipante(ana);

        Assert.Throws<Exception>(() => Manual.Incluir(sala1, m_Cenario.Adulto("Bia")));
        Assert.Throws<Exception>(() => Manual.Mover(sala1, sala2, ana));
        Assert.Equal(["Ana"], sala1.Nomes());

        Manual.Remover(sala1, ana);
        Manual.DefinirCoordenador(sala2, ana, true);

        Assert.Empty(sala1.Nomes());
        Assert.Empty(m_Cenario.Atividade.DivisoesSemCoordenador);
    }

    [Fact]
    public void Incluir_ForaDasRegras_DeveLancarExcecao()
    {
        var sala = m_Cenario.Divisao("Jovens", vagas: 1, faixa: (14, 17));
        var outra = m_Cenario.Divisao("Outra");
        var jaAlocada = m_Cenario.Adulto("Ana", 15);
        outra.AdicionarParticipante(jaAlocada);

        Inscricao[] recusadas =
        [
            m_Cenario.Adulto("Velho", 40),
            m_Cenario.Adulto("Trabalhador", 15, EnumTipoParticipante.Trabalhador),
            m_Cenario.Pendente("Pendente"),
            m_Cenario.Crianca("Leo"),
            new CenarioAtividade().Adulto("De fora", 15),
            jaAlocada
        ];

        foreach (var inscricao in recusadas)
            Assert.ThrowsAny<Exception>(() => Manual.Incluir(sala, inscricao));
        Assert.Empty(sala.Nomes());

        Manual.Incluir(sala, m_Cenario.Adulto("J1", 15));
        Assert.ThrowsAny<Exception>(() => Manual.Incluir(sala, m_Cenario.Adulto("J2", 15)));
        Assert.Equal(["J1"], sala.Nomes());
    }

    [Fact]
    public void Mover_SemVagaNoDestino_NaoTiraDaOrigem()
    {
        var origem = m_Cenario.Divisao("1");
        var destino = m_Cenario.Divisao("2", vagas: 1);
        var ana = m_Cenario.Adulto("Ana");
        origem.AdicionarParticipante(ana);
        destino.AdicionarParticipante(m_Cenario.Adulto("Bia"));

        Assert.ThrowsAny<Exception>(() => Manual.Mover(origem, destino, ana));
        Assert.Throws<Exception>(() => Manual.Mover(origem, origem, ana));

        Assert.Equal(["Ana"], origem.Nomes());
        Assert.Equal(["Bia"], destino.Nomes());
    }

    [Fact]
    public void Mover_Coordenador_ContinuaCoordenadorMesmoComDestinoLotado()
    {
        var origem = m_Cenario.Divisao("1");
        var destino = m_Cenario.Divisao("2", vagas: 1, coordenada: false);
        destino.AdicionarParticipante(m_Cenario.Adulto("Bia"));
        var coordenador = origem.Coordenadores.Single().Inscricao;

        Manual.Mover(origem, destino, coordenador);

        Assert.Empty(origem.Participantes);
        Assert.Same(coordenador, Assert.Single(destino.Coordenadores).Inscricao);
    }

    [Fact]
    public void Coordenador_PodeSerDeFora_DaFaixaEDoTipo_MasNaoCrianca()
    {
        var infantil = new CenarioAtividade(EnumTipoInscricao.Infantil);
        var sala = infantil.Divisao("1", faixa: (3, 8), coordenada: false);
        var manual = new DivisaoManualAtividade(infantil.Atividade);
        var crianca = infantil.Crianca("Leo");

        Assert.ThrowsAny<Exception>(() => manual.DefinirCoordenador(sala, crianca, true));
        manual.DefinirCoordenador(sala, infantil.Adulto("Ana", tipo: EnumTipoParticipante.Trabalhador), true);

        Assert.Single(sala.Coordenadores);
        Assert.Empty(sala.Nomes());
    }

    [Fact]
    public void Coordenador_DeOutraDivisao_DeveLancarExcecao()
    {
        var sala1 = m_Cenario.Divisao("1");
        var sala2 = m_Cenario.Divisao("2");

        Assert.Throws<Exception>(() =>
            Manual.DefinirCoordenador(sala2, sala1.Coordenadores.Single().Inscricao, true));
        Assert.Single(sala2.Coordenadores);
    }

    [Fact]
    public void DeixarCoordenacao_SoSeCouberComoParticipante()
    {
        var sala = m_Cenario.Divisao("1", vagas: 1);
        var trabalhador = sala.Coordenadores.Single().Inscricao;
        var ana = m_Cenario.Adulto("Ana");
        sala.AdicionarCoordenador(ana);

        Assert.ThrowsAny<Exception>(() => Manual.DefinirCoordenador(sala, trabalhador, false));
        Manual.DefinirCoordenador(sala, ana, false);

        Assert.Equal(["Ana"], sala.Nomes());
        Assert.Same(trabalhador, Assert.Single(sala.Coordenadores).Inscricao);

        Manual.DefinirCoordenador(sala, ana, true);
        Manual.Incluir(sala, m_Cenario.Adulto("Bia"));
        Assert.ThrowsAny<Exception>(() => Manual.DefinirCoordenador(sala, ana, false));
        Assert.Equal(["Bia"], sala.Nomes());
    }
}
