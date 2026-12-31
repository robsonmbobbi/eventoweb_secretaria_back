using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Testes.Quartos;

namespace EventoWeb.Secretaria.Testes.Atividades;

/// <summary>Uma atividade e inscrições aceitas do mesmo evento, para os testes da divisão.</summary>
internal class CenarioAtividade
{
    private readonly CenarioQuartos m_Inscricoes = new();

    public CenarioAtividade(
        EnumTipoInscricao tipo = EnumTipoInscricao.Adulto, params EnumTipoParticipante[] tipos)
    {
        Atividade = new Atividade(m_Inscricoes.Evento, new String200("Salas de estudo"), tipo,
            tipos.Length > 0 ? tipos : [EnumTipoParticipante.Participante, EnumTipoParticipante.ParticipanteTrabalhador]);
    }

    public Atividade Atividade { get; }

    /// <summary>Cria uma divisão, já com coordenador se não for pedido o contrário.</summary>
    public DivisaoAtividade Divisao(
        string nome, int? vagas = null, bool par = false, (int Min, int Max)? faixa = null, bool coordenada = true)
    {
        var divisao = new DivisaoAtividade(Atividade, nome);
        divisao.DefinirVagas(vagas, par);
        if (faixa != null)
            divisao.FaixaEtaria = new IntervaloInteiroPositivo(faixa.Value.Min, faixa.Value.Max);
        if (coordenada)
            divisao.AdicionarCoordenador(Adulto($"Coordenador {nome}", tipo: EnumTipoParticipante.Trabalhador));

        Atividade.AdicionarDivisao(divisao);
        return divisao;
    }

    public InscricaoParticipante Adulto(
        string nome, int idade = 30, EnumTipoParticipante tipo = EnumTipoParticipante.Participante, string? cidade = null)
    {
        var inscricao = m_Inscricoes.Adulto(nome, idade: idade, cidade: cidade);
        inscricao.Tipo = tipo;
        return inscricao;
    }

    public InscricaoInfantil Crianca(string nome, int idade = 6) =>
        m_Inscricoes.Crianca(nome, Adulto($"Responsável de {nome}"), idade);

    public InscricaoParticipante Pendente(string nome) =>
        new(m_Inscricoes.Evento, Adulto(nome).Pessoa, DateTime.Now) { Tipo = EnumTipoParticipante.Participante };
}

internal static class DivisaoAtividadeExtensoes
{
    /// <summary>Nomes dos participantes, sem os coordenadores.</summary>
    public static string[] Nomes(this DivisaoAtividade divisao) =>
        [.. divisao.ParticipantesNaoCoordenadores.Select(x => x.Inscricao.Pessoa.Nome.Valor).Order()];
}
