namespace EventoWeb.Secretaria.Negocio.Repositorios;

public interface IEventosDependencias
{
    /// <summary>Quantidade de inscrições cadastradas no evento.</summary>
    long ContarInscricoes(int idEvento);

    /// <summary>
    /// Remove todos os dados vinculados ao evento (exceto inscrições), na ordem exigida
    /// pelas chaves estrangeiras. Deve ser chamado antes da exclusão do próprio evento.
    /// </summary>
    void ExcluirDadosVinculados(int idEvento);
}
