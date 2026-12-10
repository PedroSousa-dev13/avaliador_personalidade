namespace Avaliador.Aplicacao.Interpretacao;

/// <summary>
/// Textos de interpretacao por faceta/banda. Fonte conceptual: literatura do
/// modelo Big Five (Costa & McCrae; NEO-PI-R) — redacao propria, sem citar normas.
/// </summary>
public static class Textos
{
    public static string Faceta(string facetaId, string faixa) =>
        Facetas.TryGetValue(facetaId, out var t) ? Obter(t, faixa) : "";

    public static string Dominio(string dominioId, string faixa) =>
        Dominios.TryGetValue(dominioId, out var t) ? Obter(t, faixa) : "";

    private static string Obter((string Alta, string Media, string Baixa) t, string faixa) => faixa switch
    {
        "alta" => t.Alta,
        "média" => t.Media,
        _ => t.Baixa
    };

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> Facetas = new()
    {
        ["N1"] = ("Tendência forte a preocupação, tensão e antecipação de problemas.",
                  "Preocupação moderada, proporcional às situações.",
                  "Raramente se deixa dominar por preocupação."),
        ["N2"] = ("Irrita-se com facilidade e pode explodir quando contrariado.",
                  "Irritação comedida e esporádica.",
                  "Difícil de irritar; leve com a frustração."),
        ["N3"] = ("Tendência a tristeza, desânimo e autocrítica.",
                  "Oscila entre ânimo e desânimo sem extremos.",
                  "Raramente se sente triste ou desanimado."),
        ["N4"] = ("Inibição social: receio de julgamento e vergonha em expor-se.",
                  "Desconforto social moderado em situações novas.",
                  "À vontade em situações sociais expostas."),
        ["N5"] = ("Dificuldade em resistir a tentações e impulsos de curto prazo.",
                  "Cede a impulsos de vez em quando, com controle geral.",
                  "Boa capacidade de adiar e resistir a tentações."),
        ["N6"] = ("Sob estresse, sente-se rapidamente sobrecarregado e sem recursos.",
                  "O estresse é sentido, mas dentro do manejável.",
                  "Mantém a cabeça fria em situações de pressão."),
        ["E1"] = ("Aproxima-se das pessoas com calor e interesse genuíno.",
                  "Cordial, com seletividade.",
                  "Mais reservado no contato inicial."),
        ["E2"] = ("Gosta de multidões, festas e movimento social intenso.",
                  "Aprecia companhia em doses moderadas.",
                  "Prefere grupos pequenos e ambientes calmos."),
        ["E3"] = ("Assume a liderança e diz o que pensa com naturalidade.",
                  "Lidera quando necessário, sem buscar destaque.",
                  "Deixa os outros liderarem; evita impor-se."),
        ["E4"] = ("Ritmo de vida acelerado: sempre com algo a fazer.",
                  "Atividade moderada, com pausas.",
                  "Ritmo tranquilo; aprecia a calma."),
        ["E5"] = ("Entedia-se com facilidade; precisa de estímulo e novidade.",
                  "Equilíbrio entre rotina e novidade.",
                  "Preferência pelo previsível e seguro."),
        ["E6"] = ("Humor elevado e entusiasmo contagiantes.",
                  "Humor estável, com altos e baixos.",
                  "Mais sério e contido nas emoções."),
        ["O1"] = ("Vida mental rica: fantasia, devaneio e possibilidades.",
                  "Imaginação presente quando útil.",
                  "Pensamento mais concreto e literal."),
        ["O2"] = ("Sensibilidade estética apurada; a arte importa.",
                  "Aprecia arte de forma ocasional.",
                  "Pouco impacto da arte e da estética no dia a dia."),
        ["O3"] = ("Sente as emoções com intensidade e nota-as no corpo.",
                  "Percebe as emoções com clareza razoável.",
                  "Menos atento aos próprios estados emocionais."),
        ["O4"] = ("Variedade acima de rotina; gosta de experimentar o novo.",
                  "Alterna novidade e hábito.",
                  "Apega-se ao conhecido e testado."),
        ["O5"] = ("Curiosidade intelectual: ideias abstratas desafiam e atraem.",
                  "Interesse intelectual moderado.",
                  "Preferência pelo prático e concreto."),
        ["O6"] = ("Questiona normas e tradições; mente aberta a valores diversos.",
                  "Equilíbrio entre tradição e mudança.",
                  "Valoriza tradição, ordem e normas estabelecidas."),
        ["A1"] = ("Parte do pressuposto de que as pessoas são honestas.",
                  "Confia com reservas saudáveis.",
                  "Desconfiado por padrão; verifica antes."),
        ["A2"] = ("Direto, sem joguinhos; evita manipular.",
                  "Franco, com alguma dose de tato estratégico.",
                  "Usa de esperteza e persuasão quando convém."),
        ["A3"] = ("Ajudar os outros é prioridade genuína.",
                  "Solidário de forma situacional.",
                  "Foca primeiro nas próprias necessidades."),
        ["A4"] = ("Cede antes de criar atrito; evita confronto.",
                  "Coopera, mas se posiciona quando preciso.",
                  "Confronta de frente; não evita o conflito."),
        ["A5"] = ("Humilde; não se vê acima dos outros.",
                  "Autoconfiança sem ostentação.",
                  "Consciente das próprias qualidades e assume-as."),
        ["A6"] = ("Comove-se com o sofrimento alheio e age.",
                  "Solidário, sem se deixar dominar.",
                  "Mais distante emocionalmente do sofrimento alheio."),
        ["C1"] = ("Acredita que dá conta; confia na própria competência.",
                  "Confiança moderada nas próprias capacidades.",
                  "Duvida da própria capacidade de executar."),
        ["C2"] = ("Gosta de arrumação, estrutura e coisas no lugar.",
                  "Organiza o essencial.",
                  "Desorganizado por natureza; a bagunça é tolerada."),
        ["C3"] = ("Compromissos e regras são levados a sério.",
                  "Cumpre o que promete na maior parte das vezes.",
                  "Flexível com regras e prazos."),
        ["C4"] = ("Ambicioso; vai além do que é esperado.",
                  "Esforço proporcional ao objetivo.",
                  "Faz o suficiente para passar."),
        ["C5"] = ("Começa e termina tarefas apesar do desânimo.",
                  "Disciplina com falhas pontuais.",
                  "Procrastina; dificuldade em começar."),
        ["C6"] = ("Pensa muito antes de agir; evita riscos desnecessários.",
                  "Pesa prós e contras, age sem travar.",
                  "Age primeiro, pensa depois.")
    };

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> Dominios = new()
    {
        ["N"] = ("Perfil emocionalmente reativo: sente mais e por mais tempo sob estresse.",
                 "Reatividade emocional dentro da média.",
                 "Perfil estável: pouco abalado por pressão e contratempo."),
        ["E"] = ("Sociável, expansivo; a energia vem do contato.",
                 "Meio-termo entre exposição e recuo.",
                 "Reservado; a energia vem do interior."),
        ["O"] = ("Mente aberta: curiosidade, imaginação e interesse pelo novo.",
                 "Equilíbrio entre novo e conhecido.",
                 "Prático e convencional; valoriza o que funciona."),
        ["A"] = ("Cooperativo, confiante e empático.",
                 "Colaborativo, mas realista.",
                 "Direto e competitivo; prioriza a verdade ao acordo."),
        ["C"] = ("Organizado, disciplinado e orientado a metas.",
                 "Disciplina situacional.",
                 "Espontâneo; pouco apegado a planos.")
    };

    public const string AvisoMetodologico =
        "Como ler este resultado. O IPIP é um instrumento de domínio público usado em pesquisa científica. " +
        "Com pontuações estáveis, a pessoa tende a obter perfil semelhante ao refazer o teste (confiabilidade " +
        "teste-reteste reportada na casa de 0,75–0,85) — mas personalidade não prevê com 80% de acerto como " +
        "alguém age numa situação específica: traços descrevem tendências agregadas ao longo do tempo, não " +
        "sentenças caso a caso. Os percentis aqui são ilustrativos (distribuição normal, média 50, dp 15) e não " +
        "normas calibradas. Este app é para autoconhecimento; não é diagnóstico clínico.";
}