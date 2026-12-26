using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;

namespace EventoWeb.Secretaria.Aplicacao.Contas;

public static class ConversaoContas
{
    public static EnumSituacaoConta Situacao(this Conta conta, DateTime hoje) =>
        conta.Liquidado ? EnumSituacaoConta.Liquidada
        : conta.DataVencimento.Date < hoje.Date ? EnumSituacaoConta.Vencida
        : EnumSituacaoConta.EmAberto;

    public static T Preencher<T>(this T dto, Conta conta, int? idPedido, DateTime hoje) where T : DTOContaResumo
    {
        dto.Id = conta.Id;
        dto.Tipo = conta.Tipo;
        dto.IdPessoa = conta.Pessoa.Id;
        dto.NomePessoa = conta.Pessoa.Nome.Valor;
        dto.CPFPessoa = MascararCPF(conta.Pessoa.CPF?.Numero);
        dto.Descricao = conta.Descricao?.Valor;
        dto.DataCriado = conta.DataCriado;
        dto.DataVencimento = conta.DataVencimento;
        dto.Valor = conta.Valor.Valor;
        dto.ValorTransacoes = conta.ValorTotalTransacoes.Valor;
        dto.ValorMulta = conta.ValorTotalMulta.Valor;
        dto.ValorJuros = conta.ValorTotalJuros.Valor;
        dto.ValorDesconto = conta.ValorTotalDesconto.Valor;
        dto.ValorAbatido = Math.Min(conta.ValorAbatido, conta.Valor.Valor);
        dto.Saldo = conta.Liquidado ? 0 : conta.Saldo;
        dto.Liquidado = conta.Liquidado;
        dto.Situacao = conta.Situacao(hoje);
        dto.IdPedido = idPedido;
        return dto;
    }

    public static DTOContaResumo ConverterResumo(this Conta conta, int? idPedido, DateTime hoje) =>
        new DTOContaResumo().Preencher(conta, idPedido, hoje);

    public static DTOPessoaResumo ConverterResumo(this Pessoa pessoa) => new()
    {
        Id = pessoa.Id,
        Nome = pessoa.Nome.Valor,
        CPF = MascararCPF(pessoa.CPF?.Numero),
        Email = pessoa.Email?.Endereco
    };

    /// <summary>123.***.***-09: o suficiente para distinguir homônimos sem expor o CPF.</summary>
    public static string MascararCPF(string? cpf)
    {
        if (string.IsNullOrEmpty(cpf) || cpf.Length != 11)
            return cpf ?? "";
        return $"{cpf[..3]}.***.***-{cpf[9..]}";
    }
}
