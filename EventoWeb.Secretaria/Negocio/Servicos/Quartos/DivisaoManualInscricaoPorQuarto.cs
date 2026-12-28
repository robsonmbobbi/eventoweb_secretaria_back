using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Negocio.Servicos.Quartos
{
    /// <summary>
    /// Ajuste manual da divisão. Recebe uma ou mais inscrições (a família junta) e valida
    /// todas antes de alterar qualquer quarto.
    /// </summary>
    /// <param name="quartos">Todos os quartos do evento.</param>
    public class DivisaoManualInscricaoPorQuarto(IEnumerable<Quarto> quartos)
    {
        public void Incluir(Quarto quarto, IReadOnlyCollection<Inscricao> inscricoes)
        {
            foreach (var inscricao in inscricoes)
            {
                var atual = quartos.FirstOrDefault(x => EstaNoQuarto(x, inscricao));
                if (atual != null)
                    throw new Exception($"{Nome(inscricao)} já está em {atual.Nome}.");
            }

            ValidarEntrada(quarto, inscricoes);

            foreach (var inscricao in inscricoes)
                quarto.AdicionarInscrito(inscricao);
        }

        /// <summary>Quem muda de quarto deixa de ser coordenador.</summary>
        public void Mover(Quarto origem, Quarto destino, IReadOnlyCollection<Inscricao> inscricoes)
        {
            if (origem.Equals(destino))
                throw new Exception("Escolha um quarto diferente do atual.");

            var naOrigem = inscricoes.Select(x => ObterNoQuarto(origem, x)).ToList();

            foreach (var inscricao in inscricoes)
                if (EstaNoQuarto(destino, inscricao))
                    throw new Exception($"{Nome(inscricao)} já está em {destino.Nome}.");

            ValidarEntrada(destino, inscricoes);

            foreach (var inscrito in naOrigem)
            {
                origem.RemoverInscrito(inscrito);
                destino.AdicionarInscrito(inscrito.Inscricao);
            }
        }

        public void Remover(Quarto quarto, IReadOnlyCollection<Inscricao> inscricoes)
        {
            foreach (var inscrito in inscricoes.Select(x => ObterNoQuarto(quarto, x)).ToList())
                quarto.RemoverInscrito(inscrito);
        }

        public void DefinirCoordenador(Quarto quarto, Inscricao inscricao, bool ehCoordenador)
        {
            if (ehCoordenador && inscricao is InscricaoInfantil)
                throw new Exception("Uma criança não pode ser coordenadora de quarto.");

            ObterNoQuarto(quarto, inscricao).EhCoordenador = ehCoordenador;
        }

        private static void ValidarEntrada(Quarto quarto, IReadOnlyCollection<Inscricao> inscricoes)
        {
            foreach (var inscricao in inscricoes)
            {
                if (!inscricao.Evento.Equals(quarto.Evento))
                    throw new Exception($"A inscrição de {Nome(inscricao)} é de outro evento.");

                if (inscricao.Situacao != EnumSituacaoInscricao.Aceita || !inscricao.DormeEvento)
                    throw new Exception($"{Nome(inscricao)} não tem inscrição aceita para dormir no evento.");

                if (!quarto.AceitaSexoDe(inscricao))
                    throw new Exception(inscricao.Pessoa.Sexo == null
                        ? $"{Nome(inscricao)} está sem sexo informado na inscrição e só pode ficar em quarto misto."
                        : $"{Nome(inscricao)} não pode ficar em {quarto.Nome}, que é um quarto " +
                          (quarto.Sexo == EnumSexoQuarto.Masculino ? "masculino." : "feminino."));
            }

            if (!quarto.TemVagasPara(inscricoes.Count))
            {
                var vagas = quarto.Capacidade!.Value - quarto.Inscritos.Count();
                throw new Exception(vagas <= 0
                    ? $"{quarto.Nome} está lotado. Escolha outro quarto."
                    : $"{quarto.Nome} tem {vagas} vaga(s) e são necessárias {inscricoes.Count}.");
            }
        }

        private static bool EstaNoQuarto(Quarto quarto, Inscricao inscricao) =>
            quarto.Inscritos.Any(x => x.Inscricao.Equals(inscricao));

        private static QuartoInscrito ObterNoQuarto(Quarto quarto, Inscricao inscricao) =>
            quarto.Inscritos.FirstOrDefault(x => x.Inscricao.Equals(inscricao)) ??
            throw new Exception($"{Nome(inscricao)} não está mais em {quarto.Nome}.");

        private static string Nome(Inscricao inscricao) => inscricao.Pessoa.Nome.Valor;
    }
}
