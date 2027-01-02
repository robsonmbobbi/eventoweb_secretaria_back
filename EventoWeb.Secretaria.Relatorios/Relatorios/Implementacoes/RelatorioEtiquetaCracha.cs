using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;

namespace EventoWeb.Secretaria.Relatorios.Relatorios.Implementacoes
{
    /// <summary>
    /// Nome do crachá em destaque, cidade/UF e, no canto inferior esquerdo, o nome completo em letra pequena.
    /// </summary>
    public class RelatorioEtiquetaCracha : IGeradorEtiqueta<IEnumerable<Inscricao>>
    {
        private const float FONTE_NOME = 20;
        private const float FONTE_CIDADE = 14;
        private const float FONTE_NOME_COMPLETO = 7;
        private const float FONTE_MINIMA = 4;
        private const float ENTRELINHA = 1.15f;
        private const float MARGEM_LATERAL = 6;

        /// <summary>
        /// Distância, em mm, da base da área até o nome completo. A área passa cerca de 2 mm da borda inferior
        /// da etiqueta; menos que isto poria o texto na etiqueta de baixo.
        /// </summary>
        private const float BASE_NOME_COMPLETO = 4;

        private static readonly FolhaEtiquetas FOLHA = new(14.9f, 5f, 111f);

        public byte[] GerarPdf(IEnumerable<Inscricao> inscritos, int posicaoInicial = 1)
        {
            var fonteNome = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var fonteCidade = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);
            var fonteNomeCompleto = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            return FOLHA.Gerar(inscritos, posicaoInicial, (pagina, area, inscricao) =>
            {
                var canvas = new PdfCanvas(pagina);
                var largura = area.GetWidth() - 2 * MARGEM_LATERAL;
                var esquerda = area.GetLeft() + MARGEM_LATERAL;

                var nomeCompleto = inscricao.Pessoa.Nome.Valor;
                var nome = string.IsNullOrWhiteSpace(inscricao.NomeCracha?.Valor)
                    ? nomeCompleto
                    : inscricao.NomeCracha!.Valor;
                var cidade = string.Join("/", new[] { inscricao.Pessoa.Cidade?.Valor, inscricao.Pessoa.UF?.Sigla }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

                var baseNomeCompleto = area.GetBottom() + BASE_NOME_COMPLETO.MillimetersToPointsTextSharp();
                Escrever(canvas, fonteNomeCompleto, TamanhoEmUmaLinha(fonteNomeCompleto, nomeCompleto, FONTE_NOME_COMPLETO, largura),
                    nomeCompleto, esquerda, baseNomeCompleto);

                var tamanhoCidade = TamanhoEmUmaLinha(fonteCidade, cidade, FONTE_CIDADE, largura);
                var alturaCidade = cidade.Length == 0 ? 0 : tamanhoCidade * ENTRELINHA;
                var alturaNome = area.GetTop() - (baseNomeCompleto + FONTE_NOME_COMPLETO + 2) - alturaCidade;
                var (tamanhoNome, linhas) = Ajustar(fonteNome, nome, largura, alturaNome);

                var y = area.GetTop();
                foreach (var linha in linhas)
                {
                    y -= tamanhoNome * ENTRELINHA;
                    EscreverCentralizado(canvas, fonteNome, tamanhoNome, linha, area, y + tamanhoNome * 0.25f);
                }

                if (cidade.Length > 0)
                    EscreverCentralizado(canvas, fonteCidade, tamanhoCidade, cidade, area,
                        y - alturaCidade + tamanhoCidade * 0.25f);
            });
        }

        /// <summary>Maior letra, até o tamanho padrão, em que o nome cabe na área, quebrando linhas se preciso.</summary>
        private static (float Tamanho, IList<string> Linhas) Ajustar(PdfFont fonte, string nome, float largura, float altura)
        {
            for (var tamanho = FONTE_NOME; tamanho > FONTE_MINIMA; tamanho -= 0.5f)
            {
                var linhas = QuebrarLinhas(fonte, nome, tamanho, largura);
                if (linhas.Count * tamanho * ENTRELINHA <= altura && linhas.All(x => fonte.GetWidth(x, tamanho) <= largura))
                    return (tamanho, linhas);
            }

            return (TamanhoEmUmaLinha(fonte, nome, FONTE_MINIMA, largura), [nome]);
        }

        private static List<string> QuebrarLinhas(PdfFont fonte, string texto, float tamanho, float largura)
        {
            var linhas = new List<string>();
            foreach (var palavra in texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (linhas.Count > 0 && fonte.GetWidth($"{linhas[^1]} {palavra}", tamanho) <= largura)
                    linhas[^1] += $" {palavra}";
                else
                    linhas.Add(palavra);
            }

            return linhas;
        }

        private static float TamanhoEmUmaLinha(PdfFont fonte, string texto, float tamanho, float largura)
        {
            var larguraTexto = fonte.GetWidth(texto, tamanho);
            return larguraTexto <= largura ? tamanho : tamanho * largura / larguraTexto;
        }

        private static void EscreverCentralizado(
            PdfCanvas canvas, PdfFont fonte, float tamanho, string texto, Rectangle area, float y) =>
            Escrever(canvas, fonte, tamanho, texto,
                area.GetLeft() + (area.GetWidth() - fonte.GetWidth(texto, tamanho)) / 2, y);

        private static void Escrever(PdfCanvas canvas, PdfFont fonte, float tamanho, string texto, float x, float y) =>
            canvas.BeginText().SetFontAndSize(fonte, tamanho).MoveText(x, y).ShowText(texto).EndText();
    }
}
