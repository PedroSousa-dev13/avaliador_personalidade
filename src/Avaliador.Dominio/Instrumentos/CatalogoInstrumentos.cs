using System.Text.Json;
using Avaliador.Dominio.Modelos;

namespace Avaliador.Dominio.Instrumentos;

// ---- DTOs do ficheiro de dados ----

public sealed class ItemJson
{
    public string Texto { get; set; } = "";
    public string? TextoPt { get; set; }
    public string Chave { get; set; } = "+";
}

public sealed class FacetaJson
{
    public string Dominio { get; set; } = "";
    public string Faceta { get; set; } = "";
    public string Nome { get; set; } = "";
    public double? Alpha { get; set; }
    public List<ItemJson> Itens { get; set; } = new();
}

public sealed class InstrumentoJson
{
    public string Id { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Referencia { get; set; } = "";
    public List<FacetaJson> FacetaDe { get; set; } = new();
}

public sealed class BateriaJson
{
    public string Id { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Instrumento { get; set; } = "";
    public int Minutos { get; set; }
    public List<string> Dominios { get; set; } = new();
    public bool Facetas { get; set; }
    public string? Nota { get; set; }
}

public sealed class DominioJson
{
    public string Id { get; set; } = "";
    public string Nome { get; set; } = "";
    public string NomePt { get; set; } = "";
}

public sealed class CatalogoJson
{
    public List<BateriaJson> Baterias { get; set; } = new();
    public Dictionary<string, DominioJson> Dominios { get; set; } = new();
    public List<InstrumentoJson> Instrumentos { get; set; } = new();
}

/// <summary>
/// Catalogo dos instrumentos IPIP (dominio publico). Ver Dados/instrumentos.json.
/// Fonte: ipip.ori.org (Goldberg; Johnson 2014). Itens do IPIP-NEO-120 sem traducao
/// oficial: ficam no original em ingles (a versao validada). O IPIP-50 tem traducao
/// oficial portuguesa (Oliveira), aplicada apenas na bateria "Rapido".
/// </summary>
public sealed class CatalogoInstrumentos
{
    private static readonly JsonSerializerOptions Opcoes = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<Bateria> Baterias { get; private set; } = Array.Empty<Bateria>();
    public IReadOnlyDictionary<string, DominioBigFive> Dominios { get; private set; } = new Dictionary<string, DominioBigFive>();
    public IReadOnlyList<string> Referencias { get; private set; } = Array.Empty<string>();

    public static CatalogoInstrumentos Carregar(string caminhoJson)
    {
        var json = JsonSerializer.Deserialize<CatalogoJson>(File.ReadAllText(caminhoJson), Opcoes)
            ?? throw new InvalidOperationException("instrumentos.json invalido");
        var cat = new CatalogoInstrumentos();

        // facetas por instrumento
        var escalasMeta = new Dictionary<string, (string Nome, string DominioId, double? Alpha)>();
        var instrumentos = json.Instrumentos.ToDictionary(i => i.Id, i => i);
        foreach (var inst in json.Instrumentos)
        {
            foreach (var esc in inst.FacetaDe)
            {
                escalasMeta[esc.Faceta] = (esc.Nome, esc.Dominio, esc.Alpha);
            }
        }

        var dominios = json.Dominios.ToDictionary(
            d => d.Key,
            d => new DominioBigFive { Id = d.Value.Id, Nome = d.Value.Nome, NomePt = d.Value.NomePt });

        ItemQuestionario CriarItem(FacetaJson esc, ItemJson it) => new()
        {
            Texto = it.Texto,
            TextoPt = it.TextoPt,
            DominioId = esc.Dominio,
            FacetaId = esc.Faceta,
            Escalas = new List<PontuacaoEscala> { new(esc.Faceta, it.Chave[0]) }
        };

        // itens por instrumento (objetos por instrumento para as baterias nao partilharem estado)
        var itensPorInstrumento = json.Instrumentos.ToDictionary(
            i => i.Id,
            i => i.FacetaDe.SelectMany(f => f.Itens.Select(it => CriarItem(f, it))).ToList());

        var baterias = new List<Bateria>();
        foreach (var bj in json.Baterias)
        {
            var bateria = new Bateria
            {
                Id = bj.Id,
                Nome = bj.Nome,
                InstrumentoId = bj.Instrumento,
                Minutos = bj.Minutos,
                UsaFacetas = bj.Facetas,
                Nota = bj.Nota
            };

            List<ItemQuestionario> itens;
            if (bj.Id == "Ambas")
            {
                itens = Unir(itensPorInstrumento["IPIP-50"], itensPorInstrumento["IPIP-NEO-120"]);
            }
            else
            {
                // Rapido (IPIP-50): itens na traducao oficial PT; Completo (NEO-120): original em ingles
                itens = itensPorInstrumento[bj.Instrumento]
                    .Select(Clonar)
                    .ToList();
            }

            bateria.Itens = OrdenarIntercalado(itens);

            // dominios presentes nesta bateria
            foreach (var domId in bj.Dominios.Distinct())
            {
                var dom = new DominioBigFive { Id = dominios[domId].Id, Nome = dominios[domId].Nome, NomePt = dominios[domId].NomePt };
                bateria.Dominios.Add(dom);
            }

            // facetas
            if (bj.Facetas)
            {
                var facetasDoInstrumento = json.Instrumentos.First(i => i.Id == "IPIP-NEO-120").FacetaDe;
                foreach (var f in facetasDoInstrumento)
                {
                    var itensFaceta = bateria.Itens
                        .Where(x => x.FacetaId == f.Faceta)
                        .ToList();
                    var faceta = new Faceta
                    {
                        Id = f.Faceta,
                        DominioId = f.Dominio,
                        Nome = f.Nome,
                        Alpha = f.Alpha,
                        Itens = itensFaceta
                    };
                    bateria.Facetas.Add(faceta);
                    bateria.Dominios.First(d => d.Id == f.Dominio).Facetas.Add(faceta);
                }
            }

            baterias.Add(bateria);
        }

        cat.Baterias = baterias;
        cat.Dominios = baterias.SelectMany(b => b.Dominios).GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.First());
        cat.Referencias = json.Instrumentos.Select(i => $"{i.Nome}: {i.Referencia}").ToList();
        return cat;
    }

    public Bateria ObterBateria(string id) =>
        Baterias.FirstOrDefault(b => b.Id == id) ?? throw new KeyNotFoundException($"bateria '{id}' nao existe");

    // bateria "Ambas": itens unicos por texto original (ingles); itens partilhados pontuam nas duas baterias
    private static List<ItemQuestionario> Unir(List<ItemQuestionario> a, List<ItemQuestionario> b)
    {
        static string Norm(string s) => s.ToLowerInvariant().Trim().TrimEnd('.');
        var saida = new List<ItemQuestionario>();
        var porTexto = new Dictionary<string, ItemQuestionario>();
        foreach (var it in a.Concat(b))
        {
            var k = Norm(it.Texto);
            if (porTexto.TryGetValue(k, out var existente))
            {
                foreach (var esc in it.Escalas)
                {
                    if (!existente.Escalas.Any(e => e.EscalaId == esc.EscalaId))
                        existente.Escalas.Add(esc);
                }
                continue;
            }
            var novo = new ItemQuestionario
            {
                Texto = it.Texto,
                TextoPt = null, // bateria combinada fica em ingles por uniformidade
                DominioId = it.DominioId,
                FacetaId = it.FacetaId,
                Escalas = new List<PontuacaoEscala>(it.Escalas)
            };
            porTexto[k] = novo;
            saida.Add(novo);
        }
        return saida;
    }

    private static ItemQuestionario Clonar(ItemQuestionario it) => new()
    {
        Texto = it.Texto,
        TextoPt = it.TextoPt,
        DominioId = it.DominioId,
        FacetaId = it.FacetaId,
        Escalas = new List<PontuacaoEscala>(it.Escalas)
    };

    /// <summary>
    /// Ordem recomendada pela propria IPIP: itens de escalas diferentes distribuidos
    /// ao longo do questionario e alternancia entre itens +chaveados e -chaveados
    /// (evita resposta no automatico e mantem comparabilidade com estudos publicados).
    /// Implementado por round-robin entre fluxos (chave, dominio), com deslocamento
    /// de 1 entre as chaves: as primeiras saidas percorrem todos os dominios e
    /// itens consecutivos sempre tem chaves opostas.
    /// </summary>
    public static List<ItemQuestionario> OrdenarIntercalado(List<ItemQuestionario> itens)
    {
        static Queue<ItemQuestionario> Fila(IGrouping<string, ItemQuestionario> g) => new(g);

        var positivos = itens
            .Where(i => i.Escalas[0].Positiva)
            .GroupBy(i => i.DominioId)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(Fila)
            .ToList();

        var negativos = itens
            .Where(i => !i.Escalas[0].Positiva)
            .GroupBy(i => i.DominioId)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(Fila)
            .ToList();

        // ciclo: P[0], N[1], P[2], N[3], ... depois N[0], P[1], N[2], P[3], ...
        var n = Math.Max(positivos.Count, negativos.Count);
        var ordem = new List<Queue<ItemQuestionario>>();
        for (var i = 0; i < n; i++)
        {
            if (i % 2 == 0 && i < positivos.Count) ordem.Add(positivos[i]);
            if (i % 2 == 1 && i < negativos.Count) ordem.Add(negativos[i]);
        }
        for (var i = 0; i < n; i++)
        {
            if (i % 2 == 0 && i < negativos.Count) ordem.Add(negativos[i]);
            if (i % 2 == 1 && i < positivos.Count) ordem.Add(positivos[i]);
        }

        var saida = new List<ItemQuestionario>();
        while (ordem.Any(f => f.Count > 0))
        {
            foreach (var f in ordem)
            {
                if (f.Count > 0) saida.Add(f.Dequeue());
            }
        }
        return saida;
    }
}