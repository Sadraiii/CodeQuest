using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> MachineLearning3() => new()
    {
        ["machine-learning/measuring-models"] = Q(
            "A filter flags 10 emails as spam, and 6 of them really are spam. There were 12 spam emails in total. What are its precision and recall?",
            null,
            ["precision 0.60, recall 0.50", "precision 0.50, recall 0.60", "precision 0.60, recall 0.83", "precision 0.83, recall 0.50"], 0,
            "Precision divides by what was flagged. Recall divides by what was really there.",
            "Precision is 6 of the 10 flagged, 0.60. Recall is 6 of the 12 real spam emails, 0.50."),
        ["machine-learning/overfitting"] = Q(
            "These are the errors of three models. Which one should you use?",
            "model  train  validation\nA      0.02   0.91\nB      0.21   0.25\nC      0.80   0.83",
            ["A", "B", "C", "Whichever was trained last"], 1,
            "Which column tells you how a model does on data it has not seen?",
            "B has the lowest validation error. A memorises the training data, and C is too simple."),
        ["machine-learning/decision-trees"] = Q(
            "What is the Gini impurity of this group?",
            "labels = [\"ant\", \"ant\", \"bee\", \"cat\"]",
            ["0.625", "0.375", "0.500", "0.000"], 0,
            "Take 1 and subtract the square of each class's share. There are three classes.",
            "The shares are 0.5, 0.25 and 0.25, so the impurity is 1 - 0.25 - 0.0625 - 0.0625 = 0.625."),
    };
}
