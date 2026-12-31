using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Negocio.Servicos.Atividades
{
    /// <summary>
    /// Refaz os participantes de todas as divisões da atividade e mantém os coordenadores.
    /// Quem não tem divisão compatível, ou vaga, fica de fora e a divisão continua.
    /// </summary>
    public class DivisaoAutomaticaAtividades(Atividade atividade)
    {
        public void Dividir(IEnumerable<Inscricao> inscricoes)
        {
            var divisoes = atividade.Divisoes.ToList();
            if (divisoes.Count == 0)
                throw new Exception("Cadastre as divisões da atividade antes de dividir.");

            ValidacaoCoordenacao.Validar(atividade);

            foreach (var divisao in divisoes)
                divisao.RemoverTodosParticipantesNaoCoordenadores();

            var participantes = inscricoes
                .Where(x => atividade.AceitaParticipante(x) && atividade.ObterDivisaoDe(x) == null)
                .OrderBy(x => Idade(x) ?? int.MaxValue)
                .ThenBy(x => x.Pessoa.Cidade?.Valor)
                .ToList();

            foreach (var participante in participantes)
                EscolherDivisao(divisoes, participante)?.AdicionarParticipante(participante);

            AcertarNumeroPar(divisoes);
        }

        /// <summary>
        /// A menos ocupada entre as que têm a faixa etária da pessoa; se lotadas, entre as sem faixa.
        /// </summary>
        private static DivisaoAtividade? EscolherDivisao(IEnumerable<DivisaoAtividade> divisoes, Inscricao inscricao) =>
            divisoes
                .Where(x => x.TemVaga && x.AceitaIdadeDe(inscricao))
                .OrderByDescending(x => x.FaixaEtaria != null)
                .ThenBy(x => x.ParticipantesNaoCoordenadores.Count())
                .FirstOrDefault();

        /// <summary>
        /// Tira a última pessoa de cada divisão que devia ter número par e ficou ímpar. Ela vai para outra
        /// divisão na mesma situação, ou para uma sem essa regra; se nenhuma servir, fica sem divisão.
        /// </summary>
        private static void AcertarNumeroPar(List<DivisaoAtividade> divisoes)
        {
            foreach (var divisao in divisoes.Where(EstaImpar))
            {
                var ultimo = divisao.ParticipantesNaoCoordenadores.Last();
                var destino = divisoes
                    .Where(x => x != divisao && x.TemVaga && x.AceitaIdadeDe(ultimo.Inscricao) &&
                        (!x.DeveSerParNumeroTotalParticipantes || EstaImpar(x)))
                    .OrderByDescending(EstaImpar)
                    .ThenBy(x => x.ParticipantesNaoCoordenadores.Count())
                    .FirstOrDefault();

                divisao.RemoverParticipante(ultimo);
                destino?.AdicionarParticipante(ultimo.Inscricao);
            }
        }

        private static bool EstaImpar(DivisaoAtividade divisao) =>
            divisao.DeveSerParNumeroTotalParticipantes && divisao.ParticipantesNaoCoordenadores.Count() % 2 != 0;

        private int? Idade(Inscricao inscricao) =>
            inscricao.Pessoa.DataNascimento?.CalcularIdadeEmAnos(atividade.Evento.PeriodoRealizacaoEvento.DataInicial);
    }
}
