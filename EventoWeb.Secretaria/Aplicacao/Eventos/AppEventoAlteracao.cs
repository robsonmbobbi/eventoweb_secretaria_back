using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

public class AppEventoAlteracao(IContexto contexto, IEventos eventos) : AppEventoBase(contexto, eventos)
{
    public DTOEvento Alterar(int id, DTOEvento dto)
    {
        DTOEvento? resultado = null;

        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(id);
            dto.AtualizarEvento(evento);
            Eventos.Atualizar(evento);

            resultado = evento.Converter();
        });

        return resultado!;
    }
}
