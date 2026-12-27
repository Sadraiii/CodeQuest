using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> MachineLearning2() => new()
    {
        ["machine-learning/linear-regression"] = Q(
            "What is the squared error for this one example?",
            "def predict(x):\n    return 3 * x + 2\n\n# for x = 4 the true value is 10",
            ["4", "-4", "16", "196"], 2,
            "Work out the prediction first, then the difference from the true value.",
            "The prediction is 3 * 4 + 2 = 14. The residual is 10 - 14 = -4, and its square is 16."),
        ["machine-learning/gradient-descent"] = Q(
            "What is w after one gradient descent step?",
            "w = 5.0\ngradient = -4.0\nrate = 0.5\nw = w - rate * gradient",
            ["3.0", "7.0", "1.0", "9.0"], 1,
            "Watch the signs: you subtract a negative number.",
            "rate * gradient is -2.0, and 5.0 - (-2.0) is 7.0. A negative gradient moves w up."),
        ["machine-learning/logistic-regression"] = Q(
            "A model gives a score z = 0 for an email. What probability does the sigmoid function turn it into?",
            "1 / (1 + math.exp(-z))",
            ["0.0", "0.5", "1.0", "It depends on the threshold"], 1,
            "What is math.exp(0)?",
            "math.exp(0) is 1, so the result is 1 / 2 = 0.5. The threshold only matters afterwards, when the probability becomes a decision."),
    };
}
