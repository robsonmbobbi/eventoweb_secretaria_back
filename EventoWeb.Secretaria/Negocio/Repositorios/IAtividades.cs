using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Negocio.Repositorios;

public interface IAtividades : IPersistencia<Atividade>
{
    IList<Atividade> ListarPorEvento(int idEvento);

    /// <summary>Traz de uma vez, para a sessão, as pessoas com inscrição aceita no evento.</summary>
    void PrecarregarPessoas(int idEvento);

    IList<DivisaoAtividadeParticipante> ObterDivisaoParticipante(int idInscricao);
}
