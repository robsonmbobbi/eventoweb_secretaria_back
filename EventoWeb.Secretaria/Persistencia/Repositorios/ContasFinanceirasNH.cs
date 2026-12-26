using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Persistencia.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class ContasFinanceirasNH(ISession sessao) : PersistenciaNH<Conta>(sessao), IContasFinanceiras
{
    public IList<Conta> ListarPorEvento(int idEvento, EnumTipoTransacao? tipo = null)
    {
        var contas = Sessao.Query<Conta>()
            .Where(c => c.Evento.Id == idEvento)
            .Fetch(c => c.Pessoa)
            .ToList();

        return tipo.HasValue ? contas.Where(c => c.Tipo == tipo.Value).ToList() : contas;
    }

    public IReadOnlyDictionary<int, int> MapearPedidosPorConta(int idEvento) =>
        Sessao.Query<Pedido>()
            .Where(p => p.Evento.Id == idEvento)
            .Select(p => new { IdConta = p.Conta.Id, IdPedido = p.Id })
            .ToList()
            .GroupBy(p => p.IdConta)
            .ToDictionary(g => g.Key, g => g.First().IdPedido);

    public int? ObterIdPedido(int idConta) =>
        Sessao.Query<Pedido>()
            .Where(p => p.Conta.Id == idConta)
            .Select(p => (int?)p.Id)
            .FirstOrDefault();

    public IList<RegistroIntegracaoFinanceira> ListarRegistrosIntegracao(int idConta) =>
        Sessao.Query<RegistroIntegracaoFinanceira>()
            .Where(r => r.Conta.Id == idConta)
            .OrderBy(r => r.DataRegistro)
            .ToList();

    public IList<Pessoa> PesquisarPessoas(string texto, int quantidadeMaxima)
    {
        var termo = (texto ?? "").Trim();
        if (termo.Length < 2)
            return [];

        var digitos = new string(termo.Where(char.IsDigit).ToArray());
        var consulta = Sessao.Query<Pessoa>();

        consulta = digitos.Length >= 3 && digitos.Length == termo.Count(char.IsLetterOrDigit)
            ? consulta.Where(p => p.CPF.Numero.StartsWith(digitos))
            : consulta.Where(p => p.Nome.Valor.Contains(termo));

        return consulta
            .OrderBy(p => p.Nome.Valor)
            .Take(quantidadeMaxima)
            .ToList();
    }
}
