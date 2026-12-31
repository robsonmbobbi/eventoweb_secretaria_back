using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Servicos.Atividades;

namespace EventoWeb.Secretaria.Aplicacao.Atividades;

/// <summary>
/// Divisão das inscrições pelas divisões de uma atividade, automática e manual.
/// Toda operação devolve a divisão completa e atualizada.
/// </summary>
public class AppDivisaoAtividades(IContexto contexto, IAtividades atividades, IInscricoes inscricoes) : AppBase(contexto)
{
    public DTODivisaoAtividade Obter(int idAtividade) => Executar(idAtividade, (_, _) => { });

    public DTODivisaoAtividade Dividir(int idAtividade) => Executar(idAtividade, (atividade, aceitas) =>
        new DivisaoAutomaticaAtividades(atividade).Dividir(aceitas));

    /// <summary>Os coordenadores continuam nas divisões.</summary>
    public DTODivisaoAtividade Limpar(int idAtividade) => Executar(idAtividade, (atividade, _) =>
    {
        foreach (var divisao in atividade.Divisoes)
            divisao.RemoverTodosParticipantesNaoCoordenadores();
    });

    public DTODivisaoAtividade Incluir(int idAtividade, DTOAlocacaoAtividade dto) => Executar(idAtividade, (atividade, _) =>
        new DivisaoManualAtividade(atividade).Incluir(
            atividade.ObterDivisao(dto.IdDivisao), ObterInscricao(atividade, dto.IdInscricao)));

    public DTODivisaoAtividade Mover(int idAtividade, DTOMovimentacaoAtividade dto) => Executar(idAtividade, (atividade, _) =>
        new DivisaoManualAtividade(atividade).Mover(
            atividade.ObterDivisao(dto.IdDivisaoOrigem),
            atividade.ObterDivisao(dto.IdDivisaoDestino),
            ObterInscricao(atividade, dto.IdInscricao)));

    public DTODivisaoAtividade Remover(int idAtividade, DTOAlocacaoAtividade dto) => Executar(idAtividade, (atividade, _) =>
        new DivisaoManualAtividade(atividade).Remover(
            atividade.ObterDivisao(dto.IdDivisao), ObterInscricao(atividade, dto.IdInscricao)));

    public DTODivisaoAtividade DefinirCoordenador(int idAtividade, DTOCoordenadorAtividade dto) =>
        Executar(idAtividade, (atividade, _) =>
            new DivisaoManualAtividade(atividade).DefinirCoordenador(
                atividade.ObterDivisao(dto.IdDivisao), ObterInscricao(atividade, dto.IdInscricao), dto.EhCoordenador));

    private DTODivisaoAtividade Executar(int idAtividade, Action<Atividade, IList<Inscricao>> acao)
    {
        DTODivisaoAtividade? resultado = null;
        ExecutarSeguramente(() =>
        {
            var atividade = atividades.Obter(idAtividade) ??
                throw new Exception("Esta atividade não existe mais. Atualize a tela.");

            // Antes de tocar nas divisões, para as inscrições não serem buscadas uma a uma.
            atividades.PrecarregarPessoas(atividade.Evento.Id);
            var aceitas = inscricoes.ListarPorSituacao(atividade.Evento.Id, EnumSituacaoInscricao.Aceita);

            acao(atividade, aceitas);
            atividades.Atualizar(atividade);

            var comDivisao = atividade.Divisoes.SelectMany(x => x.Participantes).Select(x => x.Inscricao.Id).ToHashSet();
            var livres = aceitas
                .Where(x => !comDivisao.Contains(x.Id))
                .Select(x => x.ConverterParaAtividade(atividade))
                .OrdenarPorNome();

            resultado = new DTODivisaoAtividade
            {
                Divisoes = [.. atividade.Divisoes.Select(x => x.ConverterComPessoas())],
                SemDivisao = [.. livres.Where(x => x.PodeParticipar)],
                Coordenaveis = [.. livres.Where(x => x.Tipo == EnumTipoInscricao.Adulto)]
            };
        });
        return resultado!;
    }

    private Inscricao ObterInscricao(Atividade atividade, int id)
    {
        var inscricao = inscricoes.Obter(id);
        return inscricao != null && inscricao.Evento.Id == atividade.Evento.Id
            ? inscricao
            : throw new Exception("Inscrição não encontrada neste evento. Atualize a tela.");
    }
}
