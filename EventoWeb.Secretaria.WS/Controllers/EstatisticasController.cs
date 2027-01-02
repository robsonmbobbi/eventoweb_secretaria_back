using EventoWeb.Secretaria.Aplicacao.Estatisticas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class EstatisticasController(AppEstatisticasEvento app) : ControllerBase
{
    // GET api/estatisticas/5
    /// <summary>Painel completo, somente com as inscrições aceitas.</summary>
    [HttpGet("{idEvento}")]
    [Authorize("Bearer")]
    public DTOEstatisticasEvento Obter(int idEvento) => app.Obter(idEvento);

    // GET api/estatisticas/5/resumo
    /// <summary>Números da tela inicial do evento.</summary>
    [HttpGet("{idEvento}/resumo")]
    [Authorize("Bearer")]
    public DTOResumoEvento ObterResumo(int idEvento) => app.ObterResumo(idEvento);
}
