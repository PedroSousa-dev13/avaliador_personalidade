using System.Globalization;
using System.Windows.Data;

namespace Avaliador.Desktop;

/// <summary>Converte texto para maiusculas (usado nos chips de faixa).</summary>
public sealed class Maiusculas : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string s && !string.IsNullOrWhiteSpace(s) ? s.ToUpperInvariant() : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}