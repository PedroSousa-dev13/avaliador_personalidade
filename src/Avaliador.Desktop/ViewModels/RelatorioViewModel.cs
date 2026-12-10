using System.Collections.ObjectModel;
using Avaliador.Aplicacao.Relatorio;

namespace Avaliador.Desktop.ViewModels;

/// <summary>Ponto do grafico radar (5 dominios).</summary>
public sealed class PontoRadar
{
    public required string Rotulo { get; init; }
    public required double Valor { get; init; } // 0-100
}

/// <summary>Cartao de dominio no relatorio.</summary>
public sealed class LinhaDominioVm
{
    public required string Titulo { get; init; }
    public required string Subtitulo { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public required string Texto { get; init; }
    public required string Chamada { get; init; }
    public string? Extra { get; init; }
}

/// <summary>Faceta dentro de um grupo de dominio.</summary>
public sealed class LinhaFacetaVm
{
    public required string Titulo { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public required string Texto { get; init; }
    public required string Chamada { get; init; }
    public string? Alpha { get; init; }
}

/// <summary>Grupo de facetas pertencentes a um dominio.</summary>
public sealed class GrupoFacetasVm
{
    public required string Dominio { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required string Chamada { get; init; }

    /// <summary>Leitura completa do dominio, no topo do grupo de facetas.</summary>
    public required string Texto { get; init; }
    public ObservableCollection<LinhaFacetaVm> Facetas { get; } = new();
}

/// <summary>Relatorio final: resumo, radar dos 5 dominios, detalhe por faceta, avisos.</summary>
public sealed class RelatorioViewModel : BaseObservavel
{
    private readonly ShellViewModel _shell;

    public RelatorioViewModel(RelatorioFinal relatorio, ShellViewModel shell)
    {
        _shell = shell;
        BateriaNome = relatorio.BateriaNome;
        Resumo = relatorio.Resumo;
        ConfiancaTexto = relatorio.ConfiancaTexto;
        ConfiancaValor = relatorio.ConfiancaValor;
        ConfiancaFaixa = relatorio.ConfiancaFaixa;
        ConvergenciaTexto = relatorio.ConvergenciaTexto;
        TemConvergencia = !string.IsNullOrWhiteSpace(relatorio.ConvergenciaTexto);
        AvisoMetodologico = relatorio.AvisoMetodologico;

        Dominios = new ObservableCollection<LinhaDominioVm>(
            relatorio.Dominios.Select(d => new LinhaDominioVm
            {
                Titulo = d.Titulo,
                Subtitulo = d.Subtitulo,
                Nota = d.Nota,
                Faixa = d.Faixa,
                Percentil = d.Percentil,
                Texto = d.Texto,
                Chamada = d.Chamada,
                Extra = d.Extra
            }));

        // radar: rotulo curto do dominio + nota
        var curtos = new Dictionary<string, string>
        {
            ["Neuroticismo (reatividade emocional)"] = "Neuroticismo",
            ["Extroversão"] = "Extroversão",
            ["Abertura a experiências"] = "Abertura",
            ["Amabilidade"] = "Amabilidade",
            ["Conscienciosidade"] = "Consciência"
        };
        // eixos na ordem canonica do Big Five (N, E, O, A, C): a forma do radar
        // fica comparavel entre ao testes em vez de mudar com a ordenacao por nota
        var ordemEixos = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["N"] = 0, ["E"] = 1, ["O"] = 2, ["A"] = 3, ["C"] = 4
        };

        Radar = new ObservableCollection<PontoRadar>(
            relatorio.Dominios
                     .OrderBy(d => ordemEixos.TryGetValue(d.DominioId, out var o) ? o : 9)
                     .Select(d => new PontoRadar
                     {
                         Rotulo = curtos.TryGetValue(d.Titulo, out var c) ? c : d.Titulo,
                         Valor = d.Nota
                     }));

        // facetas agrupadas por dominio, na ordem do relatorio (dominios por scoring)
        var ordemDominios = relatorio.Dominios.Select(d => d.DominioId).ToList();
        var nomeDominios = relatorio.Dominios.ToDictionary(d => d.DominioId, d => d.Titulo);
        var grupos = relatorio.Facetas
            .GroupBy(f => f.DominioId)
            .OrderBy(g => ordemDominios.IndexOf(g.Key));
        foreach (var g in grupos)
        {
            var dominio = relatorio.Dominios.FirstOrDefault(d => d.DominioId == g.Key);
            var grupo = new GrupoFacetasVm
            {
                Dominio = nomeDominios.TryGetValue(g.Key, out var nome) ? nome : g.Key,
                Nota = dominio?.Nota ?? 0,
                Faixa = dominio?.Faixa ?? "média",
                Chamada = dominio?.Chamada ?? "",
                Texto = dominio?.Texto ?? ""
            };
            foreach (var f in g)
            {
                grupo.Facetas.Add(new LinhaFacetaVm
                {
                    Titulo = f.Titulo,
                    Nota = f.Nota,
                    Faixa = f.Faixa,
                    Percentil = f.Percentil,
                    Texto = f.Texto,
                    Chamada = f.Chamada,
                    Alpha = f.Alpha is { } a ? $"α = {a:F2}" : null
                });
            }
            Grupos.Add(grupo);
        }

        Referencias = new ObservableCollection<string>(relatorio.Referencias);

        // ficha do teste: o que foi feito, em que instrumento, com que cuidados
        var partes = new List<string> { relatorio.BateriaNome };
        partes.Add(relatorio.UsaFacetas ? $"{relatorio.TotalItens} frases · 30 facetas" : $"{relatorio.TotalItens} frases");
        partes.Add($"{relatorio.ItensInvertidos} frases invertidas");
        partes.Add("ordem intercalada");
        partes.Add($"Instrumento {relatorio.InstrumentoId}");
        FichaTeste = string.Join(" · ", partes);

        // destaque: 3 facetas mais altas e 3 mais baixas
        var todas = relatorio.Facetas.ToList();
        foreach (var f in todas.OrderByDescending(f => f.Nota).Take(3)
                             .Concat(todas.OrderBy(f => f.Nota).Take(3)))
        {
            FacetasDestaque.Add(new LinhaFacetaVm
            {
                Titulo = f.Titulo,
                Nota = f.Nota,
                Faixa = f.Faixa,
                Percentil = f.Percentil,
                Texto = f.Texto,
                Chamada = f.Chamada,
                Alpha = f.Alpha is { } a ? $"α = {a:F2}" : null
            });
        }
    }

    public ObservableCollection<LinhaDominioVm> Dominios { get; }
    public ObservableCollection<PontoRadar> Radar { get; }
    public ObservableCollection<GrupoFacetasVm> Grupos { get; } = new();
    public ObservableCollection<string> Referencias { get; }

    /// <summary>Ficha do teste feito (instrumento, frases, invertidas, facetas).</summary>
    public string FichaTeste { get; }

    /// <summary>As 3 facetas mais altas e as 3 mais baixas — o que mais te define.</summary>
    public ObservableCollection<LinhaFacetaVm> FacetasDestaque { get; } = new();

    public string BateriaNome { get; }
    public string Resumo { get; }
    public string ConfiancaTexto { get; }
    public int ConfiancaValor { get; }
    public string ConfiancaFaixa { get; }

    /// <summary>Faixa do indice de confianca (mesmo formato dos chips de faixa).</summary>
    public string Faixa => ConfiancaFaixa;

    public string ConvergenciaTexto { get; }
    public bool TemConvergencia { get; }
    public string AvisoMetodologico { get; }

    public bool TemFacetas => Grupos.Count > 0;

    public Comando ComandoRecomecar => new(_ => _shell.MostrarInicio());
}