using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Relatorios.Aplicacao.Interfaces;

namespace EventoWeb.Secretaria.Relatorios.Aplicacao.Servicos;

/// <summary>Gera as etiquetas de crachá das inscrições escolhidas, em ordem alfabética.</summary>
public class AppEtiquetasCracha(
    InscricoesEtiquetas inscricoes,
    IGeradorEtiqueta<IEnumerable<Inscricao>> geradorEtiqueta)
{
    public byte[] GerarEtiquetasCracha(int idEvento, DTOImpressaoEtiquetas dto) =>
        geradorEtiqueta.GerarPdf(inscricoes.Selecionar(idEvento, dto), dto.PosicaoInicial);
}
