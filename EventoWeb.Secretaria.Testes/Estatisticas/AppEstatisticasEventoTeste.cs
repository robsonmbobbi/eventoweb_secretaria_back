using System.Reflection;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Estatisticas;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Testes.Quartos;

namespace EventoWeb.Secretaria.Testes.Estatisticas;

public class AppEstatisticasEventoTeste
{
    private const int ID_EVENTO = 1;

    private readonly CenarioQuartos m_Cenario = new();
    private readonly List<Inscricao> m_Aceitas = [];
    private readonly List<Inscricao> m_Pendentes = [];

    [Fact]
    public void Evento_sem_inscricoes_devolve_tudo_zerado()
    {
        var estatisticas = Obter();

        Assert.Equal((0, 0), Par(estatisticas.Inscricoes));
        Assert.Empty(estatisticas.Alergias);
        Assert.Empty(estatisticas.Cidades);
        Assert.Equal(0, App().ObterResumo(ID_EVENTO).Aceitas);
    }

    [Fact]
    public void Resumo_conta_aceitas_pendentes_quem_dorme_e_criancas()
    {
        var ana = Adulto();
        Adulto(x => x.DormeEvento = false);
        Aceitar(m_Cenario.Crianca("Bebê", ana));
        m_Pendentes.Add(m_Cenario.Adulto("Pendente"));

        var resumo = App().ObterResumo(ID_EVENTO);

        Assert.Equal((3, 1, 2, 1), (resumo.Aceitas, resumo.Pendentes, resumo.Dormem, resumo.Criancas));
    }

    [Fact]
    public void Painel_ignora_as_pendentes()
    {
        Adulto();
        m_Pendentes.Add(m_Cenario.Adulto("Pendente"));

        Assert.Equal(1, Obter().Inscricoes.Total);
    }

    [Fact]
    public void Conta_por_tipo_sexo_e_pernoite_com_os_presentes()
    {
        var ana = Adulto(x => x.ConfirmadoNoEvento = true);
        Adulto(x => x.Tipo = EnumTipoParticipante.ParticipanteTrabalhador);
        Adulto(x => { x.Tipo = EnumTipoParticipante.Trabalhador; x.DormeEvento = false; x.ConfirmadoNoEvento = true; });
        Adulto(x => { x.Tipo = null; x.Pessoa.Sexo = null; });
        Aceitar(m_Cenario.Crianca("Léo", ana, sexo: EnumSexo.Masculino));

        var e = Obter();

        Assert.Equal((5, 2), Par(e.Inscricoes));
        Assert.Equal((4, 1), Par(e.Dormem));
        Assert.Equal((1, 1), Par(e.NaoDormem));
        Assert.Equal((1, 1), Par(e.Tipos.Participantes));
        Assert.Equal((1, 0), Par(e.Tipos.ParticipantesTrabalhadores));
        Assert.Equal((1, 1), Par(e.Tipos.Trabalhadores));
        Assert.Equal((1, 0), Par(e.Tipos.Criancas));
        Assert.Equal((1, 0), Par(e.Tipos.NaoInformado));
        Assert.Equal((3, 2), Par(e.Sexo.Feminino));
        Assert.Equal((1, 0), Par(e.Sexo.Masculino));
        Assert.Equal((1, 0), Par(e.Sexo.NaoInformado));
    }

    [Fact]
    public void Conta_vegetarianos_diabeticos_e_adocante()
    {
        Adulto(x => { x.Pessoa.EhVegetariano = true; x.Pessoa.EhDiabetico = true; });
        Adulto(x => { x.Pessoa.EhVegetariano = true; x.ConfirmadoNoEvento = true; });
        Adulto(x => x.Pessoa.UsaAdocanteDiariamente = true);

        var e = Obter();

        Assert.Equal((2, 1), Par(e.Vegetarianos));
        Assert.Equal((1, 0), Par(e.Diabeticos));
        Assert.Equal((1, 0), Par(e.UsamAdocante));
    }

    [Fact]
    public void Separa_as_criancas_por_faixa_de_idade_e_sexo()
    {
        m_Cenario.Evento.IdadeMinimaInscricaoAdulto = new InteiroPositivo(15);
        var ana = Adulto();
        foreach (var idade in new[] { 1, 3, 4, 6, 7, 9, 10, 14 })
            Aceitar(m_Cenario.Crianca($"Criança {idade}", ana, idade,
                idade < 4 ? EnumSexo.Masculino : EnumSexo.Feminino));
        Aceitar(m_Cenario.Crianca("Sem data", ana)).Pessoa.DataNascimento = null;

        var e = Obter().Evangelizacao;

        Assert.Equal(9, e.Criancas.Total);
        Assert.Equal(2, e.De0a3Anos.Total);
        Assert.Equal(2, e.De4a6Anos.Total);
        Assert.Equal(2, e.De7a9Anos.Total);
        Assert.Equal(2, e.De10AnosOuMais.Total);
        Assert.Equal(1, e.IdadeNaoInformada.Total);
        Assert.Equal(2, e.Sexo.Masculino.Total);
        Assert.Equal(7, e.Sexo.Feminino.Total);
    }

    [Fact]
    public void Evento_antecipado_para_antes_do_nascimento_nao_gera_erro()
    {
        var bebe = Aceitar(m_Cenario.Crianca("Bebê", Adulto(), 1));
        bebe.Pessoa.DataNascimento = new DataAniversario(DateTime.Today);
        m_Cenario.Evento.PeriodoRealizacaoEvento = new Periodo(DateTime.Today.AddDays(-5), DateTime.Today);

        Assert.Equal(1, Obter().Evangelizacao.De0a3Anos.Total);
    }

    [Fact]
    public void Alergias_saem_distintas_e_em_ordem_alfabetica()
    {
        foreach (var texto in new[] { "Soja", " amendoim ", "Amendoim", "Água de coco" })
            Adulto(x => x.Pessoa.AlergiaAlimentos = new String100(texto));
        Adulto();

        Assert.Equal(["Água de coco", "amendoim", "Soja"], Obter().Alergias);
    }

    [Fact]
    public void Agrupa_cidades_da_maior_para_a_menor_com_as_nao_informadas_no_fim()
    {
        Cidade("Lavras", "MG", presente: true);
        Cidade("LAVRAS ", "MG");
        Cidade("Lavras", "MG");
        Cidade("Bom Jesus", "RJ");
        Cidade("Bom Jesus", "MG");
        for (var i = 0; i < 4; i++)
            Cidade(null, "MG");

        var cidades = Obter().Cidades;

        Assert.Equal(4, cidades.Count);
        Assert.Equal(("Lavras", "MG", 3, 1),
            (cidades[0].Cidade, cidades[0].UF, cidades[0].Total, cidades[0].Presentes));
        Assert.Equal(["MG", "RJ"], cidades.Skip(1).Take(2).Select(x => x.UF).Order());
        Assert.Equal((null, null, 4), (cidades[3].Cidade, cidades[3].UF, cidades[3].Total));
    }

    private DTOEstatisticasEvento Obter() => App().Obter(ID_EVENTO);

    private AppEstatisticasEvento App()
    {
        var inscricoes = DispatchProxy.Create<IInscricoes, RepositorioFalso>();
        ((RepositorioFalso)(object)inscricoes).Respostas[nameof(IInscricoes.ListarPorSituacao)] = args =>
            (EnumSituacaoInscricao)args[1]! switch
            {
                EnumSituacaoInscricao.Aceita => m_Aceitas,
                EnumSituacaoInscricao.Pendente => m_Pendentes,
                _ => new List<Inscricao>()
            };
        return new AppEstatisticasEvento(
            DispatchProxy.Create<IContexto, RepositorioFalso>(),
            inscricoes,
            DispatchProxy.Create<IAtividades, RepositorioFalso>());
    }

    private T Aceitar<T>(T inscricao) where T : Inscricao
    {
        m_Aceitas.Add(inscricao);
        return inscricao;
    }

    private InscricaoParticipante Adulto(Action<InscricaoParticipante>? ajuste = null)
    {
        var inscricao = Aceitar(m_Cenario.Adulto("Pessoa"));
        ajuste?.Invoke(inscricao);
        return inscricao;
    }

    private void Cidade(string? cidade, string? uf, bool presente = false) => Adulto(x =>
    {
        x.Pessoa.Cidade = cidade == null ? null : new String300(cidade);
        x.Pessoa.UF = uf == null ? null : new UF(uf);
        x.ConfirmadoNoEvento = presente;
    });

    private static (int, int) Par(DTOContagem c) => (c.Total, c.Presentes);
}
