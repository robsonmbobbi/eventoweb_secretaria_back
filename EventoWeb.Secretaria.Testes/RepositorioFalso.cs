using System.Reflection;

namespace EventoWeb.Secretaria.Testes;

/// <summary>Dublê de repositório: responde só aos métodos registrados em <see cref="Respostas"/>.</summary>
public class RepositorioFalso : DispatchProxy
{
    internal Dictionary<string, Func<object?[], object>> Respostas { get; } = [];

    protected override object? Invoke(MethodInfo? metodo, object?[]? args)
    {
        if (Respostas.TryGetValue(metodo!.Name, out var resposta))
            return resposta(args!);

        return metodo.ReturnType == typeof(void) ? null : throw new NotSupportedException(metodo.Name);
    }
}
