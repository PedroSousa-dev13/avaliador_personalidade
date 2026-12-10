using System.IO;
using System.Windows;
using Avaliador.Aplicacao;
using Avaliador.Desktop.ViewModels;

namespace Avaliador.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var caminho = Path.Combine(AppContext.BaseDirectory, "Dados", "instrumentos.json");
        var servico = new ServicoAvaliador(caminho);
        var shell = new ShellViewModel(servico);

        var janela = new MainWindow { DataContext = shell };
        janela.Show();
    }
}