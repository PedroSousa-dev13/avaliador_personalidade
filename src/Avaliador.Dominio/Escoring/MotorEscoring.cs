using Avaliador.Dominio.Instrumentos;
using Avaliador.Dominio.Modelos;
using Avaliador.Dominio.Psicometria;

namespace Avaliador.Dominio.Escoring;

public enum TipoEscala { Faceta, DominioIpip50 }

public sealed class ResultadoEscala
{
    public required string EscalaId { get; init; }
    public required string Nome { get; init; }
    public required string DominioId { get; init; }
    public required TipoEscala Tipo { get; init; }
    public double? Alpha { get; init; }
    public required int Nota { get; init; }        // 0-100
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public required int Respondidos { get; init; }
    public required int TotalItens { get; init; }
}

public sealed class ResultadoDominio
{
    public required string DominioId { get; init; }
    public required string Nome { get; init; }
    public required string NomePt { get; init; }
    public required int Nota { get; init; }
    public required string Faixa { get; init; }
    public required int Percentil { get; init; }
    public ResultadoEscala? NotaIpip50 { get; init; }
    public int? Divergencia { get; init; }
    public List<ResultadoEscala> Facetas { get; init; } = new();
}

public sealed class IndiceConfianca
{
    public required int Valor { get; init; }
    public required string Faixa { get; init; }
    public required string Nota { get; init; }
}

public sealed class ResultadoEscoring
{
    public required Bateria Bateria { get; init; }
    public required List<ResultadoDominio> Dominios { get; init; }
    public required List<ResultadoEscala> Escalas { get; init; }
    public required IndiceConfianca Confianca { get; init; }
    public required int Respondidos { get; init; }
    public required int TotalItens { get; init; }
    public string ConvergenciaTexto { get; init; } = "";
}

/// <summary>
/// Motor de escoring: itens 1-5 na escala Likert do IPIP, itens invertidos
/// pontuam (6 - resposta), nota da escala = (media dos itens chaveados - 1) x 25,
/// mapeando a escala 1-5 para 0-100 (1 -> 0, 3 -> 50, 5 -> 100).
/// </summary>
public sealed class MotorEscoring
{
    private readonly CatalogoInstrumentos _catalogo;

    public MotorEscoring(CatalogoInstrumentos catalogo)
    {
        _catalogo = catalogo;
    }

    public ResultadoEscoring Calcular(Bateria bateria, IReadOnlyList<int?> respostas)
    {
        if (respostas.Count != bateria.TotalItens)
            throw new ArgumentException("numero de respostas diferente do numero de itens da bateria");

        // acumulador por escala
        var soma = new Dictionary<string, (double Soma, int N, string Nome, string Dominio, TipoEscala Tipo, double? Alpha)>();
        foreach (var item in bateria.Itens)
        {
            foreach (var esc in item.Escalas)
            {
                if (!soma.ContainsKey(esc.EscalaId))
                {
                    var (nome, dom, alpha) = Meta(_catalogo, esc.EscalaId);
                    soma[esc.EscalaId] = (0, 0, nome, dom, TipoDe(esc.EscalaId), alpha);
                }
            }
        }

        double keyed;
        for (var i = 0; i < bateria.Itens.Count; i++)
        {
            var v = respostas[i];
            if (v is null) continue;
            var item = bateria.Itens[i];
            foreach (var esc in item.Escalas)
            {
                keyed = esc.Positiva ? v.Value : 6 - v.Value;
                var acc = soma[esc.EscalaId];
                soma[esc.EscalaId] = (acc.Soma + keyed, acc.N + 1, acc.Nome, acc.Dominio, acc.Tipo, acc.Alpha);
            }
        }

        var escalas = soma.Select(kv =>
        {
            var nota = kv.Value.N == 0 ? 0 : (kv.Value.Soma / kv.Value.N - 1) * 25;
            var n = kv.Value.N == 0 ? 0 : (int)Math.Round(nota, MidpointRounding.AwayFromZero);
            return new ResultadoEscala
            {
                EscalaId = kv.Key,
                Nome = kv.Value.Nome,
                DominioId = kv.Value.Dominio,
                Tipo = kv.Value.Tipo,
                Alpha = kv.Value.Alpha,
                Nota = n,
                Faixa = Indicadores.Faixa(n),
                Percentil = Indicadores.PercentilIlustrativo(n),
                Respondidos = kv.Value.N,
                TotalItens = bateria.Itens.Count(x => x.Escalas.Any(e => e.EscalaId == kv.Key))
            };
        }).OrderBy(e => e.DominioId).ThenBy(e => e.EscalaId).ToList();

        // dominios
        var dominios = new List<ResultadoDominio>();
        foreach (var dom in bateria.Dominios)
        {
            var ip50 = escalas.FirstOrDefault(e => e.EscalaId == "IPIP50-" + dom.Id);
            var facetasDoDom = bateria.Facetas.Where(f => f.DominioId == dom.Id).ToList();
            var facResults = facetasDoDom
                .Select(f => escalas.First(e => e.EscalaId == f.Id))
                .OrderBy(e => e.Nome)
                .ToList();

            // nota do dominio: media das 6 facetas NEO se disponivel (24 itens), senao IPIP-50 (10 itens)
            var baseNeo = facetasDoDom.Count > 0
                ? (int?)Math.Round(facResults.Average(e => e.Nota), MidpointRounding.AwayFromZero)
                : null;

            var notaFinal = baseNeo ?? ip50?.Nota ?? 0;
            var div = ip50 is not null && baseNeo is not null ? Math.Abs(baseNeo.Value - ip50.Nota) : (int?)null;

            dominios.Add(new ResultadoDominio
            {
                DominioId = dom.Id,
                Nome = dom.Nome,
                NomePt = dom.NomePt,
                Nota = notaFinal,
                Faixa = Indicadores.Faixa(notaFinal),
                Percentil = Indicadores.PercentilIlustrativo(notaFinal),
                NotaIpip50 = ip50,
                Divergencia = div,
                Facetas = facResults
            });
        }

        return new ResultadoEscoring
        {
            Bateria = bateria,
            Dominios = dominios,
            Escalas = escalas,
            Confianca = CalcularConfianca(respostas),
            Respondidos = respostas.Count(r => r is not null),
            TotalItens = bateria.TotalItens,
            ConvergenciaTexto = TextoConvergencia(dominios)
        };
    }

    private static (string Nome, string Dominio, double? Alpha) Meta(CatalogoInstrumentos cat, string escalaId)
    {
        foreach (var b in cat.Baterias)
        {
            foreach (var f in b.Facetas)
            {
                if (f.Id == escalaId) return (f.Nome, f.DominioId, f.Alpha);
            }
        }
        var domId = escalaId["IPIP50-".Length..];
        var rapido = cat.Baterias.First(b => b.Id == "Rapido");
        var nome = rapido.Dominios.First(d => d.Id == domId).NomePt;
        return (nome + " (IPIP-50)", domId, null);
    }

    private static TipoEscala TipoDe(string escalaId) =>
        escalaId.StartsWith("IPIP50-", StringComparison.Ordinal) ? TipoEscala.DominioIpip50 : TipoEscala.Faceta;

    private static IndiceConfianca CalcularConfianca(IReadOnlyList<int?> respostas)
    {
        var same = 0;
        var prev = (int?)null;
        var answered = 0;
        foreach (var v in respostas)
        {
            if (v is null) continue;
            answered++;
            if (prev is not null && prev == v) same++;
            prev = v;
        }
        if (answered < 5)
            return new IndiceConfianca
            {
                Valor = 50, Faixa = "média",
                Nota = "Poucas respostas para avaliar consistência."
            };
        var straight = same / (double)(answered - 1);
        var valor = (int)Math.Round(Math.Clamp(100 - straight * 130, 5, 100));
        var faixa = valor >= 70 ? "alta" : valor >= 40 ? "média" : "baixa";
        var nota = faixa switch
        {
            "alta" => "Suas respostas variam entre si — o perfil reflete escolhas reais, não padrão automático.",
            "média" => "Há repetições em sequência; leia o resultado com alguma ponderação.",
            _ => "Muitas respostas idênticas seguidas — o perfil pode estar diluído. Vale refazer prestando atenção em cada frase."
        };
        return new IndiceConfianca { Valor = valor, Faixa = faixa, Nota = nota };
    }

    private static string TextoConvergencia(List<ResultadoDominio> dominios)
    {
        var divs = dominios.Where(d => d.Divergencia is not null).Select(d => d.Divergencia!.Value).ToList();
        if (divs.Count == 0)
            return "";
        var media = divs.Average();
        var txt = $"Duas baterias independentes mediram os mesmos 5 domínios. Diferença média entre elas: {media:F1} pontos (0 = idênticas, 100 = opostas). ";
        txt += media <= 10
            ? "As duas medições convergem — perfil consistente."
            : media <= 25
                ? "Convergência razoável; os domínios com maior divergência merecem atenção no relatório."
                : "Divergência alta entre baterias — respostas possivelmente inconsistentes; o índice de confiança abaixo ajuda a interpretar.";
        return txt;
    }
}