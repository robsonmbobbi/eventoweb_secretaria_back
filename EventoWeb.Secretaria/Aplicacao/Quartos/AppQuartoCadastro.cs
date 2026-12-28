using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Quartos;

/// <summary>Listagem, inclusão, alteração e exclusão dos quartos do evento.</summary>
public class AppQuartoCadastro(IContexto contexto, IEventos eventos, IQuartos quartos)
    : AppEventoBase(contexto, eventos)
{
    public IList<DTOQuarto> Listar(int idEvento)
    {
        IList<DTOQuarto> lista = [];
        ExecutarSeguramente(() =>
        {
            lista = [.. quartos.ListarTodosQuartosPorEventoComParticipantes(idEvento).Select(x => x.Converter())];
        });
        return lista;
    }

    public DTOQuarto Incluir(int idEvento, DTOQuartoCadastro dto)
    {
        DTOQuarto? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(idEvento);
            var quarto = new Quarto(evento, Validacao.Obrigatorio(dto.Nome, "o nome do quarto"), dto.EhFamilia, dto.Sexo)
            {
                Capacidade = dto.Capacidade
            };
            quartos.Incluir(quarto);
            resultado = quarto.Converter();
        });
        return resultado!;
    }

    public DTOQuarto Alterar(int id, DTOQuartoCadastro dto)
    {
        DTOQuarto? resultado = null;
        ExecutarSeguramente(() =>
        {
            var quarto = ObterQuarto(id);
            quarto.Nome = Validacao.Obrigatorio(dto.Nome, "o nome do quarto");
            quarto.AtribuirSexoEEhFamilia(dto.EhFamilia, dto.Sexo);
            quarto.Capacidade = dto.Capacidade;
            quartos.Atualizar(quarto);
            resultado = quarto.Converter();
        });
        return resultado!;
    }

    /// <summary>Quem estava no quarto volta a ficar sem quarto.</summary>
    public void Excluir(int id)
    {
        ExecutarSeguramente(() => quartos.Excluir(ObterQuarto(id)));
    }

    private Quarto ObterQuarto(int id) =>
        quartos.Obter(id) ?? throw new Exception($"Quarto não encontrado com o id {id}");
}
