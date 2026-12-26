using EventoWeb.Comum.Aplicacao.Eventos;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Aplicacao.Financeiro;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Aplicacao.Contas;

/// <summary>Inclusão, alteração, reabertura e exclusão de contas, e pessoas para as contas.</summary>
public class AppContaCadastro(
    IContexto contexto,
    IEventos eventos,
    IContasFinanceiras contas,
    IPessoas pessoas) : AppEventoBase(contexto, eventos)
{
    public DTOContaResumo Incluir(int idEvento, DTOContaCadastro dto)
    {
        DTOContaResumo? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = ObterOuExcecao(idEvento);
            var pessoa = pessoas.Obter(dto.IdPessoa) ?? throw new Exception("Selecione a pessoa da conta.");
            if (dto.DataVencimento == default)
                throw new Exception("Informe o vencimento.");

            var conta = new Conta(evento, pessoa, dto.Tipo, new ValorMonetario(Validacao.Positivo(dto.Valor, "o valor")), dto.DataVencimento.Date);
            if (!string.IsNullOrWhiteSpace(dto.Descricao))
                conta.Descricao = new StringClob(dto.Descricao.Trim());

            contas.Incluir(conta);
            resultado = conta.ConverterResumo(null, DateTime.Today);
        });
        return resultado!;
    }

    public DTOContaResumo Alterar(int id, DTOContaCadastro dto)
    {
        DTOContaResumo? resultado = null;
        ExecutarSeguramente(() =>
        {
            var conta = ObterConta(id);
            if (conta.Liquidado)
                throw new Exception("A conta está liquidada. Reabra a conta para alterar.");
            if (dto.IdPessoa != 0 && dto.IdPessoa != conta.Pessoa.Id)
                throw new Exception("Não é possível trocar a pessoa de uma conta. Exclua e crie outra.");

            var idPedido = contas.ObterIdPedido(id);
            var regras = new RegrasConta(conta, idPedido, []);

            if (dto.Valor != conta.Valor.Valor)
            {
                if (regras.MotivoNaoPodeAlterarValor != null)
                    throw new Exception(regras.MotivoNaoPodeAlterarValor);
                conta.Valor = new ValorMonetario(Validacao.Positivo(dto.Valor, "o valor"));
            }

            if (dto.Tipo != conta.Tipo)
            {
                if (idPedido.HasValue || conta.Transacoes.Any())
                    throw new Exception("O tipo só pode ser trocado em contas sem pedido e sem transações.");
                conta.Tipo = dto.Tipo;
            }

            if (dto.DataVencimento == default)
                throw new Exception("Informe o vencimento.");
            conta.DataVencimento = dto.DataVencimento.Date;
            conta.Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : new StringClob(dto.Descricao.Trim());

            contas.Atualizar(conta);
            resultado = conta.ConverterResumo(idPedido, DateTime.Today);
        });
        return resultado!;
    }

    public void Reabrir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var conta = ObterConta(id);
            var regras = new RegrasConta(conta, contas.ObterIdPedido(id), contas.ListarRegistrosIntegracao(id));
            if (regras.MotivoNaoPodeReabrir != null)
                throw new Exception(regras.MotivoNaoPodeReabrir);

            conta.Reabrir();
            contas.Atualizar(conta);
        });
    }

    public void Excluir(int id)
    {
        ExecutarSeguramente(() =>
        {
            var conta = ObterConta(id);
            var regras = new RegrasConta(conta, contas.ObterIdPedido(id), contas.ListarRegistrosIntegracao(id));
            if (regras.MotivoNaoPodeExcluir != null)
                throw new Exception(regras.MotivoNaoPodeExcluir);

            contas.Excluir(conta);
        });
    }

    public IList<DTOPessoaResumo> PesquisarPessoas(string texto)
    {
        var resultado = new List<DTOPessoaResumo>();
        ExecutarSeguramente(() =>
        {
            resultado = contas.PesquisarPessoas(texto, 10).Select(p => p.ConverterResumo()).ToList();
        });
        return resultado;
    }

    /// <summary>Cadastra uma pessoa com os dados mínimos; se o CPF já existe, devolve a pessoa existente.</summary>
    public DTOPessoaResumo IncluirPessoa(DTOPessoaNova dto)
    {
        DTOPessoaResumo? resultado = null;
        ExecutarSeguramente(() =>
        {
            var cpf = new string((dto.CPF ?? "").Where(char.IsDigit).ToArray());
            var existente = pessoas.ObterPorCPF(cpf);
            if (existente != null)
            {
                resultado = existente.ConverterResumo();
                return;
            }

            var pessoa = new Pessoa(
                new CPF(cpf),
                new String200(Validacao.Obrigatorio(dto.Nome, "o nome")),
                new EMail(Validacao.Obrigatorio(dto.Email, "o e-mail")),
                new Telefone(new string(Validacao.Obrigatorio(dto.Celular, "o celular").Where(char.IsDigit).ToArray())));
            pessoas.Incluir(pessoa);
            resultado = pessoa.ConverterResumo();
        });
        return resultado!;
    }

    private Conta ObterConta(int id) =>
        contas.Obter(id) ?? throw new Exception($"Conta não encontrada com o id {id}");
}
