using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> MachineLearning4() => new()
    {
        ["machine-learning/k-means-clustering"] = Q(
            "A cluster has these three points. What is its new centroid?",
            "points = [(1, 2), (3, 2), (5, 8)]",
            ["(3, 4)", "(3, 2)", "(9, 12)", "(5, 8)"], 0,
            "Average the x values and the y values separately.",
            "The centroid is the mean: x = (1 + 3 + 5) / 3 = 3 and y = (2 + 2 + 8) / 3 = 4."),
        ["machine-learning/neural-networks"] = Q(
            "What does this print?",
            "def relu(z):\n    return max(0, z)\n\nprint(relu(2 * 1.5 - 4) + relu(1))",
            ["0", "1", "-1", "2"], 1,
            "Work out the first relu call. What happens to a negative sum?",
            "2 * 1.5 - 4 is -1, so relu gives 0. relu(1) is 1, and 0 + 1 is 1."),
        ["machine-learning/machine-learning-in-practice"] = Q(
            "Where should a scaler learn its mean and standard deviation?",
            null,
            ["From the training data only", "From all the data before splitting", "From the test data", "From each new example on its own"], 0,
            "Think about which data the model is allowed to see before it is tested.",
            "Fit the scaler on the training data and reuse it on test and live data. Using test data leaks information."),
    };
}
