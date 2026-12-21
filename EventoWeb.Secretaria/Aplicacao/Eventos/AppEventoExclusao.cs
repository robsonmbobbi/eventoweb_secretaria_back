using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

public class AppEventoExclusao(IContexto contexto, IEventos eventos, IEventosDependencias dependencias)
    : AppEventoBase(contexto, eventos)
{
    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(id);

            var vinculos = dependencias.ListarDependencias(id);
            if (vinculos.Count > 0)
                throw new Exception(
                    "Este evento não pode ser excluído porque já tem dados cadastrados: " +
                    string.Join(", ", vinculos.Select(v => $"{v.Quantidade} {v.Descricao}")) + ".");

            Eventos.Excluir(evento);
        });
    }
}
