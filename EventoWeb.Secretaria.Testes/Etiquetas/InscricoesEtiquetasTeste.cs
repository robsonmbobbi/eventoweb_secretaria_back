using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;

namespace EventoWeb.Secretaria.Testes.Etiquetas;

public class InscricoesEtiquetasTeste
{
    private readonly CenarioEtiquetas m_Cenario = new();

    [Fact]
    public void Lista_em_ordem_alfabetica_ignorando_acento_e_maiuscula()
    {
        m_Cenario.Adulto(1, "Zélia");
        m_Cenario.Adulto(2, "beatriz");
        m_Cenario.Adulto(3, "Átila");
        m_Cenario.Adulto(4, "Ana");
        m_Cenario.Adulto(5, "Carlos");

        Assert.Equal(["Ana", "Átila", "beatriz", "Carlos", "Zélia"], Nomes(m_Cenario.Inscricoes.ListarAceitas(1)));
    }

    [Fact]
    public void Seleciona_so_as_escolhidas_em_ordem_alfabetica_qualquer_que_seja_a_ordem_dos_ids()
    {
        m_Cenario.Adulto(1, "Vera", cracha: "Aninha");
        m_Cenario.Adulto(2, "Bruno");
        m_Cenario.Adulto(3, "Ana");

        Assert.Equal(["Ana", "Vera"], Nomes(Selecionar([1, 3, 1])));
    }

    [Fact]
    public void Recusa_selecao_vazia_inscricao_fora_das_aceitas_e_outro_evento()
    {
        m_Cenario.Adulto(1, "Ana");

        Assert.Throws<ArgumentException>(() => Selecionar([]));
        Assert.Throws<ArgumentException>(() => Selecionar([1, 99]));
        Assert.Throws<ArgumentException>(() =>
            m_Cenario.Inscricoes.Selecionar(2, new DTOImpressaoEtiquetas { IdsInscricoes = [1] }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void Recusa_posicao_fora_da_folha(int posicao)
    {
        m_Cenario.Adulto(1, "Ana");
        Assert.Throws<ArgumentException>(() => Selecionar([1], posicao));
    }

    [Fact]
    public void Listagem_traz_criancas_de_qualquer_idade_com_quarto_e_atividades()
    {
        var ana = m_Cenario.Adulto(1, "Ana", cracha: "Aninha", cidade: "Lavras");
        var bebe = m_Cenario.Crianca(2, "Bebê", ana, 2);

        var quarto = m_Cenario.Quarto("Família 1");
        quarto.AdicionarInscrito(ana);
        m_Cenario.Quartos.Add(quarto);

        var atividade = new Atividade(m_Cenario.Evento, new String200("Oficina"), EnumTipoInscricao.Adulto,
            [EnumTipoParticipante.Participante]);
        var divisao = new DivisaoAtividade(atividade, "Música");
        divisao.AdicionarParticipante(ana);
        atividade.AdicionarDivisao(divisao);
        m_Cenario.Atividades.Add(atividade);

        var lista = new AppListagemEtiquetas(m_Cenario.Inscricoes).Listar(m_Cenario.IdEvento);

        Assert.Equal([1, 2], lista.Select(x => x.Id));
        Assert.Equal("Aninha", lista[0].NomeCracha);
        Assert.Equal("Família 1", lista[0].Quarto);
        Assert.Equal("Oficina", Assert.Single(lista[0].Atividades).NomeAtividade);
        Assert.Equal(EnumTipoParticipante.Participante, lista[0].TipoParticipante);
        Assert.Equal(EnumTipoInscricao.Infantil, lista[1].Tipo);
        Assert.Equal(2, lista[1].Idade);
        Assert.Null(lista[1].TipoParticipante);
        Assert.Null(lista[1].Quarto);
        Assert.NotNull(bebe);
    }

    private IList<Inscricao> Selecionar(int[] ids, int posicao = 1) => m_Cenario.Inscricoes.Selecionar(
        m_Cenario.IdEvento, new DTOImpressaoEtiquetas { IdsInscricoes = ids, PosicaoInicial = posicao });

    private static IEnumerable<string> Nomes(IEnumerable<Inscricao> inscricoes) =>
        inscricoes.Select(x => x.Pessoa.Nome.Valor);
}
