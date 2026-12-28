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
            "A logistic regression model has w = 2 and b = -6. For which x is the probability exactly 0.5?",
            "z = w * x + b\np = sigmoid(z)",
            ["0", "3", "6", "-3"], 1,
            "Which score gives a probability of 0.5?",
            "The probability is 0.5 when the score is 0. Solving 2 * x - 6 = 0 gives x = 3, the decision boundary."),
    };
}
