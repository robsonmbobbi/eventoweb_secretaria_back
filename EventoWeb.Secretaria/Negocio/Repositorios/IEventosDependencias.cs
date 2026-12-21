namespace EventoWeb.Secretaria.Negocio.Repositorios;

/// <summary>Quantidade de registros de um tipo vinculados a um evento (ex.: 128 inscrições).</summary>
public record DependenciaEvento(string Descricao, long Quantidade);

public interface IEventosDependencias
{
    /// <summary>Lista apenas os tipos de registro que têm ao menos um vínculo com o evento.</summary>
    IList<DependenciaEvento> ListarDependencias(int idEvento);
}
