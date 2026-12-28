using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Testes.Quartos;

/// <summary>Um evento com quartos e inscrições aceitas, para os testes da divisão.</summary>
internal class CenarioQuartos
{
    public Evento Evento { get; } = NovoEvento();

    public static Evento NovoEvento() => new(
        new String200("Encontro"),
        new Periodo(DateTime.Today, DateTime.Today.AddDays(30)),
        new Periodo(DateTime.Today.AddDays(31), DateTime.Today.AddDays(35)))
    {
        IdadeMinimaInscricaoAdulto = new InteiroPositivo(12)
    };

    public Quarto Quarto(string nome, EnumSexoQuarto sexo, int? capacidade = null, bool familia = false) =>
        new(Evento, nome, familia, sexo) { Capacidade = capacidade };

    public InscricaoParticipante Adulto(
        string nome, EnumSexo? sexo = EnumSexo.Feminino, int idade = 30, string? cidade = null)
    {
        var inscricao = new InscricaoParticipante(Evento, Pessoa(nome, sexo, idade, cidade), DateTime.Now)
        {
            Tipo = EnumTipoParticipante.Participante
        };
        inscricao.TornarPendente();
        inscricao.Aceitar();
        return inscricao;
    }

    public InscricaoInfantil Crianca(
        string nome, InscricaoParticipante responsavel, int idade = 4, EnumSexo? sexo = EnumSexo.Feminino,
        InscricaoParticipante? responsavel2 = null)
    {
        var inscricao = new InscricaoInfantil(
            Pessoa(nome, sexo, idade, null), Evento, responsavel, responsavel2, DateTime.Now, true);
        inscricao.TornarPendente();
        inscricao.Aceitar();
        return inscricao;
    }

    private Pessoa Pessoa(string nome, EnumSexo? sexo, int idade, string? cidade) =>
        new(new CPF("05506427654"), new String200(nome), new EMail("a@exemplo.com"), new Telefone("37991925134"))
        {
            Sexo = sexo,
            DataNascimento = new DataAniversario(Evento.PeriodoRealizacaoEvento.DataInicial.AddYears(-idade).AddDays(-1)),
            Cidade = cidade == null ? null : new String300(cidade)
        };
}

internal static class QuartoExtensoes
{
    public static string[] Nomes(this Quarto quarto) =>
        [.. quarto.Inscritos.Select(x => x.Inscricao.Pessoa.Nome.Valor).Order()];
}
