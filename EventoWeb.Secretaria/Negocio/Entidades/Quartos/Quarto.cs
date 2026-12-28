using EventoWeb.Comum.Negocio.Entidades;

namespace EventoWeb.Secretaria.Negocio.Entidades.Quartos
{
    public class Quarto : Entidade
    {
        private String m_Nome;
        private Evento m_Evento;
        private int? m_Capacidade;
        private IList<QuartoInscrito> m_Inscritos;

        public Quarto(Evento evento, string nome, Boolean ehFamilia, EnumSexoQuarto sexo)
        {
            m_Inscritos = new List<QuartoInscrito>();
            Nome = nome;
            Evento = evento;
            AtribuirSexoEEhFamilia(ehFamilia, sexo);
        }

        protected Quarto() { }

        public virtual Evento Evento
        {
            get { return m_Evento; }
            protected set
            {
                m_Evento = value ?? throw new ArgumentException("Evento não pode ser nulo", nameof(Evento));
            }
        }

        public virtual string Nome
        {
            get { return m_Nome; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome do quarto não pode ser vazio.");

                if (value.Length > 100)
                    throw new ArgumentException("O nome do quarto não pode ter mais de 100 caracteres.");

                m_Nome = value;
            }
        }

        public virtual int? Capacidade
        {
            get { return m_Capacidade; }
            set
            {
                if (value != null && value <= 0)
                    throw new ArgumentException("A capacidade informada deve ser maior que zero.");

                if (value != null && value < m_Inscritos.Count)
                    throw new ArgumentException(
                        $"Há {m_Inscritos.Count} pessoa(s) neste quarto. Mova alguém antes de reduzir a capacidade.");

                m_Capacidade = value;
            }
        }

        public virtual Boolean EhFamilia { get; protected set; }

        public virtual EnumSexoQuarto Sexo { get; protected set; }


        public virtual IEnumerable<QuartoInscrito> Inscritos { get { return m_Inscritos; } }

        public virtual void AtribuirSexoEEhFamilia(bool ehFamilia, EnumSexoQuarto sexo)
        {
            if (!ehFamilia && sexo == EnumSexoQuarto.Misto)
                throw new ArgumentException("Somente quarto família pode ter o sexo misto.");

            if (m_Inscritos.Any(x => !AceitaSexoDe(x.Inscricao, sexo)))
                throw new ArgumentException("Há pessoas neste quarto que não são do sexo escolhido. Mova-as antes de alterar.");

            EhFamilia = ehFamilia;
            Sexo = sexo;
        }

        /// <summary>Crianças podem ficar em quarto de outro sexo, junto com o responsável.</summary>
        public virtual bool AceitaSexoDe(Inscricao inscrito) => AceitaSexoDe(inscrito, Sexo);

        private static bool AceitaSexoDe(Inscricao inscrito, EnumSexoQuarto sexo) =>
            sexo == EnumSexoQuarto.Misto ||
            inscrito is InscricaoInfantil ||
            (int?)inscrito.Pessoa.Sexo == (int)sexo;

        public virtual bool TemVagasPara(int pessoas) =>
            Capacidade == null || m_Inscritos.Count + pessoas <= Capacidade.Value;

        public virtual void AdicionarInscrito(Inscricao inscrito, Boolean ehCoordenador = false)
        {
            if (!inscrito.Evento.Equals(Evento))
                throw new ArgumentException("A inscrição não é do mesmo evento do quarto.");

            if (!AceitaSexoDe(inscrito))
                throw new ArgumentException("O inscrito não é do mesmo sexo definido para o quarto.");

            if (!TemVagasPara(1))
                throw new ArgumentException("Não é possível incluir mais participantes neste quarto.");

            m_Inscritos.Add(new QuartoInscrito(this, inscrito, ehCoordenador));
        }

        public virtual void RemoverInscrito(QuartoInscrito inscrito)
        {
            if (!m_Inscritos.Remove(inscrito))
                throw new ArgumentException("Não existe este inscrito no quarto.");
        }

        public virtual void RemoverTodosInscritos()
        {
            m_Inscritos.Clear();
        }
    }
}
