namespace Avaliador.Dominio.Modelos;

/// <summary>Escala em que um item pontua, com a sua chave de direcao (+ normal, - invertida).</summary>
public sealed record PontuacaoEscala(string EscalaId, char Chave)
{
    public bool Positiva => Chave == '+';
}

/// <summary>Item do questionario. O mesmo item pode pontuar em varias escalas (baterias combinadas).</summary>
public sealed class ItemQuestionario
{
    public required string Texto { get; init; }
    public string? TextoPt { get; init; }
    public required string DominioId { get; init; }
    public string? FacetaId { get; init; }
    public required List<PontuacaoEscala> Escalas { get; init; }
    public string Exibicao => TextoPt ?? Texto;
}

public sealed class Faceta
{
    public required string Id { get; init; }
    public required string DominioId { get; init; }
    public required string Nome { get; init; }
    public double? Alpha { get; init; }
    public required List<ItemQuestionario> Itens { get; init; }
}

public sealed class DominioBigFive
{
    public required string Id { get; init; }
    public required string Nome { get; init; }
    public required string NomePt { get; init; }
    public List<ItemQuestionario> Itens { get; init; } = new();
    public List<Faceta> Facetas { get; init; } = new();
}

public sealed class Bateria
{
    public required string Id { get; init; }
    public required string Nome { get; init; }
    public required string InstrumentoId { get; init; }
    public int Minutos { get; init; }
    public bool UsaFacetas { get; init; }
    public string? Nota { get; init; }
    public List<DominioBigFive> Dominios { get; init; } = new();
    public List<Faceta> Facetas { get; init; } = new();
    public List<ItemQuestionario> Itens { get; set; } = new();
    public int TotalItens => Itens.Count;
}