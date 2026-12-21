using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class EventosDependenciasNH(ISession sessao) : IEventosDependencias
{
    // Todas as entidades mapeadas que referenciam o evento (propriedade Evento).
    private static readonly (Type Tipo, string Descricao)[] Vinculos =
    [
        (typeof(Inscricao), "inscrição(ões)"),
        (typeof(Pedido), "pedido(s)"),
        (typeof(PrecoInscricao), "preço(s) de inscrição"),
        (typeof(Conta), "conta(s) a receber"),
        (typeof(Transacao), "transação(ões) financeira(s)"),
        (typeof(TransacaoConta), "transação(ões) de conta"),
        (typeof(ContaBancaria), "conta(s) bancária(s)"),
        (typeof(FormaPagamento), "forma(s) de pagamento"),
        (typeof(IntegradorFinanceiro), "integrador(es) financeiro(s)"),
        (typeof(IntegracaoFinanceiraPorFormaPag), "integração(ões) por forma de pagamento"),
        (typeof(RegistroIntegracaoFinanceira), "registro(s) de integração financeira"),
        (typeof(ModeloMensagemNotificacao), "modelo(s) de mensagem"),
        (typeof(Atividade), "atividade(s)"),
        (typeof(Quarto), "quarto(s)"),
    ];

    public IList<DependenciaEvento> ListarDependencias(int idEvento)
    {
        var resultado = new List<DependenciaEvento>();

        foreach (var (tipo, descricao) in Vinculos)
        {
            var quantidade = sessao
                .CreateQuery($"select count(*) from {tipo.FullName} x where x.Evento.Id = :idEvento")
                .SetInt32("idEvento", idEvento)
                .UniqueResult<long>();

            if (quantidade > 0)
                resultado.Add(new DependenciaEvento(descricao, quantidade));
        }

        return resultado;
    }
}
