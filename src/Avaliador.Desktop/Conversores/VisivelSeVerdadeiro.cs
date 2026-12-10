using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Avaliador.Desktop;

/// <summary>Converte bool em Visibility (true = visivel).</summary>
public sealed class VisivelSeVerdadeiro : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is Visibility.Visible;
}