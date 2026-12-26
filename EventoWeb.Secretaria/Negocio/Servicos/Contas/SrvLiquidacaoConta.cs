using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Servicos.Contas;

public class SrvLiquidacaoConta
{
    private readonly IPersistencia<Conta> m_Contas;
    private readonly IContasBancarias m_ContasBancarias;

    public SrvLiquidacaoConta(
        IPersistencia<Conta> contas,
        IContasBancarias contasBancarias)
    {
        m_Contas = contas ?? throw new ArgumentNullException(nameof(contas));
        m_ContasBancarias = contasBancarias ?? throw new ArgumentNullException(nameof(contasBancarias));
    }

    /// <summary>
    /// Registra um recebimento/pagamento na conta. Com encargos explícitos (multa, juros, desconto),
    /// abate <c>valor − multa − juros + desconto</c> do saldo; sem eles, a diferença entre o valor e o
    /// saldo vira juros (a mais) ou desconto (a menos), quitando a conta.
    /// </summary>
    public void Liquidar(int idConta, int idContaBancaria, decimal valorPago,
        DateTime? data = null, decimal? multa = null, decimal? juros = null, decimal? desconto = null)
    {
        var conta = m_Contas.Obter(idConta)
            ?? throw new Exception($"Conta com ID {idConta} não encontrada");

        var contaBancaria = m_ContasBancarias.Obter(idContaBancaria)
            ?? throw new Exception("Selecione a conta bancária.");

        if (valorPago < 0)
            throw new Exception("O valor não pode ser negativo.");

        ValorMonetario? vMulta = null, vJuros = null, vDesconto = null;

        if (multa == null && juros == null && desconto == null)
        {
            var diferenca = valorPago - conta.Saldo;
            if (diferenca > 0)
                vJuros = new ValorMonetario(diferenca);
            else if (diferenca < 0)
                vDesconto = new ValorMonetario(Math.Abs(diferenca));
        }
        else
        {
            if (multa < 0 || juros < 0 || desconto < 0)
                throw new Exception("Multa, juros e desconto não podem ser negativos.");

            var abatido = valorPago - (multa ?? 0) - (juros ?? 0) + (desconto ?? 0);
            if (abatido <= 0)
                throw new Exception("O valor recebido, descontados multa e juros, deve abater algum valor da conta.");
            if (abatido > conta.Saldo)
                throw new Exception(
                    $"O valor abatido (R$ {abatido:N2}) é maior que o saldo da conta (R$ {conta.Saldo:N2}). " +
                    "Lance a diferença como juros ou multa.");

            vMulta = multa > 0 ? new ValorMonetario(multa.Value) : null;
            vJuros = juros > 0 ? new ValorMonetario(juros.Value) : null;
            vDesconto = desconto > 0 ? new ValorMonetario(desconto.Value) : null;
        }

        conta.AdicionarTransacao(
            contaBancaria,
            data ?? DateTime.Now,
            new ValorMonetario(valorPago),
            vMulta,
            vJuros,
            vDesconto
        );

        m_Contas.Atualizar(conta);
    }
}
