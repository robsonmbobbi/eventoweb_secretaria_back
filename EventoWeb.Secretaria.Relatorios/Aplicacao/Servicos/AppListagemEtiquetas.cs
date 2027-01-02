using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;

namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;

/// <summary>Lista as inscrições aceitas do evento para a escolha de quais etiquetas imprimir.</summary>
public class AppListagemEtiquetas(InscricoesEtiquetas inscricoes)
{
    public IList<DTOInscritoEtiqueta> Listar(int idEvento)
    {
        var aceitas = inscricoes.ListarAceitas(idEvento);

        return [.. aceitas.Zip(inscricoes.Detalhar(idEvento, aceitas), (inscricao, dados) => new DTOInscritoEtiqueta
        {
            Id = inscricao.Id,
            Nome = dados.Nome,
            NomeCracha = inscricao.NomeCracha?.Valor,
            Idade = inscricao.Pessoa.DataNascimento?.CalcularIdadeEmAnos(
                inscricao.Evento.PeriodoRealizacaoEvento.DataInicial),
            Tipo = inscricao is InscricaoInfantil ? EnumTipoInscricao.Infantil : EnumTipoInscricao.Adulto,
            TipoParticipante = (inscricao as InscricaoParticipante)?.Tipo,
            Cidade = dados.Cidade,
            UF = dados.UF,
            Quarto = dados.Quarto,
            Atividades = dados.Atividades
        })];
    }
}
