namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    private static readonly Dictionary<string, string> MachineLearning1 = new()
    {
        ["You want to predict whether a message is spam from its length and its number of links. Which is the label?"] = "Du vil forudsige, om en besked er spam, ud fra dens længde og antallet af links. Hvad er labelen?",
        ["The length of the message"] = "Beskedens længde",
        ["The number of links"] = "Antallet af links",
        ["Whether the message is spam"] = "Om beskeden er spam",
        ["The number of messages in the data"] = "Antallet af beskeder i dataene",
        ["The label is the answer the model should give."] = "Labelen er det svar, modellen skal give.",
        ["Length and number of links are features, the inputs. Spam or not spam is the label, and predicting a category is classification."] = "Længden og antallet af links er features, altså input. Spam eller ikke spam er labelen, og at forudsige en kategori er klassifikation.",
        ["What is wrong with this code?"] = "Hvad er der galt med denne kode?",
        ["The mean is computed with the test values, so information leaks into training"] = "Gennemsnittet bliver beregnet med testværdierne, så information lækker ind i træningen",
        ["A list cannot be sliced after a comprehension"] = "Man kan ikke lave en slice af en liste efter en comprehension",
        ["The test set must be larger than the training set"] = "Testdataene skal være større end træningsdataene",
        ["Subtracting the mean removes the labels"] = "Når man trækker gennemsnittet fra, forsvinder labels",
        ["Which values went into mean?"] = "Hvilke værdier indgik i mean?",
        ["mean is computed from all the values, including those that end up in the test set. Split first, compute the mean from the training values, and use it on both parts."] = "mean bliver beregnet ud fra alle værdierne, også dem, der ender i testdataene. Del først, beregn gennemsnittet ud fra træningsværdierne, og brug det på begge dele.",
        ["These are the known examples as (distance to the new point, label). What does a 3 nearest neighbours vote predict?"] = "Her er de kendte eksempler som (afstand til det nye punkt, label). Hvad forudsiger en afstemning mellem de 3 nærmeste naboer?",
        ["It is always a tie"] = "Det bliver altid uafgjort",
        ["cat, because most of all five examples are cats"] = "cat, fordi de fleste af alle fem eksempler er katte",
        ["Only the three smallest distances get a vote."] = "Kun de tre mindste afstande får en stemme.",
        ["The three closest are cat, dog, dog, so dog wins 2 to 1. The two cats further away have no say when k is 3."] = "De tre nærmeste er cat, dog, dog, så dog vinder 2 mod 1. De to katte længere væk har intet at skulle have sagt, når k er 3.",
    };
}
