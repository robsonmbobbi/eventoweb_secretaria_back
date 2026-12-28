using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Secretaria.Negocio.Entidades.Quartos;

namespace EventoWeb.Secretaria.Negocio.Servicos.Quartos
{
    /// <summary>
    /// Distribui, do zero, as inscrições que dormem no evento por todos os quartos.
    /// Quem não tem quarto compatível, ou vaga, fica de fora e a divisão continua.
    /// </summary>
    /// <param name="evento">Evento dos quartos e das inscrições.</param>
    /// <param name="idadeMaximaComResponsavel">
    /// Até esta idade, na data do evento, a criança vai com o responsável para um quarto família.
    /// </param>
    public class DivisaoAutomaticaInscricoesPorQuarto(Evento evento, int idadeMaximaComResponsavel)
    {
        private sealed record Familia(Inscricao Responsavel, List<InscricaoInfantil> Criancas)
        {
            public int Tamanho => Criancas.Count + 1;

            public bool TodosDoMesmoSexo =>
                Responsavel.Pessoa.Sexo != null && Criancas.All(x => x.Pessoa.Sexo == Responsavel.Pessoa.Sexo);
        }

        public void Dividir(IList<Quarto> quartos, IEnumerable<Inscricao> inscricoes)
        {
            foreach (var quarto in quartos)
                quarto.RemoverTodosInscritos();

            var restantes = inscricoes.ToList();
            var familias = SepararFamilias(restantes);

            DividirGeral(quartos.Where(x => !x.EhFamilia).ToList(), restantes);
            DividirFamilias(quartos.Where(x => x.EhFamilia).ToList(), familias);
        }

        /// <summary>Tira de <paramref name="inscricoes"/> as crianças pequenas e os responsáveis por elas.</summary>
        private List<Familia> SepararFamilias(List<Inscricao> inscricoes)
        {
            // Só pode ser responsável no quarto quem também está sendo distribuído.
            var adultos = inscricoes.Where(x => x is not InscricaoInfantil).ToList();
            var criancas = inscricoes
                .OfType<InscricaoInfantil>()
                .Where(x => Idade(x) <= idadeMaximaComResponsavel)
                .ToList();

            var familias = new List<Familia>();
            foreach (var crianca in criancas)
            {
                inscricoes.Remove(crianca);

                var responsaveis = adultos
                    .Where(x => x.Equals(crianca.InscricaoResponsavel1) || x.Equals(crianca.InscricaoResponsavel2))
                    .OrderByDescending(x => x.Pessoa.Sexo == crianca.Pessoa.Sexo)
                    .ThenByDescending(x => x.Equals(crianca.InscricaoResponsavel1))
                    .ToList();
                if (responsaveis.Count == 0)
                    continue;

                var responsavel = responsaveis[0];
                var familia = familias.FirstOrDefault(x => x.Responsavel.Equals(responsavel));
                if (familia == null)
                {
                    familia = new Familia(responsavel, []);
                    familias.Add(familia);
                    inscricoes.Remove(responsavel);
                }

                familia.Criancas.Add(crianca);
            }

            return familias;
        }

        /// <summary>Uma pessoa por quarto em cada volta, para misturar idades e cidades.</summary>
        private void DividirGeral(List<Quarto> quartos, List<Inscricao> inscricoes)
        {
            foreach (var grupo in inscricoes.Where(x => x.Pessoa.Sexo != null).GroupBy(x => x.Pessoa.Sexo!.Value))
            {
                var disponiveis = quartos.Where(x => (int)x.Sexo == (int)grupo.Key).ToList();
                var indice = 0;

                foreach (var inscrito in grupo.OrderBy(Idade).ThenBy(x => x.Pessoa.Cidade?.Valor))
                {
                    if (disponiveis.Count == 0)
                        break;

                    var quarto = disponiveis[indice];
                    quarto.AdicionarInscrito(inscrito);

                    // Ao retirar o quarto lotado, o próximo passa a ocupar o mesmo índice.
                    if (quarto.TemVagasPara(1))
                        indice++;
                    else
                        disponiveis.RemoveAt(indice);

                    if (indice >= disponiveis.Count)
                        indice = 0;
                }
            }
        }

        /// <summary>Cada família vai inteira para um único quarto; as maiores escolhem primeiro.</summary>
        private static void DividirFamilias(List<Quarto> quartos, List<Familia> familias)
        {
            foreach (var familia in familias.OrderByDescending(x => x.Tamanho))
            {
                var comVaga = quartos.Where(x => x.TemVagasPara(familia.Tamanho)).ToList();

                var quarto = familia.TodosDoMesmoSexo
                    ? comVaga.FirstOrDefault(x => (int)x.Sexo == (int)familia.Responsavel.Pessoa.Sexo!.Value)
                    : null;
                quarto ??= comVaga.FirstOrDefault(x => x.Sexo == EnumSexoQuarto.Misto);

                if (quarto == null)
                    continue;

                quarto.AdicionarInscrito(familia.Responsavel);
                foreach (var crianca in familia.Criancas)
                    quarto.AdicionarInscrito(crianca);
            }
        }

        private int? Idade(Inscricao inscricao) =>
            inscricao.Pessoa.DataNascimento?.CalcularIdadeEmAnos(evento.PeriodoRealizacaoEvento.DataInicial);
    }
}
