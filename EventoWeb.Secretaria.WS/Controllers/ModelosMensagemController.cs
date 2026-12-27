using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Secretaria.Aplicacao.Notificacoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eventoweb_secretaria_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelosMensagemController(AppModeloMensagemCadastro appCadastro) : ControllerBase
    {
        // GET api/modelosmensagem/listar/5
        [HttpGet("listar/{idEvento}")]
        [Authorize("Bearer")]
        public IList<DTOModeloMensagem> Listar(int idEvento) => appCadastro.Listar(idEvento);

        [HttpGet("obter/{id}")]
        [Authorize("Bearer")]
        public DTOModeloMensagem Obter(int id) => appCadastro.Obter(id);

        // GET api/modelosmensagem/variaveis?tipo=1&meio=0
        [HttpGet("variaveis")]
        [Authorize("Bearer")]
        public IList<DTOVariavelNotificacao> ListarVariaveis([FromQuery] EnumTipoNotificacao tipo, [FromQuery] EnumMeioNotificacao meio) =>
            AppModeloMensagemCadastro.ListarVariaveis(tipo, meio);

        // O conteúdo do modelo não pode ser alterado depois de incluído: os anexos vão junto,
        // em base64 (até 5 MB cada, validado na aplicação).
        [HttpPost("incluir-email/{idEvento}")]
        [Authorize("Bearer")]
        [RequestSizeLimit(64 * 1024 * 1024)]
        public DTOModeloMensagem IncluirEmail(int idEvento, [FromBody] DTOModeloEmailCadastro dto) => appCadastro.IncluirEmail(idEvento, dto);

        [HttpPost("incluir-whatsapp/{idEvento}")]
        [Authorize("Bearer")]
        [RequestSizeLimit(8 * 1024 * 1024)]
        public DTOModeloMensagem IncluirWhatsapp(int idEvento, [FromBody] DTOModeloWhatsappCadastro dto) => appCadastro.IncluirWhatsapp(idEvento, dto);

        // PUT api/modelosmensagem/ativo/5?ativo=false
        [HttpPut("ativo/{id}")]
        [Authorize("Bearer")]
        public DTOModeloMensagem DefinirAtivo(int id, [FromQuery] bool ativo) => appCadastro.DefinirAtivo(id, ativo);

        [HttpDelete("excluir/{id}")]
        [Authorize("Bearer")]
        public void Excluir(int id) => appCadastro.Excluir(id);
    }
}
