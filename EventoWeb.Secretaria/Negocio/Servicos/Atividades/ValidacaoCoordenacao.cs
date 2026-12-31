using EventoWeb.Secretaria.Negocio.Entidades.Atividades;

namespace EventoWeb.Secretaria.Negocio.Servicos.Atividades
{
    internal static class ValidacaoCoordenacao
    {
        /// <summary>Os participantes só são divididos depois que toda divisão tem coordenador.</summary>
        public static void Validar(Atividade atividade)
        {
            var semCoordenador = atividade.DivisoesSemCoordenador;
            if (semCoordenador.Count > 0)
                throw new Exception(
                    $"Defina um coordenador em cada divisão antes de dividir, alocar ou mover participantes. Falta em: {string.Join(", ", semCoordenador.Select(x => x.Nome))}.");
        }
    }
}
