using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

public class AppEventoInclusao(IContexto contexto, IEventos eventos) : AppEventoBase(contexto, eventos)
{
    public DTOEvento Incluir(DTOEvento dto)
    {
        DTOEvento? resultado = null;

        ExecutarSeguramente(() =>
        {
            var evento = dto.CriarEvento();
            Eventos.Incluir(evento);

            resultado = evento.Converter();
        });

        return resultado!;
    }
}
