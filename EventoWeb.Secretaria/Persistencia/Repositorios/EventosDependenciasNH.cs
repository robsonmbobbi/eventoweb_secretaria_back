using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Repositorios;
using NHibernate;

namespace EventoWeb.Secretaria.Persistencia.Repositorios;

public class EventosDependenciasNH(ISession sessao) : IEventosDependencias
{
    // Comandos em ordem de dependência: filhos antes dos pais.
    // Tabelas com ON DELETE CASCADE (logs de integração, valores de preço, divisões e
    // participantes de atividades, inscritos de quartos) saem junto com a tabela pai.
    // Pessoas (pagadores/devedores) não são removidas: são compartilhadas entre eventos.
    private static readonly string[] Exclusoes =
    [
        "delete from mensagens_notificacao where id_modelo in (select id from modelos_mensagem_notificacao where id_evento = :idEvento)",
        "delete from anexos_modelo_mensagem where id_modelo in (select id from modelos_mensagem_notificacao where id_evento = :idEvento)",
        "delete from modelos_mensagem_notificacao where id_evento = :idEvento",
        "delete from registros_integracao_financeira where id_evento = :idEvento",
        "delete from integracao_financeira_formas_pags where id_evento = :idEvento",
        "delete from pedidos_inscricoes where id_pedido in (select id from pedidos where id_evento = :idEvento)",
        "delete from pedidos where id_evento = :idEvento",
        "delete from transacoes_conta where id_evento = :idEvento",
        "delete from contas where id_evento = :idEvento",
        "delete from transacoes where id_evento = :idEvento",
        "delete from integradores_financeiros where id_evento = :idEvento",
        "delete from preco_inscricao_valores where id_preco_inscricao in (select id from precos_inscricao where id_evento = :idEvento)",
        "delete from precos_inscricao where id_evento = :idEvento",
        "delete from formas_pagamento where id_evento = :idEvento",
        "delete from contas_bancarias where id_evento = :idEvento",
        "delete from atividades where id_evento = :idEvento",
        "delete from quartos where id_evento = :idEvento",
    ];

    public long ContarInscricoes(int idEvento) =>
        sessao
            .CreateQuery($"select count(*) from {typeof(Inscricao).FullName} x where x.Evento.Id = :idEvento")
            .SetInt32("idEvento", idEvento)
            .UniqueResult<long>();

    public void ExcluirDadosVinculados(int idEvento)
    {
        // Arquivos dos anexos de mensagens: guardados antes de apagar os anexos que os referenciam.
        var idsArquivos = sessao
            .CreateSQLQuery(
                "select a.id_arquivo from anexos_modelo_mensagem a " +
                "join modelos_mensagem_notificacao m on m.id = a.id_modelo where m.id_evento = :idEvento")
            .SetInt32("idEvento", idEvento)
            .List<object>()
            .Select(Convert.ToInt32)
            .ToList();

        foreach (var sql in Exclusoes)
            sessao.CreateSQLQuery(sql).SetInt32("idEvento", idEvento).ExecuteUpdate();

        if (idsArquivos.Count > 0)
            sessao.CreateSQLQuery("delete from arquivos_binarios where id in (:ids)")
                .SetParameterList("ids", idsArquivos)
                .ExecuteUpdate();
    }
}
