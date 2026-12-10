using System.IO;
using Avaliador.Aplicacao;
using Avaliador.Aplicacao.Relatorio;
using Avaliador.Aplicacao.Sessao;
using Avaliador.Dominio.Instrumentos;
using Xunit;

namespace Avaliador.Dominio.Tests;

public class FluxoTests
{
    private static string CaminhoDados =>
        Path.Combine(AppContext.BaseDirectory, "Dados", "instrumentos.json");

    private static ServicoAvaliador Servico() => new(CaminhoDados);

    private static void ResponderTudo(SessaoAvaliacao sessao, int resposta)
    {
        for (var i = 0; i < sessao.Bateria.TotalItens; i++)
        {
            if (sessao.Indice != i) sessao.Voltar();
            while (sessao.Indice < i) sessao.Avancar();
            sessao.Responder(resposta);
        }
    }

    [Fact]
    public void Fluxo_completo_bateria_rapida_gera_relatorio()
    {
        var servico = Servico();
        var sessao = servico.Iniciar("Rapido");
        ResponderTudo(sessao, 4);
        Assert.True(sessao.Concluida);

        var relatorio = servico.Concluir();
        Assert.Equal(5, relatorio.Dominios.Count);
        Assert.Empty(relatorio.Facetas);
        Assert.All(relatorio.Dominios, d =>
        {
            Assert.False(string.IsNullOrWhiteSpace(d.Texto));
            Assert.InRange(d.Nota, 0, 100);
            Assert.False(string.IsNullOrWhiteSpace(d.DominioId));
        });

        // com resposta 4 em tudo, o resultado por dominio depende do equilibrio
        // de chaves de cada fator no IPIP-50 (N tem 8 itens invertidos, O so 3):
        // O (7 chaves +) pontua mais alto e N (2 chaves +) mais baixo.
        var porId = relatorio.Dominios.ToDictionary(d => d.DominioId, d => d.Nota);
        Assert.True(porId["O"] > porId["E"], $"O={porId["O"]} E={porId["E"]}");
        Assert.True(porId["E"] > porId["N"], $"E={porId["E"]} N={porId["N"]}");

        Assert.False(string.IsNullOrWhiteSpace(relatorio.Resumo));
        Assert.False(string.IsNullOrWhiteSpace(relatorio.AvisoMetodologico));
        Assert.False(string.IsNullOrWhiteSpace(relatorio.ConfiancaTexto));
        Assert.Equal(2, relatorio.Referencias.Count);
    }

    [Fact]
    public void Fluxo_completo_bateria_completa_agrupa_facetas_por_dominio()
    {
        var servico = Servico();
        var sessao = servico.Iniciar("Completo");
        ResponderTudo(sessao, 3);

        var relatorio = servico.Concluir();
        Assert.Equal(5, relatorio.Dominios.Count);
        Assert.Equal(30, relatorio.Facetas.Count);
        Assert.All(relatorio.Facetas, f =>
        {
            Assert.False(string.IsNullOrWhiteSpace(f.Texto));
            Assert.NotNull(f.Texto);
            Assert.False(string.IsNullOrWhiteSpace(f.DominioId));
        });
        Assert.Equal(50, relatorio.Dominios[0].Nota); // resposta neutra -> meio da escala
        Assert.All(relatorio.Facetas, f => Assert.Equal(50, f.Nota));
    }

    [Fact]
    public void Fluxo_bateria_ambas_tem_convergencia_entre_baterias()
    {
        var servico = Servico();
        var sessao = servico.Iniciar("Ambas");
        ResponderTudo(sessao, 3);

        var relatorio = servico.Concluir();
        Assert.Equal(5, relatorio.Dominios.Count);
        Assert.Equal(30, relatorio.Facetas.Count);
        Assert.False(string.IsNullOrWhiteSpace(relatorio.ConvergenciaTexto));
        Assert.All(relatorio.Dominios, d =>
        {
            Assert.NotNull(d.Extra);
            Assert.Contains("diferença de", d.Extra!);
        });
    }

    [Fact]
    public void Sessao_salva_retoma_e_conclui()
    {
        var servico = Servico();
        var sessao = servico.Iniciar("Completo");

        // responde 12 itens e salva
        for (var i = 0; i < 12; i++)
        {
            sessao.Responder(i % 5 + 1);
            if (i < 11) sessao.Avancar();
        }
        servico.SalvarSessao();

        // novo servico (como se a app fosse fechada e reaberta)
        var servico2 = Servico();
        Assert.True(servico2.TemSessaoAnterior);
        Assert.True(servico2.TentarRetomar(out var retomada));
        Assert.Equal("Completo", retomada.Bateria.Id);
        Assert.Equal(12, retomada.Respondidas);
        Assert.Equal(11, retomada.Indice);

        // continua ate ao fim e conclui
        ResponderTudo(retomada, 4);
        var relatorio = servico2.Concluir();
        Assert.Equal(5, relatorio.Dominios.Count);
        Assert.Equal(30, relatorio.Facetas.Count);

        // estado limpo depois de concluir
        servico2.LimparSessao();
        Assert.False(servico2.TemSessaoAnterior);
    }

    [Fact]
    public void Catalogo_referencias_cientificas_preenchidas()
    {
        var servico = Servico();
        Assert.Equal(2, servico.Referencias.Count);
        Assert.All(servico.Referencias, r => Assert.Contains("ipip.ori.org", r));
    }
}