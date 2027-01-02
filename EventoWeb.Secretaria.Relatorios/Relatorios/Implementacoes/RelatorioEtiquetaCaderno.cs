using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Layout;
using iText.Layout.Properties;

namespace EventoWeb.Secretaria.Relatorios.Relatorios.Implementacoes
{
    /// <summary>Nome completo, quarto e atividades de cada inscrito.</summary>
    public class RelatorioEtiquetaCaderno : IGeradorEtiqueta<IEnumerable<DadosCadernoInscrito>>
    {
        private const float FONTE_NOME = 11;
        private const float FONTE_INFORMACOES = 10;
        private const float FONTE_MINIMA = 4;

        private static readonly FolhaEtiquetas FOLHA = new(14.6f, 6.1f, 112.8f);

        public byte[] GerarPdf(IEnumerable<DadosCadernoInscrito> inscritos, int posicaoInicial = 1)
        {
            var fonteNome = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var fonteInformacoes = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);

            return FOLHA.Gerar(inscritos, posicaoInicial, (pagina, area, inscrito) =>
            {
                using var canvas = new Canvas(pagina, area);

                // Com muitas atividades, a letra diminui até tudo caber na etiqueta.
                var tamanho = FONTE_INFORMACOES;
                while (tamanho > FONTE_MINIMA && !Cabe(canvas, area, Montar(inscrito, fonteNome, fonteInformacoes, tamanho)))
                    tamanho -= 0.5f;

                canvas.Add(Montar(inscrito, fonteNome, fonteInformacoes, tamanho));
            });
        }

        private static bool Cabe(Canvas canvas, Rectangle area, Div conteudo) =>
            conteudo.CreateRendererSubTree()
                .SetParent(canvas.GetRenderer())
                .Layout(new LayoutContext(new LayoutArea(1, area.Clone())))
                .GetStatus() == LayoutResult.FULL;

        private static Div Montar(DadosCadernoInscrito inscrito, PdfFont fonteNome, PdfFont fonteInformacoes, float tamanho)
        {
            var informacoes = new Paragraph()
                .SetFont(fonteInformacoes)
                .SetFontSize(tamanho)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetMarginLeft(2)
                .SetMarginRight(2);

            if (!string.IsNullOrEmpty(inscrito.Quarto))
                Adicionar(informacoes, "Quarto", inscrito.Quarto);

            foreach (var atividade in inscrito.Atividades)
                Adicionar(informacoes, atividade.NomeAtividade, atividade.NomeDivisao);

            return new Div()
                .Add(new Paragraph(inscrito.Nome)
                    .SetFont(fonteNome)
                    .SetFontSize(Math.Min(FONTE_NOME, tamanho + 1))
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetMarginLeft(2)
                    .SetMarginRight(2))
                .Add(informacoes);
        }

        private static void Adicionar(Paragraph paragrafo, string rotulo, string valor) =>
            paragrafo
                .Add(new Text($"{rotulo}: ").SimulateBold())
                .Add(new Text($"{valor} ").SimulateItalic());
    }
}
