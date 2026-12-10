using System.IO;
using System.Text.Json;
using Avaliador.Aplicacao.Relatorio;
using Avaliador.Aplicacao.Sessao;
using Avaliador.Dominio.Escoring;
using Avaliador.Dominio.Instrumentos;
using Avaliador.Dominio.Modelos;

namespace Avaliador.Aplicacao;

/// <summary>
/// Fachada usada pela UI: carrega o catalogo, gere a sessao e persiste
/// o progresso em %APPDATA%/AvaliadorPersonalidade.
/// </summary>
public sealed class ServicoAvaliador
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public CatalogoInstrumentos Catalogo { get; }
    public IReadOnlyList<Bateria> Baterias => Catalogo.Baterias;
    public IReadOnlyList<string> Referencias => Catalogo.Referencias;
    public SessaoAvaliacao? Sessao { get; private set; }

    public ServicoAvaliador(string caminhoInstrumentos)
    {
        Catalogo = CatalogoInstrumentos.Carregar(caminhoInstrumentos);
    }

    public SessaoAvaliacao Iniciar(string bateriaId)
    {
        var bateria = Catalogo.ObterBateria(bateriaId);
        Sessao = new SessaoAvaliacao(bateria, new MotorEscoring(Catalogo));
        return Sessao;
    }

    public bool TemSessaoAnterior
    {
        get
        {
            var estado = CarregarEstado();
            return estado?.Respostas?.Count(r => r is not null) > 0;
        }
    }

    /// <summary>Resumo da sessao guardada (nome da bateria, respondidas, total),
    /// ou null se nao houver sessao a meio. Nao altera a sessao atual.</summary>
    public (string BateriaNome, int Respondidas, int Total)? ObterResumoSessao()
    {
        var estado = CarregarEstado();
        if (estado?.Respostas is null) return null;

        var respondidas = estado.Respostas.Count(r => r is not null);
        if (respondidas == 0) return null;

        try
        {
            var bateria = Catalogo.ObterBateria(estado.Bateria);
            return (bateria.Nome, respondidas, bateria.TotalItens);
        }
        catch
        {
            return null;
        }
    }

    public bool TentarRetomar(out SessaoAvaliacao sessao)
    {
        sessao = null!;
        var estado = CarregarEstado();
        if (estado is null || estado.Respostas is null) return false;
        if (estado.Respostas.Count(r => r is not null) == 0) return false;
        try
        {
            sessao = SessaoAvaliacao.Restaurar(estado.Bateria, estado.Respostas, estado.Indice, Catalogo);
            Sessao = sessao;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void SalvarSessao()
    {
        if (Sessao is null) return;
        var (id, respostas, indice) = Sessao.Exportar();
        Directory.CreateDirectory(PastaEstado);
        File.WriteAllText(CaminhoEstado, JsonSerializer.Serialize(new EstadoSessao(id, respostas, indice), Json));
    }

    public void LimparSessao()
    {
        if (File.Exists(CaminhoEstado)) File.Delete(CaminhoEstado);
        Sessao = null;
    }

    public RelatorioFinal Concluir()
    {
        if (Sessao is null) throw new InvalidOperationException("sessao nao iniciada");
        if (!Sessao.Concluida) throw new InvalidOperationException("sessao incompleta");
        return GeradorRelatorio.Gerar(Sessao.ResultadoFinal(), Referencias);
    }

    private static string PastaEstado =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AvaliadorPersonalidade");

    private static string CaminhoEstado => Path.Combine(PastaEstado, "estado.json");

    private EstadoSessao? CarregarEstado()
    {
        try
        {
            return File.Exists(CaminhoEstado)
                ? JsonSerializer.Deserialize<EstadoSessao>(File.ReadAllText(CaminhoEstado))
                : null;
        }
        catch
        {
            return null;
        }
    }

    private sealed record EstadoSessao(string Bateria, List<int?> Respostas, int Indice);
}