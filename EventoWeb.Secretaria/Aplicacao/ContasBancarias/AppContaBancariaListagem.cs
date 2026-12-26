using EventoWeb.Comum.Aplicacao;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.ContasBancarias;

public class AppContaBancariaListagem(
    IContexto contexto,
    IContasBancarias contasBancarias,
    IIntegradoresFinanceiros integradores) : AppBase(contexto)
{
    public IList<DTOContaBancaria> Listar(int idEvento)
    {
        var resultado = new List<DTOContaBancaria>();
        ExecutarSeguramente(() =>
        {
            var resumos = contasBancarias.ResumirPorEvento(idEvento);
            var integracoesPorConta = integradores.ListarPorEvento(idEvento)
                .GroupBy(i => i.ContaBancaria.Id)
                .ToDictionary(g => g.Key, g => g.Count());

            resultado = contasBancarias.ListarPorEvento(idEvento)
                .Select(c => c.Converter(resumos.GetValueOrDefault(c.Id), integracoesPorConta.GetValueOrDefault(c.Id)))
                .OrderBy(c => c.NomeConta)
                .ToList();
        });
        return resultado;
    }
}
