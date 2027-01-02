using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;

namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;

/// <summary>Gera as etiquetas de caderninho das inscrições escolhidas, em ordem alfabética.</summary>
public class AppEtiquetasCaderninho(
    InscricoesEtiquetas inscricoes,
    IGeradorEtiqueta<IEnumerable<DadosCadernoInscrito>> geradorEtiqueta)
{
    public byte[] GerarEtiquetasCaderninho(int idEvento, DTOImpressaoEtiquetas dto) =>
        geradorEtiqueta.GerarPdf(
            inscricoes.Detalhar(idEvento, inscricoes.Selecionar(idEvento, dto)), dto.PosicaoInicial);
}
