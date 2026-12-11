using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Avaliador.Aplicacao;
using Avaliador.Desktop;
using Avaliador.Desktop.Controles;
using Avaliador.Desktop.ViewModels;
using Avaliador.Desktop.Views;

// Harness de UI headless (WPF sem mostrar janelas).
// Corre numa thread STA com um HwndSource fora do ecra (fonte de apresentacao
// real: bindings, DataTemplates e layout funcionam como na app), instancia as
// views reais a partir do arvore do MainWindow, percorre o questionario
// escrevendo na SelectedValue da ListBox e verifica navegacao, painel
// progressivo, relatorio e retoma de sessao.

var falhas = new List<string>();
var verificacoes = 0;

void Verificar(bool condicao, string descricao)
{
    verificacoes++;
    if (!condicao) falhas.Add(descricao);
}

string CaminhoJson = Path.Combine(AppContext.BaseDirectory, "Dados", "instrumentos.json");

string PastaEstado = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "AvaliadorPersonalidade");

// fonte de apresentacao fora do ecra (bindings/templates/layout reais)
HwndSource? _fonte = null;
Grid? _raizFonte = null;

var thread = new Thread(() => Trabalhar());
thread.SetApartmentState(ApartmentState.STA);
thread.Start();
thread.Join();

Console.WriteLine();
Console.WriteLine($"=== {verificacoes} verificacoes, {falhas.Count} falhas ===");
foreach (var f in falhas) Console.WriteLine($"FALHA: {f}");
Environment.Exit(falhas.Count == 0 ? 0 : 1);

// ---------------------------------------------------------------- harness

void Trabalhar()
{
    // recursos da app (App.xaml) sem correr a aplicacao. InitializeComponent aplica o
    // dicionario de recursos de App.xaml (pinceis, estilos, conversores) ao
    // Application.Current.Resources - sem isto o MainWindow nao encontra 'PincelFundo'.
    // OnStartup nao e chamado (nao ha Run), por isso a arrancada da app real nao dispara.
    var app = new App();
    app.InitializeComponent();

    // limpa estado anterior para determinismo
    if (Directory.Exists(PastaEstado)) Directory.Delete(PastaEstado, true);

    var servico = new ServicoAvaliador(CaminhoJson);
    var shell = new ShellViewModel(servico);

    // arvore real do MainWindow (ContentControl + DataTemplates + vistas)
    var janela = new MainWindow { DataContext = shell };
    var conteudo = (FrameworkElement)janela.Content;
    janela.Content = null; // o conteudo passa a viver na fonte headless
    // ao desligar da Window perde-se a heranca logica do DataContext, que o
    // ContentControl precisa para resolver Content="{Binding VistaAtual}"
    conteudo.DataContext = shell;
    Hospedar(conteudo);

    TestarEcraInicial();
    FluxoCompleto(shell, "Rapido", facetas: false, convergencia: false);
    FluxoCompleto(shell, "Completo", facetas: true, convergencia: false);
    FluxoCompleto(shell, "Ambas", facetas: true, convergencia: true);
    TestarRetoma(servico);
    TestarTeclado(shell);
    TestarRespostaRepetidaPorClique(shell);
    TestarSairParaMenuERetomar(shell);
    TestarRadarGeometria();
    CapturarEcreas(shell, servico);

    _fonte?.Dispose();
    if (Directory.Exists(PastaEstado)) Directory.Delete(PastaEstado, true);
}

void TestarEcraInicial()
{
    var root = Raiz();

    Verificar(Visuais<InicioView>(root).Count() == 1,
        "inicio: InicioView resolvido pelo DataTemplate");
    var textos = Textos(root);
    Verificar(textos.Any(t => t.Contains("Avaliador de Personalidade")), "inicio: titulo");
    Verificar(textos.Any(t => t.Contains("Instrumentos científicos")), "inicio: subtitulo");
    Verificar(textos.Any(t => t.Contains("Rápido (IPIP-50)")), "inicio: bateria Rapido");
    Verificar(textos.Any(t => t.Contains("Completo (IPIP-NEO-120)")), "inicio: batteria Completo");
    Verificar(textos.Any(t => t.Contains("Completo + Rápido")), "inicio: bateria Ambas");
    Verificar(textos.Any(t => t.Contains("~6 min")), "inicio: tempo Rapido");
    Verificar(textos.Any(t => t.Contains("120 frases")), "inicio: contagem Completo");

    // secções recolhiveis: abrir e confirmar o conteúdo
    var expanders = Visuais<Expander>(root).ToList();
    Verificar(expanders.Count == 2, $"inicio: 2 seccoes recolhiveis (tem {expanders.Count})");
    foreach (var exp in expanders) exp.IsExpanded = true;
    _raizFonte!.UpdateLayout();
    var textosAbertos = Textos(root);
    Verificar(textosAbertos.Count(t => t.Contains("ipip.ori.org")) == 2, "inicio: 2 referencias (expandidas)");
    Verificar(textosAbertos.Any(t => t.Contains("confiabilidade")), "inicio: aviso metodologico (expandido)");

    var botoes = Visuais<Button>(root)
        .Count(b => b.Content is string s && s.Contains("Iniciar questionário"));
    Verificar(botoes == 3, $"inicio: 3 botoes de inicio (tem {botoes})");

    // barra de titulo propria (WindowChrome)
    Verificar(textos.Any(t => t.Contains("Avaliador de Personalidade")), "inicio: titulo da janela");
    Verificar(Visuais<Button>(root).Any(b => b.Content is string s && s == "✕"),
        "inicio: botao fechar da barra de titulo");
}

// ---- fluxo completo de uma bateria atraves da UI ----

void FluxoCompleto(ShellViewModel shell, string bateriaId, bool facetas, bool convergencia)
{
    shell.MostrarQuestionario(bateriaId);
    Verificar(shell.VistaAtual is QuestionarioViewModel, $"{bateriaId}: entra no questionario");

    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var total = vm.TotalItens;
    Verificar(total >= 50, $"{bateriaId}: total de itens {total}");

    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var root = Raiz();

    var lista = Visuais<ListBox>(root).FirstOrDefault();
    Verificar(lista is not null, $"{bateriaId}: ListBox de respostas existe");
    if (lista is null) return;

    Verificar(lista.Items.Count == 5, $"{bateriaId}: 5 opcoes Likert");
    Verificar(Textos(root).Any(t => t.Contains($"Pergunta 1 de {total}")),
        $"{bateriaId}: titulo da primeira pergunta");
    Verificar(vm.PainelVisivel == false, $"{bateriaId}: painel escondido no inicio");
    Verificar(vm.Respondidas == 0, $"{bateriaId}: zero respondidas");
    Verificar(Textos(root).Any(t => t.Contains("uso") == false && t.Length > 30),
        $"{bateriaId}: texto da pergunta visivel");

    for (var i = 0; i < total; i++)
    {
        // clicar no cartao equivale ao rato do utilizador (answer explicito)
        ClicarOpcao(lista, (i % 5) + 1);
        Verificar(vm.Respondidas == i + 1,
            $"{bateriaId}: resposta {i + 1} contabilizada (tem {vm.Respondidas})");
        if (i < total - 1)
        {
            // pergunta nova: nenhum cartao pode ficar destacado por engano
            Verificar(lista.SelectedIndex == -1,
                $"{bateriaId}: pergunta {i + 2} sem destaque residual (SelectedIndex={lista.SelectedIndex})");
        }
    }

    Verificar(vm.PainelVisivel, $"{bateriaId}: painel liberta depois de 10 respostas");
    Verificar(vm.Painel.Count == 5, $"{bateriaId}: painel com 5 dominios");
    Verificar(vm.Painel.Any(p => p.Nota > 0), $"{bateriaId}: painel com notas positivas");
    Verificar(Textos(root).Any(t => t.Contains($"Pergunta {total} de {total}")),
        $"{bateriaId}: chegou a ultima pergunta");

    Verificar(shell.VistaAtual is RelatorioViewModel, $"{bateriaId}: navegou para o relatorio");

    var rvm = (RelatorioViewModel)shell.VistaAtual;
    var rview = new RelatorioView { DataContext = rvm };
    Hospedar(rview);
    var rroot = Raiz();

    var radar = Visuais<RadarCincoDominios>(rroot).FirstOrDefault();
    Verificar(radar is not null && radar!.Pontos is not null && radar.Pontos.Count() == 5,
        $"{bateriaId}: radar com 5 pontos");
    Verificar(rvm.Dominios.Count == 5, $"{bateriaId}: 5 cartoes de dominio");
    Verificar(Textos(rroot).Any(t => t.Contains("Seu relatório de personalidade")),
        $"{bateriaId}: titulo do relatorio");
    Verificar(Textos(rroot).Any(t => t.Contains("Índice de confiança")),
        $"{bateriaId}: bloco de confianca");
    Verificar(Textos(rroot).Any(t => t.Contains("percentil ilustrativo")),
        $"{bateriaId}: nota de percentil no relatorio");

    // MultiBinding das barras (AncestorType=Grid + conversor) tem de dar largura real.
    // As barras de dominio sao coloridas por faixa (alta/media/baixa) ou primarias.
    var coresBarra = new[]
    {
        Color.FromRgb(0xE3, 0xB2, 0x3C), // primaria (ambar)
        Color.FromRgb(0x3F, 0xB9, 0x8D), // faixa alta
        Color.FromRgb(0xE3, 0xB2, 0x3C), // faixa media
        Color.FromRgb(0x7C, 0x86, 0x98)  // faixa baixa
    };
    var barras = Visuais<Border>(rroot)
        .Where(b => b.Background is SolidColorBrush sc && coresBarra.Contains(sc.Color))
        .Where(b => b.ActualWidth > 1)
        .ToList();
    Verificar(barras.Count >= 5, $"{bateriaId}: barras de dominio com largura (tem {barras.Count})");

    if (facetas)
    {
        Verificar(rvm.TemFacetas, $"{bateriaId}: secao de facetas ativa");
        var grupos = Visuais<Expander>(rroot).Count();
        Verificar(grupos == 5, $"{bateriaId}: 5 grupos de facetas (tem {grupos})");
        var linhas = 0;
        foreach (var g in rvm.Grupos) linhas += g.Facetas.Count;
        Verificar(linhas == 30, $"{bateriaId}: 30 facetas listadas (tem {linhas})");

        // substancia: dois niveis de leitura (chamada curta + leitura completa)
        Verificar(rvm.Dominios.All(d => !string.IsNullOrWhiteSpace(d.Chamada)),
            $"{bateriaId}: chamada curta presente em todos os dominios");
        Verificar(rvm.Dominios.All(d => d.Texto.Length > d.Chamada.Length + 80),
            $"{bateriaId}: leitura completa do dominio e substancial (nao e uma linha)");
        Verificar(rvm.Grupos.All(g => g.Texto.Length > 80),
            $"{bateriaId}: leitura completa do dominio dentro do grupo de facetas");
        Verificar(rvm.Grupos.All(g => g.Facetas.All(f => f.Texto.Length > 30)),
            $"{bateriaId}: leitura substancial em cada faceta");
        Verificar(Textos(rroot).Any(t => t.Contains("Leitura completa")),
            $"{bateriaId}: seccao 'Leitura completa' presente");
    }
    else
    {
        Verificar(rvm.TemFacetas == false, $"{bateriaId}: sem secao de facetas");
    }

    if (convergencia)
    {
        Verificar(rvm.TemConvergencia, $"{bateriaId}: bloco de convergencia visivel");
        Verificar(rvm.ConvergenciaTexto.Length > 50
                  && rvm.ConvergenciaTexto.Contains("Diferença média"),
            $"{bateriaId}: texto de convergencia");
    }
}

// ---- retoma de sessao ----

void TestarRetoma(ServicoAvaliador servico)
{
    var shell = new ShellViewModel(servico);
    shell.MostrarQuestionario("Rapido");
    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var lista = Visuais<ListBox>(Raiz()).First();
    for (var i = 0; i < 7; i++) ClicarOpcao(lista, (i % 5) + 1);
    servico.SalvarSessao();

    // simula fechar e reabrir a app
    var servico2 = new ServicoAvaliador(CaminhoJson);
    Verificar(servico2.TemSessaoAnterior, "retoma: estado anterior detetado");
    var shell2 = new ShellViewModel(servico2);
    shell2.RetomarQuestionario();
    Verificar(shell2.VistaAtual is QuestionarioViewModel, "retoma: volta ao questionario");
    var vm2 = (QuestionarioViewModel)shell2.VistaAtual;
    Verificar(vm2.Respondidas == 7, $"retoma: 7 respostas preservadas (tem {vm2.Respondidas})");
    Verificar(vm2.Indice == 7, $"retoma: indice 7 (tem {vm2.Indice})");

    var view2 = new QuestionarioView { DataContext = vm2 };
    Hospedar(view2);
    var textos = Textos(Raiz());
    Verificar(textos.Any(t => t.Contains("Pergunta 8 de 50")),
        "retoma: mostra a pergunta seguinte a ultima respondida");

    servico2.LimparSessao();
    Verificar(servico2.TemSessaoAnterior == false, "retoma: estado limpo ao concluir");
}

// ---- caminho do teclado (1-5) ----

void TestarTeclado(ShellViewModel shell)
{
    shell.MostrarQuestionario("Rapido");
    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var indiceAntes = vm.Indice;
    var respondidasAntes = vm.Respondidas;

    try
    {
        var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(view)!, 0, Key.D3)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent
        };
        view.RaiseEvent(args);
        Verificar(args.Handled, "teclado: evento PreviewKeyDown tratado");
        Verificar(vm.Respondidas == respondidasAntes + 1, "teclado: D3 respondeu o item atual");
        Verificar(vm.Indice == indiceAntes + 1, "teclado: avancou para o item seguinte");
    }
    catch (Exception ex)
    {
        falhas.Add($"teclado: excecao ao simular evento ({ex.GetType().Name})");
    }
}

// ---- clique real do rato: mesmo valor em perguntas seguidas ----

void TestarRespostaRepetidaPorClique(ShellViewModel shell)
{
    shell.MostrarQuestionario("Rapido");
    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var lista = Visuais<ListBox>(Raiz()).First();
    Verificar(lista.SelectedValue is null, "clique: pergunta nova sem selecao inicial");
    Verificar(lista.SelectedIndex == -1, "clique: pergunta nova sem destaque");

    // na primeira pergunta: "Anterior" visivel mas desativado; "Proxima" ativo;
        // o botao do topo leva ao menu (sempre disponivel)
        var anterior = Visuais<Button>(Raiz()).FirstOrDefault(b => b.Content is string s && s.Contains("Anterior"));
        var menu = Visuais<Button>(Raiz()).FirstOrDefault(b => b.Content is string s && s.Contains("Menu"));
        Verificar(anterior is not null && anterior.Visibility == Visibility.Visible,
            "clique: 'Anterior' visivel na primeira pergunta");
        Verificar(anterior is not null && anterior.IsEnabled == false,
            "clique: 'Anterior' desativado na primeira pergunta");
        Verificar(menu is not null && menu.IsEnabled == true,
                "clique: botao 'Menu' no topo sempre disponivel");
            var proxima = Visuais<Button>(Raiz()).FirstOrDefault(b => b.Content is string s && s.Contains("Próxima"));
            Verificar(proxima is not null && proxima.Visibility == Visibility.Visible && proxima.IsEnabled == true,
                "clique: 'Proxima' visivel e ativo na primeira pergunta");

    // responde a pergunta 1 com a opcao 4 (clicando de facto no item)
    ClicarOpcao(lista, 4);
    Verificar(vm.Respondidas == 1, $"clique: 1a resposta contabilizada (tem {vm.Respondidas})");
    Verificar(vm.Indice == 1, $"clique: avancou para a pergunta 2 (indice {vm.Indice})");

    // pergunta 2: escolhe de novo a opcao 4 - o cenario reportado pelo utilizador
    ClicarOpcao(lista, 4);
    Verificar(vm.Respondidas == 2,
        $"BUG mesmo valor em perguntas seguidas: clique na opcao 4 tem de registar (tem {vm.Respondidas})");
    Verificar(vm.RespostasRegistadas[0] == 4, "clique: 1a resposta continua 4");
    Verificar(vm.RespostasRegistadas[1] == 4, $"clique: 2a resposta passou a 4 (tem {vm.RespostasRegistadas[1]?.ToString() ?? "null"})");

    // e outra vez na pergunta 3 com o mesmo valor, para eliminar duvidas sobre ordem
    ClicarOpcao(lista, 2);
    Verificar(vm.Respondidas == 3, $"clique: 3a resposta contabilizada (tem {vm.Respondidas})");
    ClicarOpcao(lista, 2);
    Verificar(vm.Respondidas == 4, $"clique: 4a resposta (mesmo valor) contabilizada (tem {vm.Respondidas})");
}

/// <summary>Simula um clique de rato num item do ListBox (down + up), como o utilizador.</summary>
void ClicarOpcao(ListBox lista, int valor)
{
    var container = (ListBoxItem)lista.ItemContainerGenerator.ContainerFromIndex(valor - 1);
    var posicao = Mouse.PrimaryDevice;
    var down = new MouseButtonEventArgs(posicao, Environment.TickCount, MouseButton.Left)
    {
        RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent,
        Source = container
    };
    container.RaiseEvent(down);
    var up = new MouseButtonEventArgs(posicao, Environment.TickCount, MouseButton.Left)
    {
        RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent,
        Source = container
    };
    container.RaiseEvent(up);
}

/// <summary>Simula um clique de rato num botao (down + up), como o utilizador.</summary>
void ClicarBotao(Button botao)
{
    var down = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
    {
        RoutedEvent = UIElement.MouseLeftButtonDownEvent,
        Source = botao
    };
    botao.RaiseEvent(down);
    var up = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
    {
        RoutedEvent = UIElement.MouseLeftButtonUpEvent,
        Source = botao
    };
    botao.RaiseEvent(up);
}

void TestarSairParaMenuERetomar(ShellViewModel shell)
{
    shell.MostrarQuestionario("Rapido");
    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var lista = Visuais<ListBox>(Raiz()).First();
    for (var i = 0; i < 7; i++) ClicarOpcao(lista, (i % 5) + 1);
    var indiceAntes = vm.Indice;
    var respondidasAntes = vm.Respondidas;

    // o botao "← Menu" do topo tem de estar ligado ao comando do VM,
    // e esse comando tem de levar de volta ao menu
    var botaoMenu = Visuais<Button>(Raiz()).FirstOrDefault(b => b.Content is string s && s.Contains("Menu"));
    Verificar(botaoMenu is not null, "menu: botao 'Menu' existe no questionario");
    Verificar(botaoMenu!.Command is not null, "menu: botao 'Menu' tem o comando ligado");
    botaoMenu.Command.Execute(null);
    Verificar(shell.VistaAtual is InicioViewModel, "menu: clicar em 'Menu' volta ao inicio");

    // o menu mostra o que ficou a meio
    var inicio = (InicioViewModel)shell.VistaAtual;
    Verificar(inicio.TemSessaoAnterior, "menu: ha questionario a meio");
    Verificar(inicio.ResumoSessao is not null && inicio.ResumoSessao.Contains("7 de 50"),
        $"menu: resumo diz onde parou ({inicio.ResumoSessao})");

    // retomar continua no mesmo ponto
    inicio.ComandoRetomar.Execute(null);
    var retomado = shell.VistaAtual as QuestionarioViewModel;
    Verificar(retomado is not null, "menu: retomar abre o questionario");
    Verificar(retomado!.Indice == indiceAntes && retomado.Respondidas == respondidasAntes,
        $"menu: retoma na pergunta {indiceAntes + 1} com {respondidasAntes} respondidas " +
        $"(veio {retomado.Indice + 1}/{retomado.Respondidas})");
    Verificar(retomado.RespostasRegistadas.Count(r => r is not null) == respondidasAntes,
        "menu: respostas anteriores preservadas");
}

// ---- radar: geometria do poligono ----

void TestarRadarGeometria()
{
    var raio = 50.0;
    var cheio = new[] { 100, 100, 100, 100, 100 }
        .Select(v => new PontoRadar { Rotulo = "x", Valor = v });
    var pol = RadarCincoDominios.CalcularPoligono(cheio, raio, 100, 100);
    Verificar(pol.Count == 5, "radar: poligono com 5 vertices");
    // primeiro vertice fica no topo (centro - raio)
    Verificar(Math.Abs(pol[0].X - 100) < 0.001 && Math.Abs(pol[0].Y - 50) < 0.001,
        "radar: primeiro vertice no topo");
    // segundo vertice do pentagono: 72 graas no sentido horario
    var esperadoX = 100 + raio * Math.Cos(-Math.PI / 2 + 2 * Math.PI / 5);
    var esperadoY = 100 + raio * Math.Sin(-Math.PI / 2 + 2 * Math.PI / 5);
    Verificar(Math.Abs(pol[1].X - esperadoX) < 0.001 && Math.Abs(pol[1].Y - esperadoY) < 0.001,
        "radar: segundo vertice na posicao esperada");

    var meio = new[] { 50, 50, 50, 50, 50 }
        .Select(v => new PontoRadar { Rotulo = "x", Valor = v });
    var polMeio = RadarCincoDominios.CalcularPoligono(meio, raio, 100, 100);
    Verificar(Math.Abs(polMeio[0].Y - 75) < 0.001, "radar: nota 50 usa metade do raio");

    var extremo = new[] { 100, 0, 50, 999, -5 }
        .Select(v => new PontoRadar { Rotulo = "x", Valor = v });
    var polExtremo = RadarCincoDominios.CalcularPoligono(extremo, raio, 100, 100);
    Verificar(polExtremo.Count == 5, "radar: valores extremos devolvem 5 vertices");
}

// ---- captura das vistas reais (PNG) para revisao visual ----

void CapturarEcreas(ShellViewModel shell, ServicoAvaliador servico)
{
    var pasta = Path.Combine(AppContext.BaseDirectory, "capturas");
    Directory.CreateDirectory(pasta);

    // inicio (baterias, dicas, aviso) — VM proprio para os bindings resolverem
    var shellInicio = new ShellViewModel(servico);
    var inicio = new InicioView { DataContext = shellInicio.VistaAtual };
    Hospedar(inicio);
    Capturar(Path.Combine(pasta, "1_inicio.png"), inicio, 1440, 980);

    // questionario: pergunta nova (bateria Completo, a mais usada)
    shell.MostrarQuestionario("Completo");
    var vm = (QuestionarioViewModel)shell.VistaAtual;
    var view = new QuestionarioView { DataContext = vm };
    Hospedar(view);
    var lista = Visuais<ListBox>(Raiz()).First();
    Capturar(Path.Combine(pasta, "2_pergunta_nova.png"), view, 1080, 780);

    // 12 respostas: painel de perfil visivel; depois volta para revisar
    for (var i = 0; i < 12; i++) ClicarOpcao(lista, (i % 5) + 1);
    Capturar(Path.Combine(pasta, "3_painel_formacao.png"), view, 1080, 780);
    vm.ComandoAnterior.Execute(null);
    Capturar(Path.Combine(pasta, "4_revisao_destacada.png"), view, 1080, 780);
    vm.ComandoProxima.Execute(null);

    // responder o resto em ordem (o clique avanca sozinho) ate a ultima pergunta
    while (shell.VistaAtual is QuestionarioViewModel && !vm.EhUltimo)
        ClicarOpcao(lista, 3);
    Console.WriteLine("[capt] na ultima pergunta");
    Capturar(Path.Combine(pasta, "5_pergunta_final.png"), view, 1080, 780);

    // resposta final -> relatorio
    ClicarOpcao(lista, 3);
    Console.WriteLine($"[capt] vista atual: {shell.VistaAtual.GetType().Name}");
    var relatorio = new RelatorioView { DataContext = shell.VistaAtual };
    Hospedar(relatorio);
    Capturar(Path.Combine(pasta, "6_relatorio.png"), relatorio, 1080, 780);

    // leitura completa: abre o primeiro grupo de facetas para revisar a substancia
    var grupo = Visuais<Expander>(Raiz()).FirstOrDefault();
    if (grupo is not null) grupo.IsExpanded = true;
    Capturar(Path.Combine(pasta, "7_leitura_completa.png"), relatorio, 1080, 1180);

    Console.WriteLine($"capturas em: {pasta}");
}

void Capturar(string caminho, FrameworkElement elemento, int largura, int altura)
{
    Thread.Sleep(450); // deixa as animacoes (entrada do cartao, barra) assentar
    // o contentor de teste hospeda a 1400x2000: redimensiona-o tambem,
    // senao a vista fica esticada a 2000 e o conteudo sai fora da captura
    _raizFonte.Measure(new Size(largura, altura));
    _raizFonte.Arrange(new Rect(0, 0, largura, altura));
    _raizFonte.UpdateLayout();
    elemento.Measure(new Size(largura, altura));
    elemento.Arrange(new Rect(0, 0, largura, altura));
    elemento.UpdateLayout();
    // altura natural do conteudo (sem o limite da janela): diz quanto passa do ecra
    var scroll = Visuais<ScrollViewer>(elemento).FirstOrDefault();
    if (scroll?.Content is FrameworkElement conteudo)
    {
        conteudo.Measure(new Size(largura - 72, double.PositiveInfinity));
        var natural = conteudo.DesiredSize.Height;
        Console.WriteLine($"[alt] {Path.GetFileName(caminho)}: {natural:F0}px de conteudo num ecra de {altura}px"
                          + (natural > altura ? $" -> {natural - altura:F0}px passam do ecra" : " -> cabe no ecra"));
    }

    var bmp = new RenderTargetBitmap(largura, altura, 96, 96, PixelFormats.Pbgra32);
    bmp.Render(elemento);
    var encoder = new PngBitmapEncoder();
    encoder.Frames.Add(BitmapFrame.Create(bmp));
    using var fs = File.Create(caminho);
    encoder.Save(fs);
}

// ------------------------------------------------- fonte de apresentacao

void Hospedar(FrameworkElement elemento)
{
    _raizFonte ??= new Grid();
    _fonte ??= CriarFonte();
    _raizFonte.Children.Clear();
    _raizFonte.Children.Add(elemento);
    _raizFonte.Measure(new Size(1400, 2000));
    _raizFonte.Arrange(new Rect(0, 0, 1400, 2000));
    _raizFonte.UpdateLayout();
}

HwndSource CriarFonte()
{
    var parametros = new HwndSourceParameters("smoke", 1400, 2000)
    {
        PositionX = -32000,
        PositionY = -32000,
        WindowStyle = unchecked((int)0x80000000),  // WS_POPUP
        ExtendedWindowStyle = 0x00000080           // WS_EX_TOOLWINDOW
    };
    var fonte = new HwndSource(parametros);
    fonte.RootVisual = _raizFonte;
    return fonte;
}

Grid Raiz() => _raizFonte!;

// ------------------------------------------------- utilidades

static IEnumerable<T> Visuais<T>(DependencyObject raiz) where T : DependencyObject
{
    if (raiz is null) yield break;
    var n = VisualTreeHelper.GetChildrenCount(raiz);
    for (var i = 0; i < n; i++)
    {
        var filho = VisualTreeHelper.GetChild(raiz, i);
        if (filho is T t) yield return t;
        foreach (var sub in Visuais<T>(filho)) yield return sub;
    }
}

static IEnumerable<string> Textos(DependencyObject raiz)
{
    foreach (var tb in Visuais<TextBlock>(raiz))
    {
        // um TextBlock com Text=... tambem cria um Run implicito em Inlines:
        // devolve cada texto uma unica vez (runs quando existem, Text caso contrario)
        if (tb.Inlines.Count > 0)
        {
            foreach (var run in tb.Inlines.OfType<System.Windows.Documents.Run>())
                if (!string.IsNullOrEmpty(run.Text)) yield return run.Text;
        }
        else if (!string.IsNullOrEmpty(tb.Text)) yield return tb.Text;
    }
}