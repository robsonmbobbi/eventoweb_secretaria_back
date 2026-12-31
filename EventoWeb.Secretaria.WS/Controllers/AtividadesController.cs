using EventoWeb.Secretaria.Aplicacao.Atividades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventoWeb.Secretaria.WS.Controllers;

[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
[Authorize("Bearer")]
public class AtividadesController(
    AppAtividadeCadastro appCadastro,
    AppDivisaoAtividades appDivisao,
    AppDivisaoAtividadeRelatorio appRelatorio) : ControllerBase
{
    // GET api/atividades/listar/5
    [HttpGet("listar/{idEvento}")]
    public IList<DTOAtividade> Listar(int idEvento) => appCadastro.Listar(idEvento);

    // POST api/atividades/incluir/5
    [HttpPost("incluir/{idEvento}")]
    public DTOAtividade Incluir(int idEvento, [FromBody] DTOAtividadeCadastro dto) => appCadastro.Incluir(idEvento, dto);

    // PUT api/atividades/alterar/5
    [HttpPut("alterar/{id}")]
    public DTOAtividade Alterar(int id, [FromBody] DTOAtividadeCadastro dto) => appCadastro.Alterar(id, dto);

    // DELETE api/atividades/excluir/5
    [HttpDelete("excluir/{id}")]
    public void Excluir(int id) => appCadastro.Excluir(id);

    // POST api/atividades/5/divisoes
    [HttpPost("{id}/divisoes")]
    public DTOAtividade IncluirDivisao(int id, [FromBody] DTODivisaoCadastro dto) => appCadastro.IncluirDivisao(id, dto);

    // PUT api/atividades/5/divisoes/7
    [HttpPut("{id}/divisoes/{idDivisao}")]
    public DTOAtividade AlterarDivisao(int id, int idDivisao, [FromBody] DTODivisaoCadastro dto) =>
        appCadastro.AlterarDivisao(id, idDivisao, dto);

    // DELETE api/atividades/5/divisoes/7
    [HttpDelete("{id}/divisoes/{idDivisao}")]
    public DTOAtividade ExcluirDivisao(int id, int idDivisao) => appCadastro.ExcluirDivisao(id, idDivisao);

    // GET api/atividades/5/divisao
    [HttpGet("{id}/divisao")]
    public DTODivisaoAtividade ObterDivisao(int id) => appDivisao.Obter(id);

    // DELETE api/atividades/5/divisao
    /// <summary>Tira os participantes de todas as divisões; os coordenadores continuam.</summary>
    [HttpDelete("{id}/divisao")]
    public DTODivisaoAtividade LimparDivisao(int id) => appDivisao.Limpar(id);

    // POST api/atividades/5/divisao/automatica
    /// <summary>Refaz do zero os participantes de todas as divisões; os coordenadores continuam.</summary>
    [HttpPost("{id}/divisao/automatica")]
    public DTODivisaoAtividade Dividir(int id) => appDivisao.Dividir(id);

    // POST api/atividades/5/divisao/incluir
    [HttpPost("{id}/divisao/incluir")]
    public DTODivisaoAtividade IncluirNaDivisao(int id, [FromBody] DTOAlocacaoAtividade dto) => appDivisao.Incluir(id, dto);

    // POST api/atividades/5/divisao/mover
    [HttpPost("{id}/divisao/mover")]
    public DTODivisaoAtividade MoverDeDivisao(int id, [FromBody] DTOMovimentacaoAtividade dto) => appDivisao.Mover(id, dto);

    // POST api/atividades/5/divisao/remover
    [HttpPost("{id}/divisao/remover")]
    public DTODivisaoAtividade RemoverDaDivisao(int id, [FromBody] DTOAlocacaoAtividade dto) => appDivisao.Remover(id, dto);

    // PUT api/atividades/5/divisao/coordenador
    /// <summary>Define ou retira um coordenador. Quem ainda não está na divisão entra nela.</summary>
    [HttpPut("{id}/divisao/coordenador")]
    public DTODivisaoAtividade DefinirCoordenador(int id, [FromBody] DTOCoordenadorAtividade dto) =>
        appDivisao.DefinirCoordenador(id, dto);

    // GET api/atividades/5/relatorio?detalhar=true
    /// <summary>PDF com uma página por divisão; detalhar inclui id da inscrição, cidade e UF.</summary>
    [HttpGet("{id}/relatorio")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GerarRelatorioAsync(int id, [FromQuery] bool detalhar = false) =>
        File(await appRelatorio.GerarRelatorioAsync(id, detalhar), "application/pdf", $"Relatorio_Atividade_{id}.pdf");
}
