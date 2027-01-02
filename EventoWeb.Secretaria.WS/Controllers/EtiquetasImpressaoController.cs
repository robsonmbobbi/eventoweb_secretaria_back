using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class EtiquetasImpressaoController(
    AppListagemEtiquetas appListagem,
    AppEtiquetasCracha appCracha,
    AppEtiquetasCaderninho appCaderninho) : ControllerBase
{
    // GET api/etiquetasimpressao/listar/5
    /// <summary>Inscrições aceitas do evento, em ordem alfabética.</summary>
    [HttpGet("listar/{idEvento}")]
    [Authorize("Bearer")]
    public IList<DTOInscritoEtiqueta> Listar(int idEvento) => appListagem.Listar(idEvento);

    // POST api/etiquetasimpressao/cracha/5
    /// <summary>PDF com as etiquetas de crachá das inscrições escolhidas.</summary>
    [HttpPost("cracha/{idEvento}")]
    [Produces("application/pdf")]
    [Authorize("Bearer")]
    public IActionResult GerarEtiquetasCracha(int idEvento, [FromBody] DTOImpressaoEtiquetas dto) =>
        File(appCracha.GerarEtiquetasCracha(idEvento, dto), "application/pdf", $"etiquetas-cracha-{idEvento}.pdf");

    // POST api/etiquetasimpressao/caderninho/5
    /// <summary>PDF com as etiquetas de caderninho das inscrições escolhidas.</summary>
    [HttpPost("caderninho/{idEvento}")]
    [Produces("application/pdf")]
    [Authorize("Bearer")]
    public IActionResult GerarEtiquetasCaderninho(int idEvento, [FromBody] DTOImpressaoEtiquetas dto) =>
        File(appCaderninho.GerarEtiquetasCaderninho(idEvento, dto), "application/pdf", $"etiquetas-caderninho-{idEvento}.pdf");
}
