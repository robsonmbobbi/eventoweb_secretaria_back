using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Secretaria.Negocio.Repositorios;

namespace EventoWeb.Secretaria.Negocio.Servicos.Eventos;

/// <summary>
/// Copia para um evento recém-criado a configuração de outro evento: contas bancárias, formas de pagamento,
/// integradores financeiros, integrações por forma de pagamento e modelos de mensagem (com anexos).
/// </summary>
public class SrvCopiaEvento(IEventosCopia repositorio)
{
    private readonly IEventosCopia m_Repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));

    public void Copiar(Evento origem, Evento destino)
    {
        ArgumentNullException.ThrowIfNull(origem);
        ArgumentNullException.ThrowIfNull(destino);

        if (origem.Id == destino.Id)
            throw new ArgumentException("O evento de destino deve ser diferente do evento de origem.", nameof(destino));

        var contas = CopiarContasBancarias(origem, destino);
        var formas = CopiarFormasPagamento(origem, destino);
        var integradores = CopiarIntegradores(origem, destino, contas);
        CopiarIntegracoesPorFormaPagamento(origem, destino, integradores, formas);
        CopiarModelosMensagem(origem, destino);
    }

    private Dictionary<int, ContaBancaria> CopiarContasBancarias(Evento origem, Evento destino)
    {
        var mapa = new Dictionary<int, ContaBancaria>();
        foreach (var conta in m_Repositorio.ListarContasBancarias(origem.Id))
        {
            var copia = new ContaBancaria(destino, new String200(conta.NomeConta.Valor));
            m_Repositorio.Incluir(copia);
            mapa[conta.Id] = copia;
        }
        return mapa;
    }

    private Dictionary<int, FormaPagamento> CopiarFormasPagamento(Evento origem, Evento destino)
    {
        var mapa = new Dictionary<int, FormaPagamento>();
        foreach (var forma in m_Repositorio.ListarFormasPagamento(origem.Id))
        {
            var copia = new FormaPagamento(destino, new String200(forma.Nome.Valor), forma.Tipo);
            if (forma.Parcelas != null)
                copia.DefinirParcelas(new IntervaloInteiroPositivo(forma.Parcelas.Minimo, forma.Parcelas.Maximo));

            m_Repositorio.Incluir(copia);
            mapa[forma.Id] = copia;
        }
        return mapa;
    }

    private Dictionary<int, IntegradorFinanceiro> CopiarIntegradores(Evento origem, Evento destino,
        Dictionary<int, ContaBancaria> contas)
    {
        var mapa = new Dictionary<int, IntegradorFinanceiro>();
        foreach (var integrador in m_Repositorio.ListarIntegradores(origem.Id))
        {
            var copia = new IntegradorFinanceiro(
                destino,
                contas[integrador.ContaBancaria.Id],
                new String1000(integrador.TokenAcesso.Valor),
                integrador.IntegracaoExterna,
                integrador.Ambiente);

            m_Repositorio.Incluir(copia);
            mapa[integrador.Id] = copia;
        }
        return mapa;
    }

    private void CopiarIntegracoesPorFormaPagamento(Evento origem, Evento destino,
        Dictionary<int, IntegradorFinanceiro> integradores, Dictionary<int, FormaPagamento> formas)
    {
        foreach (var integracao in m_Repositorio.ListarIntegracoesPorFormaPagamento(origem.Id))
        {
            m_Repositorio.Incluir(new IntegracaoFinanceiraPorFormaPag(
                destino,
                integradores[integracao.Integrador.Id],
                formas[integracao.FormaPagamento.Id]));
        }
    }

    private void CopiarModelosMensagem(Evento origem, Evento destino)
    {
        foreach (var modelo in m_Repositorio.ListarModelosMensagem(origem.Id))
        {
            ModeloMensagemNotificacao copia;
            switch (modelo)
            {
                case ModeloMensagemEmail email:
                    var copiaEmail = new ModeloMensagemEmail(destino, email.Tipo, new String200(email.Nome.Valor),
                        new String200(email.Assunto.Valor), new StringClob(email.Mensagem.Valor));
                    foreach (var anexo in email.Anexos)
                        copiaEmail.IncluirAnexo(CopiarAnexo(anexo));
                    copia = copiaEmail;
                    break;

                case ModeloMensagemWhatsapp whatsapp:
                    var copiaWhatsapp = new ModeloMensagemWhatsapp(destino, whatsapp.Tipo,
                        new String200(whatsapp.Nome.Valor), new String200(whatsapp.NomeTemplate.Valor),
                        new String100(whatsapp.IdiomaTemplate.Valor));
                    if (whatsapp.Anexo != null)
                        copiaWhatsapp.DefinirAnexo(CopiarAnexo(whatsapp.Anexo));
                    copia = copiaWhatsapp;
                    break;

                default:
                    throw new NotSupportedException(
                        $"Tipo de modelo de mensagem não suportado na cópia: {modelo.GetType().Name}.");
            }

            copia.Ativo = modelo.Ativo;
            m_Repositorio.Incluir(copia);
        }
    }

    // Cada anexo ganha seu próprio arquivo: o mapeamento remove o arquivo junto com o anexo.
    private static AnexoModeloMensagem CopiarAnexo(AnexoModeloMensagem anexo) =>
        new(new String200(anexo.NomeArquivo.Valor),
            new ArquivoBinario((byte[])anexo.Arquivo.Arquivo.Clone(), anexo.Arquivo.Tipo));
}
