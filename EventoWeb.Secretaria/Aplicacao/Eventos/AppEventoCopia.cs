using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Servicos.Eventos;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

/// <summary>
/// Cria um evento a partir de outro: nome, períodos e logotipo vêm do DTO; a configuração
/// (formas de pagamento, contas bancárias, integração financeira e modelos de mensagem) vem do evento de origem.
/// </summary>
public class AppEventoCopia(IContexto contexto, IEventos eventos, SrvCopiaEvento srvCopia)
    : AppEventoBase(contexto, eventos)
{
    public DTOEvento Copiar(int idEventoOrigem, DTOEvento dto)
    {
        DTOEvento? resultado = null;

        ExecutarSeguramente(() =>
        {
            var origem = ObterOuExcecao(idEventoOrigem);

            var novo = dto.CriarEvento();
            Eventos.Incluir(novo);

            srvCopia.Copiar(origem, novo);

            resultado = novo.Converter();
        });

        return resultado!;
    }
}
