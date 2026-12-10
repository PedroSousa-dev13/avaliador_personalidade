using System.Collections.ObjectModel;
using Avaliador.Aplicacao;
using Avaliador.Aplicacao.Interpretacao;
using Avaliador.Dominio.Modelos;

namespace Avaliador.Desktop.ViewModels;

/// <summary>Opcao de bateria no ecra inicial.</summary>
public sealed class OpcaoBateria
{
    public OpcaoBateria(Bateria bateria)
    {
        Id = bateria.Id;
        Nome = bateria.Nome;
        Minutos = bateria.Minutos;
        TotalItens = bateria.TotalItens;
        UsaFacetas = bateria.UsaFacetas;
        Instrumento = bateria.InstrumentoId;
        Resumo = bateria.Id switch
        {
            "Rapido" => "50 frases, 5 dominios. Traducao oficial em portugues. O retrato geral do seu perfil.",
            "Completo" => "120 frases, 30 facetas (6 por dominio). O detalhe fino de cada traco.",
            _ => bateria.Nota ?? "As duas baterias combinadas: mede cada dominio duas vezes e compara a convergencia."
        };
        EtiquetaTempo = $"~{bateria.Minutos} min";
        EtiquetaItens = $"{bateria.TotalItens} frases";
        EtiquetaFacetas = bateria.UsaFacetas ? "30 facetas" : "5 dominios";
    }

    public string Id { get; }
    public string Nome { get; }
    public string Resumo { get; }
    public string Instrumento { get; }
    public int Minutos { get; }
    public int TotalItens { get; }
    public bool UsaFacetas { get; }
    public string EtiquetaTempo { get; }
    public string EtiquetaItens { get; }
    public string EtiquetaFacetas { get; }
}

/// <summary>Ecra inicial: escolha da bateria, retomar sessao e nota metodologica.</summary>
public sealed class InicioViewModel : BaseObservavel
{
    private readonly ServicoAvaliador _servico;
    private readonly ShellViewModel _shell;

    public InicioViewModel(ServicoAvaliador servico, ShellViewModel shell)
    {
        _servico = servico;
        _shell = shell;
        Baterias = new ObservableCollection<OpcaoBateria>(_servico.Baterias.Select(b => new OpcaoBateria(b)));
        Referencias = new ObservableCollection<string>(_servico.Referencias);
        TemSessaoAnterior = _servico.TemSessaoAnterior;
    }

    public ObservableCollection<OpcaoBateria> Baterias { get; }
    public ObservableCollection<string> Referencias { get; }
    public bool TemSessaoAnterior { get; }

    /// <summary>Descricao da sessao a meio (ex.: "Completo (IPIP-NEO-120) — 24 de 120 respondidas").</summary>
    public string? ResumoSessao
    {
        get
        {
            var resumo = _servico.ObterResumoSessao();
            return resumo is null
                ? null
                : $"{resumo.Value.BateriaNome} — {resumo.Value.Respondidas} de {resumo.Value.Total} respondidas";
        }
    }

    public string Titulo => "Avaliador de Personalidade";
    public string Subtitulo =>
        "Instrumentos cientificos de dominio publico (IPIP, modelo Big Five). " +
        "Responda com sinceridade: nao ha respostas certas ou erradas.";

    public ObservableCollection<string> Dicas { get; } = new()
    {
        "Cada frase descreve uma tendencia geral, nao um comportamento absoluto.",
        "Responda pelo que costuma ser verdade para voce, nao so pelo dia de hoje.",
        "A ordem das frases mistura tracos e frases invertidas: resposta no automatico nao funciona.",
        "Pode parar a meio: o progresso fica salvo e continua depois de onde parou."
    };

    public string AvisoMetodologico => Textos.AvisoMetodologico;

    public Comando ComandoIniciar => new(id => _shell.MostrarQuestionario((string)id!));
    public Comando ComandoRetomar => new(_ => _shell.RetomarQuestionario());
}