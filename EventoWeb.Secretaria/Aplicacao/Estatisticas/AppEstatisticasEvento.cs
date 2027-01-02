using System.Globalization;
using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Estatisticas;

/// <summary>Totais das inscrições do evento.</summary>
public class AppEstatisticasEvento(
    IContexto contexto,
    IInscricoes inscricoes,
    IAtividades atividades) : AppBase(contexto)
{
    private static readonly StringComparer ORDEM =
        StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true);

    public DTOResumoEvento ObterResumo(int idEvento)
    {
        DTOResumoEvento? resultado = null;
        ExecutarSeguramente(() =>
        {
            var aceitas = inscricoes.ListarPorSituacao(idEvento, EnumSituacaoInscricao.Aceita);
            resultado = new DTOResumoEvento
            {
                Aceitas = aceitas.Count,
                Pendentes = inscricoes.ListarPorSituacao(idEvento, EnumSituacaoInscricao.Pendente).Count,
                Dormem = aceitas.Count(x => x.DormeEvento),
                Criancas = aceitas.Count(x => x is InscricaoInfantil)
            };
        });
        return resultado!;
    }

    public DTOEstatisticasEvento Obter(int idEvento)
    {
        DTOEstatisticasEvento? resultado = null;
        ExecutarSeguramente(() =>
        {
            atividades.PrecarregarPessoas(idEvento);
            var aceitas = inscricoes.ListarPorSituacao(idEvento, EnumSituacaoInscricao.Aceita);

            resultado = new DTOEstatisticasEvento
            {
                Inscricoes = Contar(aceitas),
                Dormem = Contar(aceitas, x => x.DormeEvento),
                NaoDormem = Contar(aceitas, x => !x.DormeEvento),
                Tipos = GerarTipos(aceitas),
                Sexo = GerarSexo(aceitas),
                Vegetarianos = Contar(aceitas, x => x.Pessoa.EhVegetariano),
                Diabeticos = Contar(aceitas, x => x.Pessoa.EhDiabetico),
                UsamAdocante = Contar(aceitas, x => x.Pessoa.UsaAdocanteDiariamente),
                Alergias = GerarAlergias(aceitas),
                Evangelizacao = GerarEvangelizacao([.. aceitas.Where(x => x is InscricaoInfantil)]),
                Cidades = GerarCidades(aceitas)
            };
        });
        return resultado!;
    }

    private static DTOContagem Contar(IEnumerable<Inscricao> lista, Func<Inscricao, bool>? filtro = null)
    {
        var filtradas = lista.Where(filtro ?? (_ => true)).ToList();
        return new DTOContagem
        {
            Total = filtradas.Count,
            Presentes = filtradas.Count(x => x.ConfirmadoNoEvento)
        };
    }

    private static DTOEstatisticaTipo GerarTipos(IList<Inscricao> aceitas)
    {
        var adultos = aceitas.OfType<InscricaoParticipante>().ToList();
        DTOContagem DoTipo(EnumTipoParticipante? tipo) => Contar(adultos.Where(x => x.Tipo == tipo));

        return new DTOEstatisticaTipo
        {
            Participantes = DoTipo(EnumTipoParticipante.Participante),
            ParticipantesTrabalhadores = DoTipo(EnumTipoParticipante.ParticipanteTrabalhador),
            Trabalhadores = DoTipo(EnumTipoParticipante.Trabalhador),
            NaoInformado = DoTipo(null),
            Criancas = Contar(aceitas, x => x is InscricaoInfantil)
        };
    }

    private static DTOEstatisticaSexo GerarSexo(IList<Inscricao> lista) => new()
    {
        Feminino = Contar(lista, x => x.Pessoa.Sexo == EnumSexo.Feminino),
        Masculino = Contar(lista, x => x.Pessoa.Sexo == EnumSexo.Masculino),
        NaoInformado = Contar(lista, x => x.Pessoa.Sexo == null)
    };

    private static DTOEstatisticaEvangelizacao GerarEvangelizacao(IList<Inscricao> criancas)
    {
        var idades = criancas.Select(x => (Inscricao: x, Idade: CalcularIdade(x))).ToList();
        DTOContagem DaIdade(Func<int?, bool> filtro) =>
            Contar(idades.Where(x => filtro(x.Idade)).Select(x => x.Inscricao));

        return new DTOEstatisticaEvangelizacao
        {
            Criancas = Contar(criancas),
            Sexo = GerarSexo(criancas),
            De0a3Anos = DaIdade(x => x <= 3),
            De4a6Anos = DaIdade(x => x is >= 4 and <= 6),
            De7a9Anos = DaIdade(x => x is >= 7 and <= 9),
            De10AnosOuMais = DaIdade(x => x >= 10),
            IdadeNaoInformada = DaIdade(x => x == null)
        };
    }

    private static int? CalcularIdade(Inscricao inscricao)
    {
        var nascimento = inscricao.Pessoa.DataNascimento;
        if (nascimento == null)
            return null;

        // O período do evento pode ter sido antecipado para antes do nascimento.
        var inicio = inscricao.Evento.PeriodoRealizacaoEvento.DataInicial;
        return nascimento.Data > inicio ? 0 : nascimento.CalcularIdadeEmAnos(inicio);
    }

    private static List<string> GerarAlergias(IList<Inscricao> aceitas) =>
        [.. aceitas
            .Select(x => x.Pessoa.AlergiaAlimentos?.Valor?.Trim())
            .OfType<string>()
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(ORDEM)];

    private static List<DTOEstatisticaCidade> GerarCidades(IList<Inscricao> aceitas) =>
        [.. aceitas
            .Select(x => (Inscricao: x, Cidade: x.Pessoa.Cidade?.Valor?.Trim(), UF: x.Pessoa.UF?.Sigla))
            .GroupBy(x => string.IsNullOrEmpty(x.Cidade)
                ? (Cidade: null, UF: null)
                : (Cidade: x.Cidade.ToUpperInvariant(), x.UF))
            .Select(g =>
            {
                var contagem = Contar(g.Select(x => x.Inscricao));
                return new DTOEstatisticaCidade
                {
                    // A grafia mais usada entre as que só diferem em maiúsculas.
                    Cidade = g.Key.Cidade == null
                        ? null
                        : g.GroupBy(x => x.Cidade).OrderByDescending(x => x.Count()).First().Key,
                    UF = g.Key.UF,
                    Total = contagem.Total,
                    Presentes = contagem.Presentes
                };
            })
            .OrderBy(x => x.Cidade == null)
            .ThenByDescending(x => x.Total)
            .ThenBy(x => x.Cidade, ORDEM)];
}
