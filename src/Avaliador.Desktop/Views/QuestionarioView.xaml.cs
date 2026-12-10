using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using IInputElement = System.Windows.IInputElement;

namespace Avaliador.Desktop.Views;

public partial class QuestionarioView : UserControl
{
    private ViewModels.QuestionarioViewModel? _vm;

    public QuestionarioView()
    {
        InitializeComponent();

        DataContextChanged += (_, _) =>
        {
            if (_vm is not null) _vm.PropertyChanged -= AoMudarPropriedade;
            _vm = DataContext as ViewModels.QuestionarioViewModel;
            if (_vm is not null)
            {
                _vm.PropertyChanged += AoMudarPropriedade;
                AtualizarLarguraProgresso(animar: false);
                ReproduzirEntradaPergunta();
            }
        };

        Loaded += (_, _) => AtualizarLarguraProgresso(animar: false);
        TrilhaProgresso.SizeChanged += (_, _) => AtualizarLarguraProgresso(animar: false);
    }

    /// <summary>Teclas 1-5 respondem; seta esquerda volta um item.</summary>
    private void AoPrecionarTecla(object sender, KeyEventArgs e)
    {
        if (DataContext is not ViewModels.QuestionarioViewModel vm) return;

        var valor = e.Key switch
        {
            Key.D1 or Key.NumPad1 => 1,
            Key.D2 or Key.NumPad2 => 2,
            Key.D3 or Key.NumPad3 => 3,
            Key.D4 or Key.NumPad4 => 4,
            Key.D5 or Key.NumPad5 => 5,
            _ => (int?)null
        };

        if (valor is not null)
        {
            vm.Responder(valor.Value);
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Left)
        {
            vm.ComandoAnterior.Execute(null);
            e.Handled = true;
        }
    }

    /// <summary>
    /// Clique num cartao de resposta. O ListBox ignora cliques em itens ja
    /// selecionados (sem SelectionChanged, o binding nunca escreveria de volta),
    /// por isso a resposta e explicita: o clique responde sempre — inclusive
    /// quando o mesmo valor ja foi escolhido na pergunta anterior.
    /// </summary>
    private void AoClicarOpcao(object sender, MouseButtonEventArgs e)
    {
        if (sender is not ListBoxItem { DataContext: ViewModels.OpcaoResposta opcao }) return;
        if (DataContext is not ViewModels.QuestionarioViewModel vm) return;

        // suprime a selecao por rato do ListBox: o destaque e controlado pelo VM
        e.Handled = true;

        // o clique suprime a toma de foco do ListBoxItem: garante-a aqui para
        // as teclas 1-5 continuarem a chegar ao UserControl
        Keyboard.Focus(sender as IInputElement);

        vm.Responder(opcao.Valor);
    }

    private void AoMudarPropriedade(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ViewModels.QuestionarioViewModel.Progresso) or
            nameof(ViewModels.QuestionarioViewModel.ProgressoPercentual))
        {
            AtualizarLarguraProgresso(animar: true);
        }

        if (e.PropertyName == nameof(ViewModels.QuestionarioViewModel.TextoPergunta))
            ReproduzirEntradaPergunta();
    }

    /// <summary>Largura da barra de progresso conforme o VM, com transicao suave.</summary>
    private void AtualizarLarguraProgresso(bool animar)
    {
        if (_vm is null || PreenchimentoProgresso is null) return;

        var total = TrilhaProgresso.ActualWidth;
        if (total <= 0)
        {
            PreenchimentoProgresso.Width = 0;
            return;
        }

        var alvo = total * _vm.Progresso / 100.0;

        if (!animar)
        {
            PreenchimentoProgresso.BeginAnimation(WidthProperty, null);
            PreenchimentoProgresso.Width = alvo;
            return;
        }

        var de = PreenchimentoProgresso.Width;
        PreenchimentoProgresso.Width = alvo; // valor final (base da animacao)
        var animacao = new DoubleAnimation(de, alvo, new Duration(System.TimeSpan.FromMilliseconds(380)))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        PreenchimentoProgresso.BeginAnimation(WidthProperty, animacao);
    }

    /// <summary>Faz o cartao da pergunta entrar (fade + subida) a cada pergunta nova.</summary>
    private void ReproduzirEntradaPergunta()
    {
        if (CartaoPergunta is null) return;
        CartaoPergunta.BeginStoryboard(
            (System.Windows.Media.Animation.Storyboard)FindResource("EntradaPergunta"),
            HandoffBehavior.SnapshotAndReplace);
    }
}