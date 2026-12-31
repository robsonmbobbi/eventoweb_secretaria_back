using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Secretaria.Negocio.Entidades.Atividades
{
    /// <summary>
    /// Sala, turma ou oficina de uma atividade. As vagas e o número par valem só para os participantes:
    /// o coordenador não ocupa vaga e pode ser de qualquer idade ou tipo.
    /// </summary>
    public class DivisaoAtividade : Entidade
    {
        private Atividade m_Atividade;
        private string m_Nome;
        private IList<DivisaoAtividadeParticipante> m_Participantes;
        private IntervaloInteiroPositivo? m_FaixaEtaria;

        public DivisaoAtividade(Atividade atividade, string nome)
        {
            m_Participantes = [];
            m_Atividade = atividade ?? throw new ArgumentNullException(nameof(atividade));
            Nome = nome;
        }

        protected DivisaoAtividade() { }

        public virtual Atividade Atividade => m_Atividade;

        public virtual string Nome
        {
            get => m_Nome;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome da divisão não pode ser vazio.");

                if (value.Length > 200)
                    throw new ArgumentException("O nome da divisão não pode ter mais de 200 caracteres.");

                m_Nome = value;
            }
        }

        /// <summary>Coordenadores e participantes.</summary>
        public virtual IEnumerable<DivisaoAtividadeParticipante> Participantes => m_Participantes;

        public virtual IEnumerable<DivisaoAtividadeParticipante> Coordenadores =>
            m_Participantes.Where(x => x.EhCoordenador);

        public virtual IEnumerable<DivisaoAtividadeParticipante> ParticipantesNaoCoordenadores =>
            m_Participantes.Where(x => !x.EhCoordenador);

        /// <summary>Nula quando aceita todas as idades.</summary>
        public virtual IntervaloInteiroPositivo? FaixaEtaria
        {
            get => m_FaixaEtaria;
            set
            {
                if (ParticipantesNaoCoordenadores.Any(x => !DentroDaFaixa(x.Inscricao, value)))
                    throw new ArgumentException(
                        "Há participantes nesta divisão fora da nova faixa etária. Mova-os antes de alterar.");

                m_FaixaEtaria = value;
            }
        }

        public virtual bool DeveSerParNumeroTotalParticipantes { get; protected set; }

        /// <summary>Vagas para participantes; nulo quando não há limite.</summary>
        public virtual int? NumeroTotalParticipantes { get; protected set; }

        public virtual void DefinirVagas(int? vagas, bool deveSerPar)
        {
            if (vagas <= 0)
                throw new ArgumentException("O número de vagas deve ser maior que zero.");

            if (deveSerPar && vagas % 2 != 0 && vagas != null)
                throw new ArgumentException("O número de vagas deve ser par.");

            var ocupadas = ParticipantesNaoCoordenadores.Count();
            if (vagas < ocupadas)
                throw new ArgumentException(
                    $"Há {ocupadas} participante(s) nesta divisão. Mova alguém antes de reduzir as vagas.");

            NumeroTotalParticipantes = vagas;
            DeveSerParNumeroTotalParticipantes = deveSerPar;
        }

        public virtual bool TemVaga =>
            NumeroTotalParticipantes == null || ParticipantesNaoCoordenadores.Count() < NumeroTotalParticipantes;

        public virtual bool AceitaIdadeDe(Inscricao inscricao) => DentroDaFaixa(inscricao, m_FaixaEtaria);

        public virtual DivisaoAtividadeParticipante? Obter(Inscricao inscricao) =>
            m_Participantes.FirstOrDefault(x => x.Inscricao.Equals(inscricao));

        public virtual void AdicionarParticipante(Inscricao inscricao)
        {
            ValidarInclusao(inscricao);
            ValidarParticipante(inscricao);
            m_Participantes.Add(new DivisaoAtividadeParticipante(this, inscricao, false));
        }

        public virtual void AdicionarCoordenador(Inscricao inscricao)
        {
            ValidarInclusao(inscricao);
            ValidarCoordenador(inscricao);
            m_Participantes.Add(new DivisaoAtividadeParticipante(this, inscricao, true));
        }

        /// <summary>Quem deixa a coordenação passa a ocupar uma vaga e precisa atender às regras da divisão.</summary>
        public virtual void DefinirCoordenacao(DivisaoAtividadeParticipante participante, bool ehCoordenador)
        {
            if (participante.EhCoordenador == ehCoordenador)
                return;

            if (ehCoordenador)
                ValidarCoordenador(participante.Inscricao);
            else
                ValidarParticipante(participante.Inscricao);

            participante.EhCoordenador = ehCoordenador;
        }

        public virtual void RemoverParticipante(DivisaoAtividadeParticipante participante)
        {
            if (!m_Participantes.Remove(participante))
                throw new ArgumentException("Esta pessoa não está nesta divisão.");
        }

        public virtual void RemoverTodosParticipantesNaoCoordenadores()
        {
            foreach (var participante in ParticipantesNaoCoordenadores.ToList())
                m_Participantes.Remove(participante);
        }

        /// <summary>Lança exceção se a pessoa não puder ocupar uma vaga desta divisão.</summary>
        public virtual void ValidarParticipante(Inscricao inscricao)
        {
            var nome = inscricao.Pessoa.Nome.Valor;

            if (!m_Atividade.AceitaParticipante(inscricao))
                throw new ArgumentException($"{nome} não é do público desta atividade.");

            if (!AceitaIdadeDe(inscricao))
                throw new ArgumentException($"{nome} está fora da faixa etária de {Nome}.");

            if (!TemVaga)
                throw new ArgumentException($"{Nome} não tem vaga. Escolha outra divisão.");
        }

        private static void ValidarCoordenador(Inscricao inscricao)
        {
            if (inscricao is InscricaoInfantil)
                throw new ArgumentException("Uma criança não pode ser coordenadora.");
        }

        private void ValidarInclusao(Inscricao inscricao)
        {
            if (!inscricao.Evento.Equals(m_Atividade.Evento))
                throw new ArgumentException("A inscrição não é do mesmo evento da atividade.");

            if (Obter(inscricao) != null)
                throw new ArgumentException($"{inscricao.Pessoa.Nome.Valor} já está em {Nome}.");
        }

        private bool DentroDaFaixa(Inscricao inscricao, IntervaloInteiroPositivo? faixa)
        {
            if (faixa == null)
                return true;

            var idade = inscricao.Pessoa.DataNascimento?.CalcularIdadeEmAnos(
                m_Atividade.Evento.PeriodoRealizacaoEvento.DataInicial);
            return idade >= faixa.Minimo && idade <= faixa.Maximo;
        }
    }
}
