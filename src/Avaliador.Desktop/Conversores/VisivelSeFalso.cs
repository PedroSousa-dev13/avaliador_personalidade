using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Avaliador.Desktop;

/// <summary>Converte bool em Visibility (false = visivel). Inverso de VisivelSeVerdadeiro.</summary>
public sealed class VisivelSeFalso : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is not Visibility.Visible;
}