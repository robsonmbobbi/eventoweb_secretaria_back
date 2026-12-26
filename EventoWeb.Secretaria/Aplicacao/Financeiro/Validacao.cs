namespace EventoWeb.Secretaria.Aplicacao.Financeiro;

/// <summary>Validações de entrada com mensagens amigáveis para a secretaria.</summary>
public static class Validacao
{
    public static string Obrigatorio(string? valor, string descricaoCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new Exception($"Informe {descricaoCampo}.");
        return valor.Trim();
    }

    public static decimal Positivo(decimal valor, string descricaoCampo)
    {
        if (valor <= 0)
            throw new Exception($"Informe {descricaoCampo} maior que zero.");
        return valor;
    }

    public static decimal NaoNegativo(decimal? valor, string descricaoCampo)
    {
        var v = valor ?? 0;
        if (v < 0)
            throw new Exception($"{descricaoCampo} não pode ser negativo.");
        return v;
    }

    /// <summary>Últimos 4 caracteres de um segredo, para identificá-lo sem expô-lo.</summary>
    public static string FinalSegredo(string? segredo) =>
        string.IsNullOrEmpty(segredo) ? "" : segredo.Length <= 4 ? segredo : segredo[^4..];
}
