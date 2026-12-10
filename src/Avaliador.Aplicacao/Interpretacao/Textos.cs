namespace Avaliador.Aplicacao.Interpretacao;

/// <summary>
/// Textos de interpretacao por faceta/banda. Fonte conceptual: literatura do
/// modelo Big Five (Costa & McCrae; NEO-PI-R) — redacao propria, sem citar normas.
///
/// Dois niveis de leitura, de proposito:
/// <list type="bullet">
/// <item><c>Chamada*</c> — uma linha, para as duas metades do relatorio (caber num ecra);</item>
/// <item><c>*</c> — leitura completa: o que significa na pratica, com exemplo concreto,
/// para a seccao de detalhe. Nunca diagnostica: descreve tendencias.</item>
/// </list>
/// </summary>
public static class Textos
{
    /// <summary>Chamada curta de uma faceta (uma linha).</summary>
    public static string ChamadaFaceta(string facetaId, string faixa) =>
        ChamadasFacetas.TryGetValue(facetaId, out var t) ? Obter(t, faixa) : "";

    /// <summary>Leitura completa de uma faceta (o que significa na pratica).</summary>
    public static string Faceta(string facetaId, string faixa) =>
        Facetas.TryGetValue(facetaId, out var t) ? Obter(t, faixa) : "";

    /// <summary>Chamada curta de um dominio (uma linha).</summary>
    public static string ChamadaDominio(string dominioId, string faixa) =>
        ChamadasDominios.TryGetValue(dominioId, out var t) ? Obter(t, faixa) : "";

    /// <summary>Leitura completa de um dominio (o que significa na pratica).</summary>
    public static string Dominio(string dominioId, string faixa) =>
        Dominios.TryGetValue(dominioId, out var t) ? Obter(t, faixa) : "";

    private static string Obter((string Alta, string Media, string Baixa) t, string faixa) => faixa switch
    {
        "alta" => t.Alta,
        "média" => t.Media,
        _ => t.Baixa
    };

    // ---------------------------------------------------------------- chamadas (1 linha)

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> ChamadasFacetas = new()
    {
        ["N1"] = ("Antecionas problemas e vives em vigilância.", "Preocupação proporcional às situações.", "Raramente te deixa dominar por preocupação."),
        ["N2"] = ("Irritas-te com facilidade e a resposta sai antes do filtro.", "Irritação comedida e esporádica.", "Difícil de irritar."),
        ["N3"] = ("Tendência a desânimo e autocrítica.", "Ânimo que oscila sem extremos.", "Raramente te sentes desanimado."),
        ["N4"] = ("Inibição social: receio de julgamento.", "Desconforto social moderado.", "À vontade em situações expostas."),
        ["N5"] = ("Impulsividade: o agora ganha ao depois.", "Cedes a impulsos, com controle geral.", "Boa capacidade de adiar."),
        ["N6"] = ("Sob estresse, sente-te sobrecarregado.", "O estresse é sentido, mas dentro do manejável.", "Mantém a cabeça fria sob pressão."),
        ["E1"] = ("Aproximas-te com calor e interesse genuíno.", "Cordial, com seletividade.", "Mais reservado no contato inicial."),
        ["E2"] = ("Gostas de multidões, festas e movimento.", "Companhia em doses moderadas.", "Preferir grupos pequenos e ambientes calmos."),
        ["E3"] = ("Assumes a liderança e dizes o que pensas.", "Lideras quando necessário.", "Deixas os outros liderarem."),
        ["E4"] = ("Ritmo de vida acelerado.", "Atividade moderada, com pausas.", "Ritmo tranquilo."),
        ["E5"] = ("Aborrece-te com facilidade; precisas de estímulo.", "Equilíbrio entre rotina e novidade.", "Preferência pelo previsível."),
        ["E6"] = ("Humor elevado e entusiasmo contagiantes.", "Humor estável.", "Mais sério e contido nas emoções."),
        ["O1"] = ("Vida mental rica: fantasia e devaneio.", "Imaginação presente quando útil.", "Pensamento mais concreto e literal."),
        ["O2"] = ("Sensibilidade estética apurada.", "Aprecias arte de forma ocasional.", "Pouco impacto da estética no dia a dia."),
        ["O3"] = ("Sentes as emoções com intensidade e nota-las no corpo.", "Percebes as emoções com clareza razoável.", "Menos atento aos próprios estados."),
        ["O4"] = ("Variedade acima de rotina.", "Alternas novidade e hábito.", "Apega-te ao conhecido e testado."),
        ["O5"] = ("Curiosidade intelectual: ideias abstractas atraem-te.", "Interesse intelectual moderado.", "Preferência pelo prático e concreto."),
        ["O6"] = ("Questionas normas e tradições.", "Equilíbrio entre tradição e mudança.", "Valorizas tradição e normas estabelecidas."),
        ["A1"] = ("Partes do pressuposto de que as pessoas são honestas.", "Confias com reservas saudáveis.", "Desconfiado por padrão."),
        ["A2"] = ("Directo, sem joguinhos.", "Franco, com alguma dose de tato estratégico.", "Usas de esperteza e persuasão quando convém."),
        ["A3"] = ("Ajudar os outros é prioridade genuína.", "Solidário de forma situacional.", "Focas primeiro nas próprias necessidades."),
        ["A4"] = ("Cedes antes de criar atrito.", "Cooperas, mas posicionas-te quando preciso.", "Confrontas de frente."),
        ["A5"] = ("Humilde; não te vês acima dos outros.", "Autoconfiança sem ostentação.", "Consciente das próprias qualidades."),
        ["A6"] = ("Comoves-te com o sofrimento alheio e ages.", "Solidário, sem te deixares dominar.", "Mais distante do sofrimento alheio."),
        ["C1"] = ("Acreditas que dá conta; confias na própria competência.", "Confiança moderada nas capacidades.", "Dúvidas da própria capacidade."),
        ["C2"] = ("Gostas de arrumação e estrutura.", "Organizas o essencial.", "A bagunça é tolerada."),
        ["C3"] = ("Compromissos e regras são levados a sério.", "Cumpris o que prometes na maior parte das vezes.", "Flexível com regras e prazos."),
        ["C4"] = ("Ambicioso; vais além do que é esperado.", "Esforço proporcional ao objetivo.", "Fazes o suficiente para passar."),
        ["C5"] = ("Começas e terminas apesar do desânimo.", "Disciplina com falhas pontuais.", "Procrastinas; custa começar."),
        ["C6"] = ("Pensas muito antes de agir.", "Pesas prós e contras, ages sem travar.", "Ages primeiro, pensas depois."),
    };

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> ChamadasDominios = new()
    {
        ["N"] = ("Perfil emocionalmente reativo: sente mais e por mais tempo sob estresse.", "Reatividade emocional dentro da média.", "Perfil estável: pouco abalado por pressão e contratempo."),
        ["E"] = ("Sociável, expansivo; a energia vem do contato.", "Meio-termo entre exposição e recuo.", "Reservado; a energia vem do interior."),
        ["O"] = ("Mente aberta: curiosidade, imaginação e interesse pelo novo.", "Equilíbrio entre novo e conhecido.", "Prático e convencional; valoriza o que funciona."),
        ["A"] = ("Cooperativo, confiante e empático.", "Colaborativo, mas realista.", "Directo e competitivo; prioriza a verdade ao acordo."),
        ["C"] = ("Organizado, disciplinado e orientado a metas.", "Disciplina situacional.", "Espontâneo; pouco apegado a planos."),
    };

    // ---------------------------------------------------------------- leituras completas

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> Dominios = new()
    {
        // N — Neuroticismo (reatividade emocional)
        ["N"] = ("Sentes as coisas com intensidade e o efeito dura: uma crítica constrange-te durante horas, um " +
                 "problema pequeno ocupa a mente muito depois de resolvido, e o corpo reage (aperto no peito, " +
                 "insónia) antes de conseguires nomear o que se passa. Não é fragilidade — é um sistema de alarme " +
                 "mais sensível, e tem um lado forte: detetar riscos e mudanças de humor nos outros mais cedo. " +
                 "O que gerir: sob pressão decides melhor depois de uma pausa do que em cima da emoção.",
                 "Reages dentro da curva: sentes o stresse sem ficares paralisado por ele. Uma discussão aborrece-te " +
                 "mas passa; um imprevisto irrita-te mas não te tira o sono. Conseguues pesar prós e contras com a " +
                 "emoção a um volume razoável — em contexto de pressão isso é vantagem: não evaporas, mas também " +
                 "não decides com o primeiro impulso.",
                 "És difícil de abanar: o que deixaria outros horas a remoer, levas com estranha calma, e em crise " +
                 "és a pessoa que os outros procuram. O risco do outro lado: por sentires pouco, podes subestimar o " +
                 "tamanho de um problema — ou a preocupação de quem o sente — e adiar a agir. Calma não é ausência " +
                 "de risco: é sinalização mais fraca, e às vezes o alarme toca baixo porque simplesmente não se ouve."),

        // E — Extroversão
        ["E"] = ("Recarregias com gente: precisas de pensar em voz alta, preferes uma conversa a um relatório, e um " +
                 "“vamos?” a um “depois vejo”. Em grupo assumis o espaço da conversa com naturalidade. O que gerir: " +
                 "podes falar antes de ter tudo pensado, e a tua energia às vezes abafa quem processa em silêncio.",
                 "Gostas de gente, mas não vives disso. Conseguues liderar e falar em público quando é preciso, e " +
                 "voltar ao silêncio sem sofrer. És mais versátil — o que dá jeito em ambientes com gente expansiva " +
                 "e gente calada.",
                 "Recarregias sozinho ou com poucos: preferires preparar a improvisar, e ouvir a falar. Isso não é " +
                 "timidez — é direcção: a tua energia vem de dentro, e o mundo social custa energia em vez de ta dar. " +
                 "Quanto melhor escolheres os poucos contextos onde a investis, melhor rendes."),

        // O — Abertura a experiências
        ["O"] = ("Gostas de ideias por elas mesmas: questionas o “faz-se sempre assim”, derivas para hipóteses, e uma " +
                 "conversa sobre um conceito abstracto entretém-te. Aprendes sozinho e por interesse. O outro lado: o " +
                 "novo pode ser mais aliciante que o acabar — começas muito e acabas alguns.",
                 "Equilibras o novo e o conhecido: explorar quando compensa, ficar no testado quando não. Consegues ser " +
                 "prático sem abdicar de curiosidade — o que em geral produz decisões mais robustas que qualquer um " +
                 "dos extremos.",
                 "És prático: o que importa é funcionar. Preferires o que conheces, desconfias de teoria sem aplicação " +
                 "e resolves pelo concreto — és confiável na execução. O risco: podes descartar cedo uma ideia nova " +
                 "ou uma pessoa diferente exactamente por serem novos."),

        // A — Amabilidade
        ["A"] = ("Partes do princípio de que as pessoas são boas e dás o benefício da dúvida. Evitas atrito, cedes " +
                 "para manter a paz e gastas energia a ajudar — em equipa, és cola. O risco: podes calar o que precisa " +
                 "de ser dito e carregar o que não é teu, e depois chamar-lhe “ser simpático”.",
                 "Colaboras sem te ananares: cooperas quando o objectivo pede, e dizes o que tem de ser dito quando " +
                 "toca. É a posição mais funcional na maior parte dos ambientes de trabalho — não gastas capital " +
                 "social nem deixas os outros passarem por cima.",
                 "És directo: dizes o que vês, mesmo quando incomoda, e o acordo não vem antes da verdade. Em negociação, " +
                 "és quem faz as perguntas difíceis. O risco: o que é honesto pode sair como agressão, e às vezes o " +
                 "atrito que crias não vale o que defendias."),

        // C — Conscienciosidade
        ["C"] = ("Cumprir o que prometes é parte de quem és: planeias, começas cedo, e o desconforto de deixar algo a " +
                 "meio é maior que o desconforto de o fazer. És a pessoa em quem se confia sem supervisão. O risco: a " +
                 "meta pode tornar-se mais importante que a razão dela — e descansar pode parecer falhar.",
                 "Fazes o que é preciso, com disciplina selectiva: onde o objectivo importa, vais até ao fim; onde não, " +
                 "deixas andar. És realista com prazos — o perfil clássico de quem entrega de forma sustentável.",
                 "Improvisas melhor do que planeias: preferires começar já e corrigir pelo caminho, e as regras " +
                 "sentem-se como sugestões. Em ambientes rígidos isso parece desleixo; em contextos que mudam rápido, é " +
                 "adaptabilidade. O risco concreto: o que fazes na última hora é bom, mas a última hora chega sempre."),
    };

    public static readonly Dictionary<string, (string Alta, string Media, string Baixa)> Facetas = new()
    {
        // ---- N — Neuroticismo
        ["N1"] = ("Antecionas o que pode correr mal e prepares-te para o pior: releias a mensagem antes de enviar e " +
                  "pensas no “e se” durante o mergulho. A vigilância é constante, e o descanso mental é raro.",
                  "Preocupas-te na medida do problema: a ansiedade aparece quando é útil e desaparece quando passa.",
                  "Dificilmente perdes sono a antecipar; assumis que as coisas se resolvem e vás."),
        ["N2"] = ("A contrariedade chega rápido e sobe: um atraso de cinco minutos estraga-te a manhã, e a resposta " +
                  "sai antes do filtro. Arrependes-te depois, mas o estrago está feito.",
                  "Irritas-te, mas a curva é curta: sente-se, passa, e não fica nada de fora.",
                  "És difícil de tirar do sério — o que irrita os outros parece-te ruído."),
        ["N3"] = ("O ânimo desce com facilidade e a autocrítica é o primeiro som: quando algo falha, ouves primeiro o " +
                  "que tu fizeste mal, e durante mais tempo do que o que fizeste bem.",
                  "Tens dias cinzentos sem que eles virem semanas; o ânimo volta sozinho.",
                  "Raramente te deixas levar pelo desânimo; a tendência natural é para cima."),
        ["N4"] = ("Ser observado a custo: evitas ser o centro da sala e falas menos quando sente olhos postos em ti — " +
                  "a reunião é boa, a apresentação da reunião já não.",
                  "Desconfortável em palco, normal no resto; estranhas-te e passas.",
                  "Falas igual com uma pessoa ou cem; expor-te não te pesa."),
        ["N5"] = ("O agora ganha ao depois: comes o que planeaste não comer, clicas no que não ias ver, compras o que " +
                  "não precisavas. A recompensa imediata tem mais peso que a razão.",
                  "Cedes de vez em quando, com a régua geral a funcionar.",
                  "Consegues adiar sem sofrer muito — a recompensa imediata não tem grande poder sobre ti."),
        ["N6"] = ("Em pressão, sente primeiro o corpo: a mente fica cheia e a capacidade de decidir cai. Precisas de " +
                  "estrutura externa (listas, prazos, alguém a organizar) para funcionar sob estresse.",
                  "Sentes a pressão, mas consegues continuar a funcionar dentro dela.",
                  "Em crise ficas mais lúcido, não menos; os outros pedem-te calma porque tu a tens."),

        // ---- E — Extroversão
        ["E1"] = ("Sorris, perguntas pelo outro, comes com a conversa — aproximas-te por interesse genuíno, não por " +
                  "educação. O estranho deixa de o ser em minutos.",
                  "Cordial com selecção: fácil com quem conheces, mais contido com estranhos.",
                  "Menos expansivo no primeiro contato: levas tempo a aquecer, e às vezes nem isso."),
        ["E2"] = ("Gostas do movimento: festa cheia, grupo grande, barulho de gente — a energia sobe com a sala.",
                  "Companhia em doses: um jantar com amigos, não uma semana deles.",
                  "Grupos pequenos e ambientes calmos; uma festa grande cansa-te antes de te divertir."),
        ["E3"] = ("Dizes o que pensas e assumis a liderança sem pedir licença — em discussão, a tua opinião chega " +
                  "primeiro, e o silêncio dos outros lê-se como concordância.",
                  "Lideras quando é preciso, sem buscar destaque; dizes o que tens a dizer sem sitiar.",
                  "Deixas os outros liderarem e evitas impor-te, mesmo quando tens razão — e às vezes a razão perde-se."),
        ["E4"] = ("Ritmo alto: sempre com algo a fazer, e o nada fazer parece perda de tempo. Parar obriga-te a parar.",
                  "Activo com pausas; o descanso não te parece falta de produtividade.",
                  "Ritmo tranquilo: preferir menos coisas, bem feitas, a uma lista cheia."),
        ["E5"] = ("Aborrece-te com facilidade: precisas de estímulo, novidade, e o risco é parte do divertimento. A " +
                  "rotina sustentada cansa-te antes de dar resultados.",
                  "Alternas novidade e rotina sem precisar de nenhum extremo.",
                  "Preferires o previsível: o mesmo caminho, o mesmo prato, o mesmo plano — e está bem."),
        ["E6"] = ("O entusiasmo vem fácil e é contagioso: ris alto, falas do que gostas, e o ânimo sobe a sala inteira.",
                  "Humor estável, com altos e baixos normais.",
                  "Mais sério e contido nas emoções: sentes, mas mostras pouco — e os outros podem ler isso como frieza."),

        // ---- O — Abertura
        ["O1"] = ("A vida mental é povoada: devaneios, histórias, cenários que não vão acontecer — e isso é um refúgio, " +
                  "não uma falha. A monotonia da rotina cansa-te.",
                  "Imaginas quando é útil, e voltas quando toca.",
                  "Pensamento mais concreto e literal: o que está à frente, não o que podia estar."),
        ["O2"] = ("A beleza importa-te de forma medível: uma sala mal arranjada incomoda-te, uma música certa muda-te " +
                  "o dia, e o feio cansa.",
                  "Aprecias arte de forma ocasional, quando alguém ta põe à frente.",
                  "Pouco impacto da estética no dia: a arte é boa, mas não decide nada por ti."),
        ["O3"] = ("Sentes com nitidez e localizas no corpo: sabes nomear o que sente e quando começou — o que ajuda a " +
                  "decidir, e às vezes a sofrer mais cedo.",
                  "Percebes as emoções com clareza razoável, com atrasos normais.",
                  "Menos atento aos próprios estados: às vezes só percebes que estavas mal quando já passou."),
        ["O4"] = ("Variedade acima de tudo: novo restaurante, novo caminho, novo país — a repetição cansa-te antes do habitual.",
                  "Alternas novidade e hábito sem drama.",
                  "Apega-te ao conhecido e testado: o mesmo sítio, o mesmo prato — e saboreias isso."),
        ["O5"] = ("Ideias abstractas atraem-te: uma discussão sobre um conceito entretém-te mais que a maioria das " +
                  "conversas, e aprender é fim em si mesmo.",
                  "Interesse intelectual moderado: pensas, mas para resolver.",
                  "Preferires o prático e concreto: teoria sem aplicação parece conversa a mais."),
        ["O6"] = ("Questionas normas e tradições; a autoridade tem de convencer-te, não basta existir. Regras sem " +
                  "justificação sentem-se como prisão.",
                  "Equilibras tradição e mudança: mudas o que não serve, preservas o que funciona.",
                  "Valorizas tradição, ordem e normas estabelecidas — e a desobediência ao estabelecido incomoda-te."),

        // ---- A — Amabilidade
        ["A1"] = ("Acreditas no que as pessoas dizem até prova em contrário, e comes com boas intenções por defeito — " +
                  "o que te torna fácil de enganar e fácil de gostar.",
                  "Confias com reservas saudáveis: o benefício da dúvida existe, mas tem limite.",
                  "Desconfias por padrão e verificas antes — o que te poupa decepções e às vezes custa-te relações."),
        ["A2"] = ("Directo, sem joguinhos: dizes o que queres e o manipular parece-te perda de tempo. Em cenários " +
                  "políticos, isso é uma vantagem e um risco.",
                  "Franco, com alguma dose de tato estratégico quando o contexto pede.",
                  "Usas de esperteza e persuasão quando convém; a verdade total não é sempre a melhor jogada."),
        ["A3"] = ("Ajudar os outros é prioridade genuína: dás tempo, dinheiro e atenção antes de te pedirem — e às " +
                  "vezes antes de teres para dar.",
                  "Solidário de forma situacional: ajudas quando está ao teu alcance.",
                  "Focas primeiro nas próprias necessidades — e isso não é maldade, é ordem."),
        ["A4"] = ("Cedes antes de criar atrito: a paz vale mais que a razão, e evitas o confronto mesmo quando ele é " +
                  "necessário. O preço aparece depois, em ressentimento silencioso.",
                  "Cooperas, mas posicionas-te quando é preciso.",
                  "Confrontas de frente; não evitas o conflito quando ele é necessário."),
        ["A5"] = ("Humilde: não te veis acima dos outros, e o elogio deixa-te desconfortável — o que às vezes esconde " +
                  "trabalho que devia ser visto.",
                  "Autoconfiança sem ostentação: sabes o que vales sem o precisar dizer.",
                  "Consciente das próprias qualidades e assumis-as — o que outros podem ler como arrogância."),
        ["A6"] = ("Comoves-te com o sofrimento alheio e ages: ouves, ajudas, e levas o problema contigo durante horas. " +
                  "Sabes ouvir, e esse é um dom raro.",
                  "Solidário, sem te deixares dominar pelo problema dos outros.",
                  "Mais distante emocionalmente do sofrimento alheio: ajudas se puderes, mas não sente a dor dele."),

        // ---- C — Conscienciosidade
        ["C1"] = ("Acreditas que dá conta: comes um desafio novo sem esperar autorização, e o “não sei fazer isto” é " +
                  "seguido de “ainda”. O risco é aceitares mais do que cabes.",
                  "Confiança moderada: avalias, e se pudeste aprender a tempo, vás.",
                  "Dúvidas da própria capacidade: pedis mais confirmação do que precisarias, e às vezes não chegas a tentar."),
        ["C2"] = ("Gostas de arrumação e estrutura: as coisas no lugar, listas feitas, e a desarrumação dos outros " +
                  "incomoda-te. Encontrar algo leva segundos.",
                  "Organizas o essencial; a desordem não te tira o sono.",
                  "Desorganizado por natureza: a pilha funciona até precisares de encontrar algo nela."),
        ["C3"] = ("Compromissos e regras são levados a série: se disseste que fazias, fazias — e o outro lado pode " +
                  "contar com isso sem verificar.",
                  "Cumpris o que prometis na maior parte das vezes, com falhas normais.",
                  "Flexível com regras e prazos: o combinado é um ponto de partida."),
        ["C4"] = ("Ambicioso: vais além do que é esperado e a meta é o combustível. Em equipa, és quem puxa o padrão " +
                  "para cima — e às vezes para além do razoável.",
                  "Esforço proporcional ao objectivo: trabalhas o que vale a pena.",
                  "Fazes o suficiente para passar; a ambição de ter mais não te move."),
        ["C5"] = ("Começas e terminas apesar do desânimo: a tarefa chata é chata, e fazes-a na mesma. O risco é medires " +
                  "o teu valor pelo que entregaste esta semana.",
                  "Disciplina com falhas pontuais: a maior parte das vezes comes.",
                  "Procrastinas; começar é a parte difícil, e o prazo é o motor."),
        ["C6"] = ("Pensas muito antes de agir: pesas os cenários e os riscos desnecessários são poucos. O risco é o " +
                  "oposto: a oportunidade passa enquanto decides.",
                  "Pesas prós e contras ages sem travar.",
                  "Ages primeiro, pensas depois: a intuição é rápida e às vezes acerta."),
    };

    public const string AvisoMetodologico =
        "Como ler este resultado. O IPIP é um instrumento de domínio público usado em pesquisa científica. " +
        "Com pontuações estáveis, a pessoa tende a obter perfil semelhante ao refazer o teste (confiabilidade " +
        "teste-reteste reportada na casa de 0,75–0,85) — mas personalidade não prevê com 80% de acerto como " +
        "alguém age numa situação específica: traços descrevem tendências agregadas ao longo do tempo, não " +
        "sentenças caso a caso. Os percentis aqui são ilustrativos (distribuição normal, média 50, dp 15) e não " +
        "normas calibradas. Este app é para autoconhecimento; não é diagnóstico clínico.";
}