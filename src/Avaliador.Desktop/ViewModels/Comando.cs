using System.Windows.Input;

namespace Avaliador.Desktop.ViewModels;

/// <summary>ICommand minimalista (sem dependencias externas).</summary>
public sealed class Comando : ICommand
{
    private readonly Action<object?> _executar;
    private readonly Func<object?, bool>? _pode;

    public Comando(Action<object?> executar, Func<object?, bool>? pode = null)
    {
        _executar = executar;
        _pode = pode;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parametro) => _pode?.Invoke(parametro) ?? true;

    public void Execute(object? parametro) => _executar(parametro);

    public void LevantarCanExecute() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}