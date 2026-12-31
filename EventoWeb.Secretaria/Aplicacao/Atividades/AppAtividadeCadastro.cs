using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Atividades;

/// <summary>Cadastro das atividades do evento e das divisões de cada uma.</summary>
public class AppAtividadeCadastro(
    IContexto contexto, IEventos eventos, IAtividades atividades, IInscricoes inscricoes)
    : AppEventoBase(contexto, eventos)
{
    public IList<DTOAtividade> Listar(int idEvento)
    {
        IList<DTOAtividade> lista = [];
        ExecutarSeguramente(() =>
        {
            // Na sessão, as inscrições não são buscadas uma a uma ao contar as pessoas das divisões.
            atividades.PrecarregarPessoas(idEvento);
            inscricoes.ListarPorSituacao(idEvento, EnumSituacaoInscricao.Aceita);

            lista = [.. atividades.ListarPorEvento(idEvento).Select(x => x.Converter())];
        });
        return lista;
    }

    public DTOAtividade Incluir(int idEvento, DTOAtividadeCadastro dto) => Gravar(() =>
    {
        var atividade = new Atividade(ObterOuExcecao(idEvento), Nome(dto), dto.TipoInscricao, [.. dto.TiposParticipante]);
        atividades.Incluir(atividade);
        return atividade;
    });

    public DTOAtividade Alterar(int id, DTOAtividadeCadastro dto) => Gravar(() =>
    {
        var atividade = ObterAtividade(id);
        atividade.Nome = Nome(dto);
        atividade.AlterarPublico(dto.TipoInscricao, [.. dto.TiposParticipante]);
        atividades.Atualizar(atividade);
        return atividade;
    });

    public void Excluir(int id) => ExecutarSeguramente(() => atividades.Excluir(ObterAtividade(id)));

    public DTOAtividade IncluirDivisao(int idAtividade, DTODivisaoCadastro dto) => Gravar(() =>
    {
        var atividade = ObterAtividade(idAtividade);
        var divisao = new DivisaoAtividade(atividade, Nome(dto));
        Preencher(divisao, dto);
        atividade.AdicionarDivisao(divisao);
        atividades.Atualizar(atividade);
        return atividade;
    });

    public DTOAtividade AlterarDivisao(int idAtividade, int idDivisao, DTODivisaoCadastro dto) => Gravar(() =>
    {
        var atividade = ObterAtividade(idAtividade);
        var divisao = atividade.ObterDivisao(idDivisao);
        divisao.Nome = Nome(dto);
        Preencher(divisao, dto);
        atividades.Atualizar(atividade);
        return atividade;
    });

    /// <summary>Quem estava na divisão volta a ficar sem divisão.</summary>
    public DTOAtividade ExcluirDivisao(int idAtividade, int idDivisao) => Gravar(() =>
    {
        var atividade = ObterAtividade(idAtividade);
        atividade.RemoverDivisao(atividade.ObterDivisao(idDivisao));
        atividades.Atualizar(atividade);
        return atividade;
    });

    private DTOAtividade Gravar(Func<Atividade> acao)
    {
        Atividade? atividade = null;
        ExecutarSeguramente(() => atividade = acao());
        // As novas divisões só recebem o id quando a transação é gravada.
        return atividade!.Converter();
    }

    private static void Preencher(DivisaoAtividade divisao, DTODivisaoCadastro dto)
    {
        divisao.FaixaEtaria = (dto.IdadeMinima, dto.IdadeMaxima) switch
        {
            (null, null) => null,
            (null, _) or (_, null) => throw new Exception("Informe as duas idades da faixa etária, ou deixe as duas vazias."),
            ( <= 0, _) or (_, <= 0) => throw new Exception("As idades da faixa etária devem ser maiores que zero."),
            var (minima, maxima) when minima > maxima =>
                throw new Exception("A idade mínima não pode ser maior que a idade máxima."),
            var (minima, maxima) => new IntervaloInteiroPositivo(minima.Value, maxima.Value)
        };
        divisao.DefinirVagas(dto.Vagas, dto.NumeroPar);
    }

    private static String200 Nome(DTOAtividadeCadastro dto) =>
        new(NomeValido(dto.Nome, "o nome da atividade"));

    private static string Nome(DTODivisaoCadastro dto) => NomeValido(dto.Nome, "o nome da divisão");

    private static string NomeValido(string? nome, string descricao)
    {
        var valor = Validacao.Obrigatorio(nome, descricao);
        return valor.Length <= 200 ? valor : throw new Exception("O nome não pode ter mais de 200 caracteres.");
    }

    private Atividade ObterAtividade(int id) =>
        atividades.Obter(id) ?? throw new Exception("Esta atividade não existe mais. Atualize a tela.");
}
