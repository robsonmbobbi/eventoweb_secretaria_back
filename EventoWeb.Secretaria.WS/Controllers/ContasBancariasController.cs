using EventoWeb.Secretaria.Aplicacao.ContasBancarias;
using EventoWeb.Secretaria.Aplicacao.Movimentacoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class ContasBancariasController(
    AppContaBancariaListagem appListagem,
    AppContaBancariaCadastro appCadastro,
    AppMovimentacao appMovimentacao) : ControllerBase
{
    // GET api/contasbancarias/listar/5
    [HttpGet("listar/{idEvento}")]
    [Authorize("Bearer")]
    public IList<DTOContaBancaria> Listar(int idEvento) => appListagem.Listar(idEvento);

    // POST api/contasbancarias/incluir/5
    [HttpPost("incluir/{idEvento}")]
    [Authorize("Bearer")]
    public DTOContaBancaria Incluir(int idEvento, [FromBody] DTOContaBancariaCadastro dto) => appCadastro.Incluir(idEvento, dto);

    // PUT api/contasbancarias/alterar/5
    [HttpPut("alterar/{id}")]
    [Authorize("Bearer")]
    public DTOContaBancaria Alterar(int id, [FromBody] DTOContaBancariaCadastro dto) => appCadastro.Alterar(id, dto);

    // DELETE api/contasbancarias/excluir/5
    [HttpDelete("excluir/{id}")]
    [Authorize("Bearer")]
    public void Excluir(int id) => appCadastro.Excluir(id);

    // GET api/contasbancarias/extrato/5?inicio=2026-12-01&fim=2026-12-31
    [HttpGet("extrato/{id}")]
    [Authorize("Bearer")]
    public DTOExtrato Extrato(int id, [FromQuery] DateTime? inicio, [FromQuery] DateTime? fim) =>
        appMovimentacao.Extrato(id, inicio, fim);

    // POST api/contasbancarias/lancamentos/incluir
    [HttpPost("lancamentos/incluir")]
    [Authorize("Bearer")]
    public DTOLancamento IncluirLancamento([FromBody] DTOLancamentoAvulso dto) => appMovimentacao.IncluirAvulso(dto);

    // DELETE api/contasbancarias/lancamentos/excluir/5
    [HttpDelete("lancamentos/excluir/{idTransacao}")]
    [Authorize("Bearer")]
    public void ExcluirLancamento(int idTransacao) => appMovimentacao.ExcluirAvulso(idTransacao);
}
