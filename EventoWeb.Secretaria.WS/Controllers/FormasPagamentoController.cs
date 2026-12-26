using EventoWeb.Comum.Aplicacao.FormasPagamento;
using EventoWeb.Secretaria.Aplicacao.FormasPagamento;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eventoweb_secretaria_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormasPagamentoController(
        AppFormasPagamentoListagem appListagem,
        AppFormaPagamentoCadastro appCadastro) : ControllerBase
    {
        // GET api/formaspagamento/listar/5 (formas para o pedido)
        [HttpGet("listar/{idEvento}")]
        [Authorize("Bearer")]
        public IEnumerable<DTOFormaPagamento> Listar(int idEvento)
        {
            return appListagem.ListarTodas(idEvento);
        }

        // GET api/formaspagamento/listar-detalhado/5 (cadastro)
        [HttpGet("listar-detalhado/{idEvento}")]
        [Authorize("Bearer")]
        public IList<DTOFormaPagamentoDetalhe> ListarDetalhado(int idEvento) => appCadastro.Listar(idEvento);

        [HttpPost("incluir/{idEvento}")]
        [Authorize("Bearer")]
        public DTOFormaPagamentoDetalhe Incluir(int idEvento, [FromBody] DTOFormaPagamentoCadastro dto) => appCadastro.Incluir(idEvento, dto);

        [HttpPut("alterar/{id}")]
        [Authorize("Bearer")]
        public DTOFormaPagamentoDetalhe Alterar(int id, [FromBody] DTOFormaPagamentoCadastro dto) => appCadastro.Alterar(id, dto);

        [HttpDelete("excluir/{id}")]
        [Authorize("Bearer")]
        public void Excluir(int id) => appCadastro.Excluir(id);
    }
}
