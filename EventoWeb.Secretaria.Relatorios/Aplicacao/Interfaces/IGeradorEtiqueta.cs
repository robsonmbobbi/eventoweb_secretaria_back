namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;

/// <summary>
/// Interface para geração de etiquetas.
/// </summary>
/// <typeparam name="T">Tipo dos dados impressos nas etiquetas.</typeparam>
public interface IGeradorEtiqueta<T>
{
    /// <summary>
    /// Gera as etiquetas em PDF, na ordem recebida.
    /// </summary>
    /// <param name="dados">Dados das etiquetas.</param>
    /// <param name="posicaoInicial">Etiqueta da primeira folha em que a impressão começa, a partir de 1.</param>
    /// <returns>Array de bytes contendo o PDF.</returns>
    byte[] GerarPdf(T dados, int posicaoInicial = 1);
}
