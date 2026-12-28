using EventoWeb.Secretaria.Aplicacao.Quartos;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class QuartosController(
    AppQuartoCadastro appCadastro,
    AppDivisaoQuartos appDivisao,
    AppRelatorioQuartos appRelatorio) : ControllerBase
{
    // GET api/quartos/listar/5
    [HttpGet("listar/{idEvento}")]
    [Authorize("Bearer")]
    public IList<DTOQuarto> Listar(int idEvento) => appCadastro.Listar(idEvento);

    // POST api/quartos/incluir/5
    [HttpPost("incluir/{idEvento}")]
    [Authorize("Bearer")]
    public DTOQuarto Incluir(int idEvento, [FromBody] DTOQuartoCadastro dto) => appCadastro.Incluir(idEvento, dto);

    // PUT api/quartos/alterar/5
    [HttpPut("alterar/{id}")]
    [Authorize("Bearer")]
    public DTOQuarto Alterar(int id, [FromBody] DTOQuartoCadastro dto) => appCadastro.Alterar(id, dto);

    // DELETE api/quartos/excluir/5
    [HttpDelete("excluir/{id}")]
    [Authorize("Bearer")]
    public void Excluir(int id) => appCadastro.Excluir(id);

    // GET api/quartos/divisao/5
    [HttpGet("divisao/{idEvento}")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos ObterDivisao(int idEvento) => appDivisao.Obter(idEvento);

    // DELETE api/quartos/divisao/5
    [HttpDelete("divisao/{idEvento}")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos LimparDivisao(int idEvento) => appDivisao.Limpar(idEvento);

    // POST api/quartos/dividir-inscricoes/5?idadeCrianca=6
    /// <summary>Refaz do zero a divisão automática por todos os quartos do evento.</summary>
    [HttpPost("dividir-inscricoes/{idEvento}")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos DividirInscricoes(
        int idEvento, [FromQuery] int idadeCrianca = AppDivisaoQuartos.IdadeCriancaPadrao) =>
        appDivisao.Dividir(idEvento, idadeCrianca);

    // POST api/quartos/divisao/5/incluir
    [HttpPost("divisao/{idEvento}/incluir")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos IncluirNoQuarto(int idEvento, [FromBody] DTOAlocacaoQuarto dto) =>
        appDivisao.Incluir(idEvento, dto);

    // POST api/quartos/divisao/5/mover
    [HttpPost("divisao/{idEvento}/mover")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos MoverDeQuarto(int idEvento, [FromBody] DTOMovimentacaoQuarto dto) =>
        appDivisao.Mover(idEvento, dto);

    // POST api/quartos/divisao/5/remover
    [HttpPost("divisao/{idEvento}/remover")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos RemoverDoQuarto(int idEvento, [FromBody] DTOAlocacaoQuarto dto) =>
        appDivisao.Remover(idEvento, dto);

    // PUT api/quartos/divisao/5/coordenador
    [HttpPut("divisao/{idEvento}/coordenador")]
    [Authorize("Bearer")]
    public DTODivisaoQuartos DefinirCoordenador(int idEvento, [FromBody] DTOCoordenadorQuarto dto) =>
        appDivisao.DefinirCoordenador(idEvento, dto);

    // GET api/quartos/relatorio/5?detalhar=true
    /// <summary>PDF com uma página por quarto; detalhar inclui id da inscrição, cidade e UF.</summary>
    [HttpGet("relatorio/{idEvento}")]
    [Produces("application/pdf")]
    [Authorize("Bearer")]
    public async Task<IActionResult> GerarRelatorioAsync(int idEvento, [FromQuery] bool detalhar = false) =>
        File(await appRelatorio.GerarRelatorioAsync(idEvento, detalhar), "application/pdf", $"Relatorio_Quartos_{idEvento}.pdf");
}
