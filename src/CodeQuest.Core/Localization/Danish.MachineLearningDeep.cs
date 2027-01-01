namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>The Dark Dome: lesson titles, summaries, trial questions and answer options.</summary>
    private static Dictionary<string, string> MachineLearningDeep => new()
    {
        ["The Dark Dome"] = "Den Mørke Kuppel",
        ["Where the big telescope is. It starts with testing a model more than once."] = "Her står den store kikkert. Det begynder med at teste en model mere end én gang.",
        ["Cross-Validation"] = "Krydsvalidering",
        ["Test a model on every part of the data, one part at a time."] = "Test en model på alle dele af dataene, en del ad gangen.",
        ["10 rows are split into 5 folds. How many rows does each round train on?"] = "10 rækker deles i 5 folds. Hvor mange rækker træner hver runde på?",
        ["One fold is held back."] = "Ét fold holdes tilbage.",
        ["Each fold has 2 rows. The other four folds, 8 rows, are used for training."] = "Hvert fold har 2 rækker. De fire andre folds, 8 rækker, bruges til træning.",
        ["Forests & Boosting"] = "Skove og boosting",
        ["Let many small models vote, or fix each other's mistakes."] = "Lad mange små modeller stemme eller rette hinandens fejl.",
        ["Three models are each right 70% of the time and err independently. How often is the majority right?"] = "Tre modeller har hver ret 70 % af tiden og fejler uafhængigt af hinanden. Hvor ofte har flertallet ret?",
        ["The majority is right when all three are, or exactly two are."] = "Flertallet har ret, når alle tre har det, eller præcis to har.",
        ["0.7³ + 3 × 0.7² × 0.3 = 0.343 + 0.441 = 0.784. Real models are not fully independent, so the gain is smaller."] = "0,7³ + 3 × 0,7² × 0,3 = 0,343 + 0,441 = 0,784. Rigtige modeller er ikke helt uafhængige, så gevinsten er mindre.",
        ["About 78%"] = "Cirka 78 %",
        ["70%"] = "70 %",
        ["About 34%"] = "Cirka 34 %",
        ["100%"] = "100 %",
        ["Naive Bayes"] = "Naive Bayes",
        ["Classify text by counting words."] = "Klassificér tekst ved at tælle ord.",
        ["A word appears 0 times in the spam training mail. Without smoothing, what is the spam score of a message containing it?"] = "Et ord forekommer 0 gange i spam-træningsmailene. Hvad er spamscoren uden smoothing for en besked, der indeholder det?",
        ["The score is a product."] = "Scoren er et produkt.",
        ["One zero factor makes the whole product zero. Add-one smoothing prevents that."] = "En enkelt faktor på nul gør hele produktet til nul. Smoothing med læg-én-til forhindrer det.",
        ["0, whatever the other words are"] = "0, uanset hvad de andre ord er",
        ["It is decided by the other words"] = "Den afgøres af de andre ord",
        ["An error in every library"] = "En fejl i alle biblioteker",
        ["Principal Components"] = "Principal components",
        ["Describe many features with a few directions."] = "Beskriv mange features med få retninger.",
        ["All points lie exactly on the line y = 2x. How much variance does the first principal component explain?"] = "Alle punkter ligger præcist på linjen y = 2x. Hvor meget varians forklarer den første principal component?",
        ["Is there any spread at right angles to the line?"] = "Er der nogen spredning vinkelret på linjen?",
        ["Every point is on one line, so a single direction holds all the variation."] = "Alle punkter ligger på en linje, så én retning rummer al variationen.",
        ["All of it"] = "Det hele",
        ["Half"] = "Halvdelen",
        ["Two thirds"] = "To tredjedele",
        ["None of it"] = "Intet af det",
        ["Embeddings & Attention"] = "Embeddings og attention",
        ["How words become numbers that look at each other."] = "Hvordan ord bliver til tal, der ser på hinanden.",
        ["What does softmax return for the scores [0, 0]?"] = "Hvad returnerer softmax for scorerne [0, 0]?",
        ["The results always add up to 1."] = "Resultaterne giver altid 1 tilsammen.",
        ["e⁰ is 1 for both, and 1 / (1 + 1) is a half each."] = "e⁰ er 1 for begge, og 1 / (1 + 1) er en halv til hver.",
    };
}
