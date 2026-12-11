using System.Collections.ObjectModel;
using Avaliador.Aplicacao;
using Avaliador.Aplicacao.Sessao;
using Avaliador.Dominio.Escala;
using Avaliador.Dominio.Escoring;

namespace Avaliador.Desktop.ViewModels;

/// <summary>Opcao de resposta na escala Likert 1-5.</summary>
public sealed class OpcaoResposta
{
    public int Valor { get; init; }
    public string Rotulo { get; init; } = "";
    public string Descricao { get; init; } = "";
}

/// <summary>Linha do painel de perfil em formacao (tempo real).</summary>
public sealed class BarraPerfil
{
    public required string Nome { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public bool EmFormacao { get; init; }
    public bool SemDados { get; init; }

    public string NomeExibicao => EmFormacao ? Nome + " *" : Nome;
    public string NotaTexto => SemDados ? "sem dados ainda" : $"{Nota}/100";
}

/// <summary>
/// Questionario: mostra o item atual, recebe a resposta (avanco automatico),
/// permite rever itens anteriores e exibe o perfil sendo formado em tempo real.
/// </summary>
public sealed class QuestionarioViewModel : BaseObservavel
{
    private const int MinimoParaPainel = 10;

    private readonly ServicoAvaliador _servico;
    private readonly SessaoAvaliacao _sessao;
    private readonly ShellViewModel _shell;
    private readonly List<OpcaoResposta> _opcoes = new();
    private int? _respostaAtual;
    private OpcaoResposta? _opcaoSelecionada;

    public QuestionarioViewModel(ServicoAvaliador servico, SessaoAvaliacao sessao, ShellViewModel shell)
    {
        _servico = servico;
        _sessao = sessao;
        _shell = shell;

        for (var v = EscalaLikert.Minimo; v <= EscalaLikert.Maximo; v++)
        {
            _opcoes.Add(new OpcaoResposta
            {
                Valor = v,
                Rotulo = v.ToString(),
                Descricao = EscalaLikert.Descricao(v)
            });
        }

        Painel = new ObservableCollection<BarraPerfil>();
        CarregarItem();
    }

    public List<OpcaoResposta> OpcoesLikert => _opcoes;

    public ObservableCollection<BarraPerfil> Painel { get; }

    public string TextoPergunta => _sessao.ItemAtual.Exibicao;

    public string TituloPergunta =>
        $"Pergunta {_sessao.Indice + 1} de {_sessao.Bateria.TotalItens}";

    public string ProgressoTexto =>
        $"{_sessao.Respondidas} de {_sessao.Bateria.TotalItens} respondidas";

    public double Progresso => _sessao.Progresso * 100;

    public bool TemAnterior => _sessao.TemAnterior;

    public bool EhUltimo => _sessao.Indice == _sessao.Bateria.TotalItens - 1;

    public int Respondidas => _sessao.Respondidas;

    public int TotalItens => _sessao.Bateria.TotalItens;

    public int Indice => _sessao.Indice;

    /// <summary>Respostas ja registadas na sessao, na ordem da bateria (null = nao respondida).</summary>
    public IReadOnlyList<int?> RespostasRegistadas => _sessao.Respostas;

    public string NomeBateria => _sessao.Bateria.Nome;

    /// <summary>Dominio do item atual (usado no kicker do cartao da pergunta).</summary>
    public string ModuloAtual =>
        _sessao.Bateria.Dominios.FirstOrDefault(d => d.Id == _sessao.ItemAtual.DominioId)?.NomePt
        ?? _sessao.ItemAtual.DominioId;

    /// <summary>Progresso em percentagem inteira (0-100).</summary>
    public int ProgressoPercentual => (int)Math.Round(_sessao.Progresso * 100);

    /// <summary>Resposta do item atual (null = nao respondida). Estado de exibicao:
    /// quem responde e o metodo <see cref="Responder"/> — assim um clique nunca
    /// depende do estado de selecao do ListBox (que nao dispara eventos quando o
    /// item ja esta destacado).</summary>
    public int? RespostaAtual
    {
        get => _respostaAtual;
        set => Definir(ref _respostaAtual, value);
    }

    /// <summary>Cartao atualmente destacado na UI (null = pergunta nova).
    /// Ligado a SelectedItem (OneWay): o VM limpa a selecao de forma fiável,
    /// ao contrario de SelectedValue=null, que deixa o item marcado.</summary>
    public OpcaoResposta? OpcaoSelecionada
    {
        get => _opcaoSelecionada;
        private set => Definir(ref _opcaoSelecionada, value);
    }

    public bool PainelVisivel => _sessao.Respondidas >= MinimoParaPainel;

    /// <summary>True depois da primeira resposta: o progresso e salvo
    /// automaticamente a cada resposta (ficheiro em %APPDATA%).</summary>
    public bool ProgressoGuardado => _sessao.Respondidas > 0;

    public string DicaPainel => PainelVisivel
        ? "Perfil sendo formado com as respostas até agora — pode mudar nas próximas frases."
        : $"O perfil em tempo real aparece após {MinimoParaPainel} respostas.";

    public Comando ComandoAnterior => new(_ =>
    {
        _sessao.Voltar();
        CarregarItem();
    });

    /// <summary>Volta ao menu inicial. O progresso fica salvo (a sessao e
    /// gravada a cada resposta) e o ecra inicial oferece "continuar de onde parou".</summary>
    public Comando ComandoVoltarAoMenu => new(_ => _shell.MostrarInicio());

    public Comando ComandoProxima => new(_ =>
    {
        if (_sessao.Indice < _sessao.Bateria.TotalItens - 1)
        {
            _sessao.Avancar();
            CarregarItem();
        }
    });

    /// <summary>Caminho unico de resposta: clique num cartao ou teclas 1-5.
    /// Independente do estado de selecao da UI — repetir o mesmo valor na
    /// pergunta seguinte funciona sempre.</summary>
    public void Responder(int valor)
    {
        if (!EscalaLikert.Valida(valor)) return;
        if (_sessao.Concluida) return;

        _sessao.Responder(valor);
        _servico.SalvarSessao(); // resposta registada (posicao atual)

        _respostaAtual = valor;
        AoMudar(nameof(RespostaAtual));
        AoMudar(nameof(Progresso));
        AoMudar(nameof(ProgressoPercentual));
        AoMudar(nameof(ProgressoTexto));
        AoMudar(nameof(Respondidas));
        AoMudar(nameof(PainelVisivel));
        AoMudar(nameof(ProgressoGuardado));
        AoMudar(nameof(DicaPainel));
        AtualizarPainel();

        // ultima resposta? fim do questionario
        if (_sessao.Concluida)
        {
            _shell.MostrarRelatorio();
            return;
        }

        _sessao.Avancar();
        _servico.SalvarSessao(); // grava tambem a posicao seguinte, para retomar na pergunta certa
        CarregarItem();
    }

    private void CarregarItem()
    {
        var salva = _sessao.Respostas[_sessao.Indice];
        _respostaAtual = salva;
        AoMudar(nameof(RespostaAtual));

        // destaque: so quando a pergunta ja tem resposta guardada (revisao)
        _opcaoSelecionada = salva is null ? null : _opcoes[salva.Value - 1];
        AoMudar(nameof(OpcaoSelecionada));

        AoMudar(nameof(TextoPergunta));
        AoMudar(nameof(TituloPergunta));
        AoMudar(nameof(ModuloAtual));
        AoMudar(nameof(TemAnterior));
        AoMudar(nameof(EhUltimo));
        AoMudar(nameof(ProgressoTexto));
        AoMudar(nameof(Progresso));
        AoMudar(nameof(ProgressoPercentual));
        AtualizarPainel();
    }

    private void AtualizarPainel()
    {
        var parcial = _sessao.ResultadoParcial();
        Painel.Clear();
        foreach (var d in parcial.Dominios.OrderByDescending(d => d.Nota))
        {
            var totalDominio = _sessao.Bateria.Itens.Count(i => i.DominioId == d.DominioId);
            var respondidos = _sessao.Bateria.Itens
                .Where((item, idx) => item.DominioId == d.DominioId && _sessao.Respostas[idx] is not null)
                .Count();
            Painel.Add(new BarraPerfil
            {
                Nome = d.NomePt,
                Nota = d.Nota,
                Faixa = d.Faixa,
                Percentil = d.Percentil,
                // em formacao enquanto menos de metade dos itens do dominio foi respondida
                EmFormacao = respondidos > 0 && respondidos * 2 < totalDominio,
                SemDados = respondidos == 0
            });
        }
    }
}