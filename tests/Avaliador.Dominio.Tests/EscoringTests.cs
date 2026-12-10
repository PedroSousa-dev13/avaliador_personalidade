using System.IO;
using Avaliador.Dominio.Escala;
using Avaliador.Dominio.Escoring;
using Avaliador.Dominio.Instrumentos;
using Avaliador.Dominio.Modelos;
using Xunit;

namespace Avaliador.Dominio.Tests;

public class EscoringTests
{
    private static CatalogoInstrumentos Carregar() =>
        CatalogoInstrumentos.Carregar(Path.Combine(AppContext.BaseDirectory, "Dados", "instrumentos.json"));

    private static MotorEscoring Motor(CatalogoInstrumentos cat) => new(cat);

    private static List<int?> Padrao(Bateria b, int alvoChaveado)
    {
        // respostas que produzem valor chaveado = alvoChaveado em todas as escalas do item
        var r = new List<int?>();
        foreach (var item in b.Itens)
        {
            var positivos = item.Escalas.All(e => e.Positiva);
            var negativos = item.Escalas.All(e => !e.Positiva);
            Assert.True(positivos || negativos, "item partilhado com chaves opostas");
            r.Add(positivos ? alvoChaveado : 6 - alvoChaveado);
        }
        return r;
    }

    [Fact]
    public void Respostas_maximas_dao_nota_100_em_todas_as_escalas()
    {
        var cat = Carregar();
        var motor = Motor(cat);
        foreach (var id in new[] { "Rapido", "Completo" })
        {
            var b = cat.ObterBateria(id);
            var res = motor.Calcular(b, Padrao(b, 5));
            Assert.All(res.Escalas, e => Assert.Equal(100, e.Nota));
            Assert.All(res.Dominios, d => Assert.Equal(100, d.Nota));
        }
    }

    [Fact]
    public void Respostas_minimas_dao_nota_0()
    {
        var cat = Carregar();
        var motor = Motor(cat);
        foreach (var id in new[] { "Rapido", "Completo" })
        {
            var b = cat.ObterBateria(id);
            var res = motor.Calcular(b, Padrao(b, 1));
            Assert.All(res.Escalas, e => Assert.Equal(0, e.Nota));
        }
    }

    [Fact]
    public void Item_invertido_pontua_ao_contrario()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Completo");
        // N5 Imoderacao: 1 item + ("Go on binges") e 3 itens -
        var faceta = b.Facetas.First(f => f.Id == "N5");
        var respostas = new List<int?>(new int?[b.TotalItens]);
        var idx5 = b.Itens.Select((it, i) => (it, i)).Where(x => x.it.FacetaId == "N5").ToList();

        // responde "Muito preciso (5)" ao item +chaveado e "Muito impreciso (1)" aos -chaveados
        foreach (var (item, i) in idx5)
        {
            respostas[i] = item.Escalas[0].Positiva ? 5 : 1;
        }
        var res = Motor(cat).Calcular(b, respostas);
        var n5 = res.Escalas.First(e => e.EscalaId == "N5");
        Assert.Equal(100, n5.Nota);

        // agora responde o oposto: item + com 1, itens - com 5 -> tudo chaveia para 1
        foreach (var (item, i) in idx5)
        {
            respostas[i] = item.Escalas[0].Positiva ? 1 : 5;
        }
        res = Motor(cat).Calcular(b, respostas);
        n5 = res.Escalas.First(e => e.EscalaId == "N5");
        Assert.Equal(0, n5.Nota);
    }

    [Fact]
    public void Dominio_NEO_e_media_das_suas_facetas()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Completo");
        var motor = Motor(cat);
        var respostas = Padrao(b, 3); // neutro em tudo -> 50 em todas
        var res = motor.Calcular(b, respostas);
        Assert.All(res.Escalas, e => Assert.Equal(50, e.Nota));

        // pontuacao diferenciada por faceta para verificar media do dominio
        respostas = Padrao(b, 3);
        foreach (var (item, i) in b.Itens.Select((it, i) => (it, i)))
        {
            var alvo = item.FacetaId switch
            {
                "N1" or "N2" or "N3" => 5,
                "N4" or "N5" or "N6" => 1,
                _ => 3
            };
            respostas[i] = item.Escalas[0].Positiva ? alvo : 6 - alvo;
        }
        res = motor.Calcular(b, respostas);
        var domN = res.Dominios.First(d => d.DominioId == "N");
        Assert.Equal(50, domN.Nota); // 3 facetas a 100 + 3 a 0 -> media 50
    }

    [Fact]
    public void Parciais_nao_lancam_e_marcam_respondidos()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Completo");
        var vazias = new List<int?>(new int?[b.TotalItens]);
        var res = Motor(cat).Calcular(b, vazias);
        Assert.Equal(0, res.Respondidos);
        Assert.Equal(120, res.TotalItens);
        Assert.All(res.Escalas, e => Assert.Equal(0, e.Respondidos));
    }

    [Fact]
    public void Confianca_baixa_com_respostas_identicas_e_alta_com_variadas()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Rapido");
        var motor = Motor(cat);

        var retilinea = new List<int?>(new int?[b.TotalItens]);
        for (var i = 0; i < retilinea.Count; i++) retilinea[i] = 3;
        var r1 = motor.Calcular(b, retilinea);
        Assert.Equal("baixa", r1.Confianca.Faixa);

        var variada = new List<int?>();
        for (var i = 0; i < b.TotalItens; i++) variada.Add(i % 5 + 1);
        var r2 = motor.Calcular(b, variada);
        Assert.Equal("alta", r2.Confianca.Faixa);
    }

    [Fact]
    public void Percentil_ilustrativo_e_monotonico_e_dentro_de_1_a_99()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Rapido");
        var motor = Motor(cat);

        var baixo = Padrao(b, 1);
        var alto = Padrao(b, 5);
        var meio = Padrao(b, 3);

        var pBaixo = motor.Calcular(b, baixo).Dominios[0].Percentil;
        var pMeio = motor.Calcular(b, meio).Dominios[0].Percentil;
        var pAlto = motor.Calcular(b, alto).Dominios[0].Percentil;
        Assert.True(pBaixo < pMeio);
        Assert.True(pMeio < pAlto);
        Assert.InRange(pBaixo, 1, 99);
        Assert.InRange(pAlto, 1, 99);
    }

    [Fact]
    public void Convergencia_entre_baterias_aparece_em_ambas()
    {
        var cat = Carregar();
        var b = cat.ObterBateria("Ambas");
        // respostas coerentes: chaveado 4 em tudo
        var respostas = new List<int?>();
        foreach (var item in b.Itens)
        {
            var positivos = item.Escalas.All(e => e.Positiva);
            var negativos = item.Escalas.All(e => !e.Positiva);
            if (!(positivos || negativos)) { respostas.Add(4); continue; }
            respostas.Add(positivos ? 4 : 2);
        }
        var res = Motor(cat).Calcular(b, respostas);
        Assert.All(res.Dominios, d => Assert.True(d.Divergencia is not null && d.Divergencia.Value <= 20,
            $"divergencia inesperada em {d.DominioId}"));
        Assert.False(string.IsNullOrWhiteSpace(res.ConvergenciaTexto));
    }

    [Fact]
    public void Escala_likert_tem_5_ancoras()
    {
        Assert.Equal(5, EscalaLikert.Ancoras.Length);
        Assert.Equal("Muito impreciso", EscalaLikert.Descricao(1));
        Assert.Equal("Muito preciso", EscalaLikert.Descricao(5));
        Assert.False(EscalaLikert.Valida(0));
        Assert.False(EscalaLikert.Valida(6));
    }
}