using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Secretaria.Negocio.Entidades.Atividades
{
    /// <summary>Atividade do evento (salas de estudo, oficinas...), feita em uma ou mais divisões.</summary>
    public class Atividade : Entidade
    {
        /// <summary>Usados quando uma atividade de adultos não tem nenhum tipo gravado.</summary>
        private static readonly EnumTipoParticipante[] TIPOS_PADRAO =
            [EnumTipoParticipante.Participante, EnumTipoParticipante.ParticipanteTrabalhador];

        private IList<AtividadeTipoParticipante> m_TipoParticipantes;
        private IList<DivisaoAtividade> m_Divisoes;
        private String200 m_Nome;

        public Atividade(Evento evento, String200 nome, EnumTipoInscricao tipoInscricao,
            IReadOnlyCollection<EnumTipoParticipante> tiposParticipante)
        {
            m_TipoParticipantes = [];
            m_Divisoes = [];
            Evento = evento ?? throw new ArgumentNullException(nameof(evento));
            Nome = nome;
            AlterarPublico(tipoInscricao, tiposParticipante);
        }

        protected Atividade() { }

        public virtual Evento Evento { get; protected set; }

        public virtual String200 Nome
        {
            get => m_Nome;
            set => m_Nome = value ?? throw new ArgumentNullException(nameof(Nome));
        }

        public virtual EnumTipoInscricao TipoInscricao { get; protected set; }
        public virtual IEnumerable<AtividadeTipoParticipante> TipoParticipantes => m_TipoParticipantes;
        public virtual IEnumerable<DivisaoAtividade> Divisoes => m_Divisoes;

        /// <summary>Tipos de participante aceitos; vazio na atividade infantil.</summary>
        public virtual IReadOnlyList<EnumTipoParticipante> TiposAceitos =>
            TipoInscricao == EnumTipoInscricao.Infantil ? [] :
            m_TipoParticipantes.Count == 0 ? TIPOS_PADRAO :
            [.. m_TipoParticipantes.Select(x => x.TipoParticipante).Order()];

        public virtual IReadOnlyList<DivisaoAtividade> DivisoesSemCoordenador =>
            [.. m_Divisoes.Where(x => !x.Coordenadores.Any())];

        /// <summary>Define quem participa. Recusa a mudança se deixar de fora quem já está em uma divisão.</summary>
        public virtual void AlterarPublico(
            EnumTipoInscricao tipoInscricao, IReadOnlyCollection<EnumTipoParticipante> tiposParticipante)
        {
            var tipos = tipoInscricao == EnumTipoInscricao.Infantil ? [] : tiposParticipante.Distinct().ToList();

            if (tipoInscricao == EnumTipoInscricao.Adulto && tipos.Count == 0)
                throw new ArgumentException("Escolha ao menos um tipo de participante.");

            if (m_Divisoes.SelectMany(x => x.ParticipantesNaoCoordenadores).Any(x => !Aceita(x.Inscricao, tipoInscricao, tipos)))
                throw new ArgumentException(
                    "Há pessoas nas divisões que deixariam de participar desta atividade. Remova-as antes de alterar.");

            TipoInscricao = tipoInscricao;

            foreach (var tipo in m_TipoParticipantes.Where(x => !tipos.Contains(x.TipoParticipante)).ToList())
                m_TipoParticipantes.Remove(tipo);

            foreach (var tipo in tipos.Where(x => m_TipoParticipantes.All(t => t.TipoParticipante != x)).ToList())
                m_TipoParticipantes.Add(new AtividadeTipoParticipante(this, tipo));
        }

        public virtual bool AceitaParticipante(Inscricao inscricao) => Aceita(inscricao, TipoInscricao, TiposAceitos);

        public virtual void AdicionarDivisao(DivisaoAtividade divisao)
        {
            if (divisao.Atividade != this)
                throw new ArgumentException("A divisão é de outra atividade.");

            m_Divisoes.Add(divisao);
        }

        public virtual void RemoverDivisao(DivisaoAtividade divisao)
        {
            if (!m_Divisoes.Remove(divisao))
                throw new ArgumentException("Esta divisão não é desta atividade.");
        }

        public virtual DivisaoAtividade ObterDivisao(int idDivisao) =>
            m_Divisoes.FirstOrDefault(x => x.Id == idDivisao) ??
            throw new Exception("Esta divisão não existe mais. Atualize a tela.");

        /// <summary>Divisão em que a pessoa está, como participante ou coordenador; null se em nenhuma.</summary>
        public virtual DivisaoAtividade? ObterDivisaoDe(Inscricao inscricao) =>
            m_Divisoes.FirstOrDefault(x => x.Obter(inscricao) != null);

        private static bool Aceita(
            Inscricao inscricao, EnumTipoInscricao tipoInscricao, IEnumerable<EnumTipoParticipante> tipos) =>
            tipoInscricao == EnumTipoInscricao.Infantil
                ? inscricao is InscricaoInfantil
                : inscricao is InscricaoParticipante { Tipo: { } tipo } && tipos.Contains(tipo);
    }
}
