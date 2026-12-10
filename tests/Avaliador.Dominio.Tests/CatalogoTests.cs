using System.IO;
using Avaliador.Dominio.Instrumentos;
using Avaliador.Dominio.Modelos;
using Xunit;

namespace Avaliador.Dominio.Tests;

public class CatalogoTests
{
    private static CatalogoInstrumentos Carregar() =>
        CatalogoInstrumentos.Carregar(Path.Combine(AppContext.BaseDirectory, "Dados", "instrumentos.json"));

    [Fact]
    public void Catalogo_tem_tres_baterias()
    {
        var cat = Carregar();
        Assert.Equal(3, cat.Baterias.Count);
        Assert.Contains("Rapido", cat.Baterias.Select(b => b.Id));
        Assert.Contains("Completo", cat.Baterias.Select(b => b.Id));
        Assert.Contains("Ambas", cat.Baterias.Select(b => b.Id));
    }

    [Fact]
    public void Bateria_rapida_tem_50_itens_com_traducao_pt()
    {
        var cat = Carregar();
        var rapido = cat.ObterBateria("Rapido");
        Assert.Equal(50, rapido.TotalItens);
        Assert.All(rapido.Itens, i => Assert.False(string.IsNullOrWhiteSpace(i.TextoPt)));
        Assert.All(rapido.Itens, i => Assert.False(string.IsNullOrWhiteSpace(i.Texto)));
    }

    [Fact]
    public void Bateria_completa_tem_120_itens_em_30_facetas_de_4()
    {
        var cat = Carregar();
        var completo = cat.ObterBateria("Completo");
        Assert.Equal(120, completo.TotalItens);
        Assert.Equal(30, completo.Facetas.Count);
        Assert.All(completo.Facetas, f =>
        {
            Assert.Equal(4, f.Itens.Count);
            Assert.NotNull(f.Alpha);
            Assert.InRange(f.Alpha!.Value, 0.5, 0.95);
        });
    }

    [Fact]
    public void Bateria_ambas_une_itens_partilhados_sem_repetir()
    {
        var cat = Carregar();
        var ambas = cat.ObterBateria("Ambas");
        // 120 NEO + (50 - 14 partilhados) = 156 itens unicos
        Assert.Equal(156, ambas.TotalItens);
        var textos = ambas.Itens.Select(i => i.Texto.ToLowerInvariant().Trim().TrimEnd('.')).ToList();
        Assert.Equal(textos.Count, textos.Distinct().Count());
        // itens partilhados pontuam nas duas baterias (escalas NEO e IPIP-50)
        var partilhados = ambas.Itens.Where(i => i.Escalas.Count(e => e.EscalaId.StartsWith("IPIP50-")) > 0
                                               && i.Escalas.Count(e => !e.EscalaId.StartsWith("IPIP50-")) > 0).ToList();
        Assert.Equal(14, partilhados.Count);
    }

    [Fact]
    public void Ordem_intercalada_alterna_chaves_e_distribui_dominios()
    {
        var cat = Carregar();
        var rapido = cat.ObterBateria("Rapido");
        var chaves = rapido.Itens.Select(i => i.Escalas[0].Chave).ToList();
        // nao pode comecar com 3+ itens iguais seguidos
        var maiorSequencia = 1;
        var atual = 1;
        for (var i = 1; i < chaves.Count; i++)
        {
            atual = chaves[i] == chaves[i - 1] ? atual + 1 : 1;
            maiorSequencia = Math.Max(maiorSequencia, atual);
        }
        Assert.True(maiorSequencia <= 2, $"sequencia de chaves repetidas: {maiorSequencia}");

        var dominiosInicial = rapido.Itens.Take(5).Select(i => i.DominioId).ToList();
        Assert.Equal(5, dominiosInicial.Distinct().Count());
    }

    [Fact]
    public void Todas_as_facetas_tem_texto_de_interpretacao_em_todas_as_bandas()
    {
        var cat = Carregar();
        var completo = cat.ObterBateria("Completo");
        foreach (var f in completo.Facetas)
        {
            foreach (var faixa in new[] { "alta", "média", "baixa" })
            {
                Assert.False(string.IsNullOrWhiteSpace(Avaliador.Aplicacao.Interpretacao.Textos.Faceta(f.Id, faixa)),
                    $"faceta {f.Id} sem texto para faixa {faixa}");
            }
        }
        foreach (var d in completo.Dominios)
        {
            foreach (var faixa in new[] { "alta", "média", "baixa" })
            {
                Assert.False(string.IsNullOrWhiteSpace(Avaliador.Aplicacao.Interpretacao.Textos.Dominio(d.Id, faixa)),
                    $"dominio {d.Id} sem texto para faixa {faixa}");
            }
        }
    }
}