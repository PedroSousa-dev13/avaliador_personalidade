using System.Globalization;
using System.Windows.Data;

namespace Avaliador.Desktop;

/// <summary>
/// Converte (valor 0-100, larguraTotal) na largura da barra preenchida.
/// Usado para as barras de pontuacao.
/// </summary>
public sealed class PercentagemParaLargura : IMultiValueConverter
{
public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
{
    var valor = ParaDouble(values.Length > 0 ? values[0] : null) ?? 0;
    var largura = ParaDouble(values.Length > 1 ? values[1] : null) ?? 0;
    return largura * Math.Clamp(valor, 0, 100) / 100.0;
}

/// <summary>
/// Aceita int/long/float/double/decimal (os view models expoem notas como int).
/// </summary>
private static double? ParaDouble(object? v) => v switch
{
    double d => d,
    int i => i,
    long l => l,
    float f => f,
    short s => s,
    decimal m => (double)m,
    _ => null
};

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}