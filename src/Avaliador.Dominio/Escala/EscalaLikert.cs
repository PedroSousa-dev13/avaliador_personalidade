namespace Avaliador.Dominio.Escala;

/// <summary>
/// Escala de resposta do IPIP: 1-5 ancorada em
/// "Very Inaccurate ... Very Accurate as a description of you".
/// </summary>
public static class EscalaLikert
{
    public const int Minimo = 1;
    public const int Maximo = 5;

    public static readonly string[] Ancoras =
    {
        "Muito impreciso",
        "Moderadamente impreciso",
        "Nem preciso nem impreciso",
        "Moderadamente preciso",
        "Muito preciso"
    };

    public static string Descricao(int valor) =>
        valor is >= Minimo and <= Maximo
            ? Ancoras[valor - Minimo]
            : throw new ArgumentOutOfRangeException(nameof(valor), valor, "resposta fora de 1-5");

    public static bool Valida(int valor) => valor is >= Minimo and <= Maximo;
}