using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Eventos;

public class AppEventoExclusao(IContexto contexto, IEventos eventos, IEventosDependencias dependencias)
    : AppEventoBase(contexto, eventos)
{
    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(id);

            var inscricoes = dependencias.ContarInscricoes(id);
            if (inscricoes > 0)
                throw new Exception(
                    $"Este evento não pode ser excluído porque tem {inscricoes} " +
                    (inscricoes == 1 ? "inscrição cadastrada." : "inscrições cadastradas."));

            dependencias.ExcluirDadosVinculados(id);
            Eventos.Excluir(evento);
        });
    }
}
