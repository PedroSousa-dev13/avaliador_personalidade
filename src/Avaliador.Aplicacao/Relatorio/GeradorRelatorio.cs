using Avaliador.Aplicacao.Interpretacao;
using Avaliador.Dominio.Escoring;

namespace Avaliador.Aplicacao.Relatorio;

public sealed class LinhaRelatorio
{
    public required string DominioId { get; init; }
    public required string Titulo { get; init; }
    public required string Subtitulo { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public double? Alpha { get; init; }
    public required string Texto { get; init; }

    /// <summary>Chamada de uma linha (para as duas metades do relatorio).</summary>
    public required string Chamada { get; init; }
    public string? Extra { get; init; }
    public bool EhDominio { get; init; }
}

public sealed class RelatorioFinal
{
    public required string BateriaNome { get; init; }
    public required string BateriaNota { get; init; }
    public required List<LinhaRelatorio> Dominios { get; init; }
    public required List<LinhaRelatorio> Facetas { get; init; }
    public required string Resumo { get; init; }
    public required string ConfiancaTexto { get; init; }
    public required string ConvergenciaTexto { get; init; }
    public required string AvisoMetodologico { get; init; }
    public required List<string> Referencias { get; init; }
    public required int ConfiancaValor { get; init; }
    public required string ConfiancaFaixa { get; init; }

    /// <summary>Ficha do teste feito: instrumento, nº de frases e nº de frases invertidas.</summary>
    public required string InstrumentoId { get; init; }
    public required int TotalItens { get; init; }
    public required int ItensInvertidos { get; init; }
    public required bool UsaFacetas { get; init; }
}

public static class GeradorRelatorio
{
    public static RelatorioFinal Gerar(ResultadoEscoring r, IReadOnlyList<string> referencias)
    {
        var dominios = r.Dominios
            .OrderByDescending(d => d.Nota)
            .Select(d => new LinhaRelatorio
            {
                DominioId = d.DominioId,
                Titulo = d.NomePt,
                Subtitulo = $"Domínio · percentil estimado {d.Percentil} · {d.Faixa}",
                Nota = d.Nota,
                Faixa = d.Faixa,
                Percentil = d.Percentil,
                Alpha = null,
                Texto = Textos.Dominio(d.DominioId, d.Faixa),
                Chamada = Textos.ChamadaDominio(d.DominioId, d.Faixa),
                Extra = d.Divergencia is { } div
                    ? $"Convergência entre baterias: diferença de {div} pontos"
                    : null,
                EhDominio = true
            })
            .ToList();

        var facetas = r.Escalas
            .Where(e => e.Tipo == Dominio.Escoring.TipoEscala.Faceta)
            .OrderBy(e => e.DominioId).ThenBy(e => e.EscalaId)
            .Select(e => new LinhaRelatorio
            {
                DominioId = e.DominioId,
                Titulo = e.Nome,
                Subtitulo = $"Faceta · percentil estimado {e.Percentil} · {e.Faixa}",
                Nota = e.Nota,
                Faixa = e.Faixa,
                Percentil = e.Percentil,
                Alpha = e.Alpha,
                Texto = Textos.Faceta(e.EscalaId, e.Faixa),
                Chamada = Textos.ChamadaFaceta(e.EscalaId, e.Faixa),
                EhDominio = false
            })
            .ToList();

        var top = r.Dominios.OrderByDescending(d => d.Nota).ToList();
        var low = r.Dominios.OrderBy(d => d.Nota).ToList();
        var resumo = $"Seu perfil aponta para alguém com {top[0].NomePt.ToLowerInvariant()} e {top[1].NomePt.ToLowerInvariant()} " +
                     $"como marcas mais fortes, e {low[0].NomePt.ToLowerInvariant()} como traço menos acentuado. " +
                     "O detalhe por faceta mostra onde exatamente essa tendência se concentra.";

        var invertidos = r.Bateria.Itens.Count(i => i.Escalas.Any(e => !e.Positiva));

        return new RelatorioFinal
        {
            BateriaNome = r.Bateria.Nome,
            BateriaNota = r.Bateria.Nota ?? "",
            InstrumentoId = r.Bateria.InstrumentoId,
            TotalItens = r.Bateria.TotalItens,
            ItensInvertidos = invertidos,
            UsaFacetas = r.Bateria.UsaFacetas,
            Dominios = dominios,
            Facetas = facetas,
            Resumo = resumo,
            ConfiancaTexto = r.Confianca.Nota,
            ConfiancaValor = r.Confianca.Valor,
            ConfiancaFaixa = r.Confianca.Faixa,
            ConvergenciaTexto = r.ConvergenciaTexto,
            AvisoMetodologico = Textos.AvisoMetodologico,
            Referencias = referencias.ToList()
        };
    }
}