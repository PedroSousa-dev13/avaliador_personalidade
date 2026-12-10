using System.Globalization;
using System.Windows.Data;

namespace Avaliador.Desktop;

/// <summary>Converte bool em bool invertido (true = desativado).
/// Usado para ativar/desativar botoes com base numa condicao negativa
/// (ex.: "Proxima" desativada na ultima pergunta).</summary>
public sealed class ActivadoSeFalso : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is not true;
}