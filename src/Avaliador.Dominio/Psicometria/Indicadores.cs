namespace Avaliador.Dominio.Psicometria;

/// <summary>
/// Indicadores derivados. Nota: os percentis sao ILUSTRATIVOS
/// (CDF normal com media 50, dp 15) — nao sao normas calibradas.
/// </summary>
public static class Indicadores
{
    public static string Faixa(double nota) =>
        nota >= 67 ? "alta" : nota >= 34 ? "média" : "baixa";

    public static int PercentilIlustrativo(double nota)
    {
        var z = (nota - 50) / 15.0;
        var p = 0.5 * (1 + Erf(z / Math.Sqrt(2)));
        return (int)Math.Round(Math.Clamp(p * 100, 1, 99));
    }

    /// <summary>Aproximacao de Abramowitz & Stegun da funcao de erro.</summary>
    public static double Erf(double x)
    {
        var t = 1 / (1 + 0.3275911 * Math.Abs(x));
        var y = 1 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592)
            * t * Math.Exp(-x * x);
        return x >= 0 ? y : -y;
    }
}