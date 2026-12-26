using EventoWeb.Secretaria.Aplicacao.IntegracoesFinanceiras;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class IntegracoesFinanceirasController(AppIntegradorFinanceiroCadastro appCadastro) : ControllerBase
{
    [HttpGet("listar/{idEvento}")]
    [Authorize("Bearer")]
    public IList<DTOIntegradorFinanceiro> Listar(int idEvento) => appCadastro.Listar(idEvento);

    [HttpPost("incluir/{idEvento}")]
    [Authorize("Bearer")]
    public DTOIntegradorFinanceiro Incluir(int idEvento, [FromBody] DTOIntegradorFinanceiroCadastro dto) => appCadastro.Incluir(idEvento, dto);

    [HttpPut("alterar/{id}")]
    [Authorize("Bearer")]
    public DTOIntegradorFinanceiro Alterar(int id, [FromBody] DTOIntegradorFinanceiroCadastro dto) => appCadastro.Alterar(id, dto);

    [HttpPut("trocar-token/{id}")]
    [Authorize("Bearer")]
    public void TrocarToken(int id, [FromBody] DTOTrocaToken dto) => appCadastro.TrocarToken(id, dto);

    [HttpPut("vincular/{id}/forma/{idFormaPagamento}")]
    [Authorize("Bearer")]
    public void Vincular(int id, int idFormaPagamento) => appCadastro.VincularForma(id, idFormaPagamento);

    [HttpDelete("desvincular/{id}/forma/{idFormaPagamento}")]
    [Authorize("Bearer")]
    public void Desvincular(int id, int idFormaPagamento) => appCadastro.DesvincularForma(id, idFormaPagamento);

    [HttpDelete("excluir/{id}")]
    [Authorize("Bearer")]
    public void Excluir(int id) => appCadastro.Excluir(id);
}
