namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    private static readonly Dictionary<string, string> MachineLearning4 = new()
    {
        ["A cluster has these three points. What is its new centroid?"] = "En cluster har disse tre punkter. Hvad er dens nye centroid?",
        ["Average the x values and the y values separately."] = "Tag gennemsnittet af x-værdierne og y-værdierne hver for sig.",
        ["The centroid is the mean: x = (1 + 3 + 5) / 3 = 3 and y = (2 + 2 + 8) / 3 = 4."] = "Centroiden er gennemsnittet: x = (1 + 3 + 5) / 3 = 3 og y = (2 + 2 + 8) / 3 = 4.",
        ["Work out the first relu call. What happens to a negative sum?"] = "Regn det første kald af relu ud. Hvad sker der med en negativ sum?",
        ["2 * 1.5 - 4 is -1, so relu gives 0. relu(1) is 1, and 0 + 1 is 1."] = "2 * 1.5 - 4 er -1, så relu giver 0. relu(1) er 1, og 0 + 1 er 1.",
        ["Where should a scaler learn its mean and standard deviation?"] = "Hvor skal en scaler lære sit gennemsnit og sin standardafvigelse fra?",
        ["From the training data only"] = "Kun fra træningsdata",
        ["From all the data before splitting"] = "Fra alle data, før de deles",
        ["From the test data"] = "Fra testdata",
        ["From each new example on its own"] = "Fra hvert nyt eksempel for sig",
        ["Think about which data the model is allowed to see before it is tested."] = "Tænk over, hvilke data modellen må se, før den testes.",
        ["Fit the scaler on the training data and reuse it on test and live data. Using test data leaks information."] = "Fit scaleren på træningsdata, og genbrug den på testdata og nye data. Bruger du testdata, lækker der information.",
    };
}
