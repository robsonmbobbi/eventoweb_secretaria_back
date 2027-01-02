using iText.Kernel.Geom;
using iText.Kernel.Pdf;

namespace EventoWeb.Secretaria.Relatorios.Relatorios.Implementacoes;

/// <summary>
/// Folha Carta com 20 etiquetas de 101,6 × 25,4 mm, em 10 linhas de 2, preenchida linha a linha.
/// As margens, em milímetros, foram ajustadas na impressora para cada tipo de etiqueta.
/// </summary>
public class FolhaEtiquetas(float margemTopo, float margemColuna1, float margemColuna2)
{
    public const int TotalPorFolha = 20;

    private const int COLUNAS = 2;
    private const float LARGURA = 101.6f;
    private const float ALTURA = 25.4f;
    private const float MARGEM_SUPERIOR = 0.4f;

    /// <summary>Gera o PDF chamando <paramref name="desenhar"/> com a área de cada etiqueta.</summary>
    public byte[] Gerar<T>(IEnumerable<T> itens, int posicaoInicial, Action<PdfPage, Rectangle, T> desenhar)
    {
        if (posicaoInicial < 1 || posicaoInicial > TotalPorFolha)
            throw new ArgumentOutOfRangeException(nameof(posicaoInicial));

        using var stream = new MemoryStream();
        using (var documento = new PdfDocument(new PdfWriter(stream)))
        {
            var pagina = documento.AddNewPage(PageSize.LETTER);
            var posicao = posicaoInicial - 1;

            foreach (var item in itens)
            {
                // A folha nova só é criada quando há o que imprimir nela.
                if (posicao == TotalPorFolha)
                {
                    pagina = documento.AddNewPage(PageSize.LETTER);
                    posicao = 0;
                }

                desenhar(pagina, Area(posicao), item);
                posicao++;
            }
        }

        return stream.ToArray();
    }

    private Rectangle Area(int posicao)
    {
        var linha = posicao / COLUNAS + 1;
        var x = posicao % COLUNAS == 0 ? margemColuna1 : margemColuna2;
        var y = PageSize.LETTER.GetHeight()
            - (margemTopo + ALTURA * linha + MARGEM_SUPERIOR).MillimetersToPointsTextSharp();

        return new Rectangle(
            x.MillimetersToPointsTextSharp(),
            y,
            LARGURA.MillimetersToPointsTextSharp(),
            (ALTURA - MARGEM_SUPERIOR).MillimetersToPointsTextSharp());
    }
}
