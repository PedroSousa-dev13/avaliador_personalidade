using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Avaliador.Desktop.ViewModels;

/// <summary>Base com INotifyPropertyChanged para as view models.</summary>
public class BaseObservavel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void AoMudar([CallerMemberName] string? propriedade = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propriedade));

    protected bool Definir<T>(ref T campo, T valor, [CallerMemberName] string? propriedade = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        AoMudar(propriedade);
        return true;
    }
}