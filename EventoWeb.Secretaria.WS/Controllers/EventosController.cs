using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Eventos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eventoweb_secretaria_back.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class EventosController(
        AppEventoListagem appListagem,
        AppEventoObtencao appObtencao,
        AppEventoInclusao appInclusao,
        AppEventoAlteracao appAlteracao,
        AppEventoExclusao appExclusao,
        AppEventoCopia appCopia) : ControllerBase
    {
        // GET api/eventos/obter-todos
        [HttpGet("obter-todos")]
        [Authorize("Bearer")]
        public ActionResult<IEnumerable<DTOEvento>> Get()
        {
            return Ok(appListagem.Listar(EnumFiltroListagemEventos.Todos));
        }

        // GET api/eventos/obter-id/5
        [HttpGet("obter-id/{id}")]
        [Authorize("Bearer")]
        public ActionResult<DTOEvento> Get(int id)
        {
            var evento = appObtencao.Obter(id);
            return evento == null ? NotFound() : Ok(evento);
        }

        // POST api/eventos/incluir
        [HttpPost("incluir")]
        [Authorize("Bearer")]
        public DTOEvento Post([FromBody] DTOEvento eventoDTO)
        {
            return appInclusao.Incluir(eventoDTO);
        }

        // POST api/eventos/copiar/5
        [HttpPost("copiar/{idOrigem}")]
        [Authorize("Bearer")]
        public DTOEvento Copiar(int idOrigem, [FromBody] DTOEvento eventoDTO)
        {
            return appCopia.Copiar(idOrigem, eventoDTO);
        }

        // PUT api/eventos/atualizar/5
        [HttpPut("atualizar/{id}")]
        [Authorize("Bearer")]
        public DTOEvento Put(int id, [FromBody] DTOEvento eventoDTO)
        {
            return appAlteracao.Alterar(id, eventoDTO);
        }

        // DELETE api/eventos/excluir/5
        [HttpDelete("excluir/{id}")]
        [Authorize("Bearer")]
        public void Delete(int id)
        {
            appExclusao.Excluir(id);
        }
    }
}
