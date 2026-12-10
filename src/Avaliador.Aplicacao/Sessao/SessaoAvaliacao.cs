using Avaliador.Dominio.Escala;
using Avaliador.Dominio.Escoring;
using Avaliador.Dominio.Instrumentos;
using Avaliador.Dominio.Modelos;

namespace Avaliador.Aplicacao.Sessao;

/// <summary>
/// Sessao de resposta: mantem a bateria escolhida, as respostas na ordem
/// intercalada definida pelo catalogo e permite resultado parcial (painel progressivo).
/// </summary>
public sealed class SessaoAvaliacao
{
    private readonly MotorEscoring _motor;

    public SessaoAvaliacao(Bateria bateria, MotorEscoring motor)
    {
        Bateria = bateria;
        _motor = motor;
        Respostas = new List<int?>(new int?[bateria.TotalItens]);
    }

    public Bateria Bateria { get; }
    public IReadOnlyList<ItemQuestionario> Itens => Bateria.Itens;
    public List<int?> Respostas { get; }
    public int Indice { get; private set; }

    public ItemQuestionario ItemAtual => Bateria.Itens[Indice];
    public bool TemAnterior => Indice > 0;
    public int Respondidas => Respostas.Count(r => r is not null);
    public bool Concluida => Respondidas == Bateria.TotalItens;
    public double Progresso => Bateria.TotalItens == 0 ? 0 : Respondidas / (double)Bateria.TotalItens;

    public void Responder(int valor)
    {
        if (!EscalaLikert.Valida(valor))
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "use 1-5");
        Respostas[Indice] = valor;
    }

    public void Avancar()
    {
        if (Indice < Bateria.TotalItens - 1) Indice++;
    }

    public void Voltar()
    {
        if (Indice > 0) Indice--;
    }

    public ResultadoEscoring ResultadoParcial() => _motor.Calcular(Bateria, Respostas);
    public ResultadoEscoring ResultadoFinal() => _motor.Calcular(Bateria, Respostas);

    public (string BateriaId, List<int?> Respostas, int Indice) Exportar() => (Bateria.Id, Respostas.ToList(), Indice);

    public static SessaoAvaliacao Restaurar(string bateriaId, List<int?> respostas, int indice, CatalogoInstrumentos catalogo)
    {
        var bateria = catalogo.ObterBateria(bateriaId);
        var s = new SessaoAvaliacao(bateria, new MotorEscoring(catalogo));
        for (var i = 0; i < Math.Min(respostas.Count, s.Respostas.Count); i++) s.Respostas[i] = respostas[i];
        s.Indice = Math.Clamp(indice, 0, s.Bateria.TotalItens - 1);
        return s;
    }
}