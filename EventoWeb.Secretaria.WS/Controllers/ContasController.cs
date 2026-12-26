using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Secretaria.Aplicacao.Contas;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class ContasController(
    AppContaLiquidacao appLiquidacao,
    AppContaConsulta appConsulta,
    AppContaCadastro appCadastro,
    AppFinanceiroResumo appResumo) : ControllerBase
{
    // GET api/contas/resumo/5 — visão geral do financeiro
    [HttpGet("resumo/{idEvento}")]
    [Authorize("Bearer")]
    public DTOResumoFinanceiro Resumo(int idEvento) => appResumo.Obter(idEvento);

    // GET api/contas/listar/5?tipo=0&situacao=1&vencimentoInicio=...&vencimentoFim=...&busca=...
    [HttpGet("listar/{idEvento}")]
    [Authorize("Bearer")]
    public DTOListagemContas Listar(int idEvento,
        [FromQuery] EnumTipoTransacao? tipo,
        [FromQuery] EnumFiltroSituacaoConta situacao = EnumFiltroSituacaoConta.Todas,
        [FromQuery] DateTime? vencimentoInicio = null,
        [FromQuery] DateTime? vencimentoFim = null,
        [FromQuery] string? busca = null) =>
        appConsulta.Listar(idEvento, new DTOFiltroContas
        {
            Tipo = tipo,
            Situacao = situacao,
            VencimentoInicio = vencimentoInicio,
            VencimentoFim = vencimentoFim,
            Busca = busca
        });

    [HttpGet("obter/{id}")]
    [Authorize("Bearer")]
    public ActionResult<DTOContaDetalhe> Obter(int id)
    {
        var conta = appConsulta.Obter(id);
        return conta == null ? NotFound() : Ok(conta);
    }

    [HttpPost("incluir/{idEvento}")]
    [Authorize("Bearer")]
    public DTOContaResumo Incluir(int idEvento, [FromBody] DTOContaCadastro dto) => appCadastro.Incluir(idEvento, dto);

    [HttpPut("alterar/{id}")]
    [Authorize("Bearer")]
    public DTOContaResumo Alterar(int id, [FromBody] DTOContaCadastro dto) => appCadastro.Alterar(id, dto);

    [HttpPost("liquidar")]
    [Authorize("Bearer")]
    public void Liquidar([FromBody] DTOLiquidacaoConta dto) => appLiquidacao.Liquidar(dto);

    [HttpPut("reabrir/{id}")]
    [Authorize("Bearer")]
    public void Reabrir(int id) => appCadastro.Reabrir(id);

    [HttpDelete("excluir/{id}")]
    [Authorize("Bearer")]
    public void Excluir(int id) => appCadastro.Excluir(id);

    // GET api/contas/pessoas?texto=jos
    [HttpGet("pessoas")]
    [Authorize("Bearer")]
    public IList<DTOPessoaResumo> PesquisarPessoas([FromQuery] string? texto) => appCadastro.PesquisarPessoas(texto ?? "");

    [HttpPost("pessoas/incluir")]
    [Authorize("Bearer")]
    public DTOPessoaResumo IncluirPessoa([FromBody] DTOPessoaNova dto) => appCadastro.IncluirPessoa(dto);
}
