using Avaliador.Aplicacao;

namespace Avaliador.Desktop.ViewModels;

/// <summary>
/// Casco da aplicacao: guarda o servico e troca a vista atual.
/// O MainWindow associa um DataTemplate por tipo de view model.
/// </summary>
public sealed class ShellViewModel : BaseObservavel
{
    private readonly ServicoAvaliador _servico;
    private object _vistaAtual = new object();

    public ShellViewModel(ServicoAvaliador servico)
    {
        _servico = servico;
        MostrarInicio();
    }

    public object VistaAtual
    {
        get => _vistaAtual;
        private set => Definir(ref _vistaAtual, value);
    }

    public void MostrarInicio() =>
        VistaAtual = new InicioViewModel(_servico, this);

    public void MostrarQuestionario(string bateriaId)
    {
        var sessao = _servico.Iniciar(bateriaId);
        _servico.SalvarSessao();
        VistaAtual = new QuestionarioViewModel(_servico, sessao, this);
    }

    public void RetomarQuestionario()
    {
        if (_servico.TentarRetomar(out var sessao))
            VistaAtual = new QuestionarioViewModel(_servico, sessao, this);
        else
            MostrarInicio();
    }

    public void MostrarRelatorio()
    {
        var relatorio = _servico.Concluir();
        _servico.LimparSessao();
        VistaAtual = new RelatorioViewModel(relatorio, this);
    }
}