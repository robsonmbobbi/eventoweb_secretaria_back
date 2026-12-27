using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Secretaria.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Notificacoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eventoweb_secretaria_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MensagensNotificacaoController(AppMensagemNotificacaoGestao appGestao) : ControllerBase
    {
        // GET api/mensagensnotificacao/consultar/5?situacao=2&meio=1&tipo=4&dataInicial=2026-12-01&dataFinal=2026-12-26&destinatario=ana&pagina=1&tamanhoPagina=50
        [HttpGet("consultar/{idEvento}")]
        [Authorize("Bearer")]
        public DTOConsultaMensagensNotificacao Consultar(
            int idEvento,
            [FromQuery] EnumSituacaoEnvioNotificacao? situacao,
            [FromQuery] EnumMeioNotificacao? meio,
            [FromQuery] EnumTipoNotificacao? tipo,
            [FromQuery] DateTime? dataInicial,
            [FromQuery] DateTime? dataFinal,
            [FromQuery] string? destinatario,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = AppMensagemNotificacaoGestao.TamanhoPaginaPadrao)
        {
            var filtro = new FiltroMensagensNotificacao
            {
                Situacao = situacao,
                Meio = meio,
                Tipo = tipo,
                DataInicial = dataInicial,
                DataFinal = dataFinal,
                Destinatario = destinatario
            };
            return appGestao.Consultar(idEvento, filtro, pagina, tamanhoPagina);
        }

        [HttpGet("obter/{id}")]
        [Authorize("Bearer")]
        public DTOMensagemNotificacaoDetalhe Obter(int id) => appGestao.Obter(id);
    }
}
