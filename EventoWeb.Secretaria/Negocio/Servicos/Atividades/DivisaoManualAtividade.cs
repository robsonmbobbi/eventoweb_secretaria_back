using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Negocio.Servicos.Atividades
{
    /// <summary>
    /// Ajuste manual da divisão. Valida tudo antes de alterar qualquer divisão.
    /// Sem coordenador em alguma divisão, só é possível definir coordenadores e remover pessoas.
    /// </summary>
    public class DivisaoManualAtividade(Atividade atividade)
    {
        public void Incluir(DivisaoAtividade divisao, Inscricao inscricao)
        {
            ValidacaoCoordenacao.Validar(atividade);
            ValidarNova(inscricao);
            divisao.AdicionarParticipante(inscricao);
        }

        /// <summary>O coordenador continua coordenador na divisão de destino.</summary>
        public void Mover(DivisaoAtividade origem, DivisaoAtividade destino, Inscricao inscricao)
        {
            if (origem.Equals(destino))
                throw new Exception("Escolha uma divisão diferente da atual.");

            var naOrigem = ObterNaDivisao(origem, inscricao);

            if (naOrigem.EhCoordenador)
            {
                destino.AdicionarCoordenador(inscricao);
            }
            else
            {
                ValidacaoCoordenacao.Validar(atividade);
                destino.AdicionarParticipante(inscricao);
            }

            origem.RemoverParticipante(naOrigem);
        }

        public void Remover(DivisaoAtividade divisao, Inscricao inscricao) =>
            divisao.RemoverParticipante(ObterNaDivisao(divisao, inscricao));

        /// <summary>Quem ainda não está em nenhuma divisão entra já como coordenador.</summary>
        public void DefinirCoordenador(DivisaoAtividade divisao, Inscricao inscricao, bool ehCoordenador)
        {
            if (ehCoordenador && divisao.Obter(inscricao) == null)
            {
                ValidarNova(inscricao);
                divisao.AdicionarCoordenador(inscricao);
            }
            else
            {
                divisao.DefinirCoordenacao(ObterNaDivisao(divisao, inscricao), ehCoordenador);
            }
        }

        private void ValidarNova(Inscricao inscricao)
        {
            if (inscricao.Situacao != EnumSituacaoInscricao.Aceita)
                throw new Exception($"A inscrição de {Nome(inscricao)} não está aceita.");

            var atual = atividade.ObterDivisaoDe(inscricao);
            if (atual != null)
                throw new Exception($"{Nome(inscricao)} já está em {atual.Nome}.");
        }

        private static DivisaoAtividadeParticipante ObterNaDivisao(DivisaoAtividade divisao, Inscricao inscricao) =>
            divisao.Obter(inscricao) ?? throw new Exception($"{Nome(inscricao)} não está mais em {divisao.Nome}.");

        private static string Nome(Inscricao inscricao) => inscricao.Pessoa.Nome.Valor;
    }
}
