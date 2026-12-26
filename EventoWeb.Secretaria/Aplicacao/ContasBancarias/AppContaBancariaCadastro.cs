using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.ContasBancarias;

/// <summary>Inclusão, alteração e exclusão de contas bancárias do evento.</summary>
public class AppContaBancariaCadastro(IContexto contexto, IEventos eventos, IContasBancarias contasBancarias)
    : AppEventoBase(contexto, eventos)
{
    public DTOContaBancaria Incluir(int idEvento, DTOContaBancariaCadastro dto)
    {
        DTOContaBancaria? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(idEvento);
            var conta = new ContaBancaria(evento, new String200(Validacao.Obrigatorio(dto.NomeConta, "o nome da conta bancária")));
            contasBancarias.Incluir(conta);
            resultado = conta.Converter();
        });
        return resultado!;
    }

    public DTOContaBancaria Alterar(int id, DTOContaBancariaCadastro dto)
    {
        DTOContaBancaria? resultado = null;
        ExecutarSeguramente(() =>
        {
            var conta = ObterContaBancaria(id);
            conta.NomeConta = new String200(Validacao.Obrigatorio(dto.NomeConta, "o nome da conta bancária"));
            contasBancarias.Atualizar(conta);
            resultado = conta.Converter();
        });
        return resultado!;
    }

    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var conta = ObterContaBancaria(id);

            var movimentacoes = contasBancarias.ContarTransacoes(id);
            var integracoes = contasBancarias.ContarIntegradores(id);
            if (movimentacoes > 0 || integracoes > 0)
            {
                var motivos = new List<string>();
                if (movimentacoes > 0)
                    motivos.Add(movimentacoes == 1 ? "1 movimentação" : $"{movimentacoes} movimentações");
                if (integracoes > 0)
                    motivos.Add(integracoes == 1 ? "1 integração financeira" : $"{integracoes} integrações financeiras");

                throw new Exception(
                    $"A conta bancária \"{conta.NomeConta.Valor}\" não pode ser excluída porque tem {string.Join(" e ", motivos)}.");
            }

            contasBancarias.Excluir(conta);
        });
    }

    private ContaBancaria ObterContaBancaria(int id) =>
        contasBancarias.Obter(id) ?? throw new Exception($"Conta bancária não encontrada com o id {id}");
}
