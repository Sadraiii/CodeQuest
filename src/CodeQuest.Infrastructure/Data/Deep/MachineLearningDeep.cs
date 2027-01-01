using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The Dark Dome: the deeper machine learning lessons and their trial questions.</summary>
internal static class MachineLearningDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new("cross-validation", "Cross-Validation", "Test a model on every part of the data, one part at a time.", Difficulty.Intermediate,
            QuestionBank.Q(
                "10 rows are split into 5 folds. How many rows does each round train on?",
                null,
                ["8", "2", "10", "5"], 0,
                "One fold is held back.",
                "Each fold has 2 rows. The other four folds, 8 rows, are used for training.")),

        new("ensembles", "Forests & Boosting", "Let many small models vote, or fix each other's mistakes.", Difficulty.Advanced,
            QuestionBank.Q(
                "Three models are each right 70% of the time and err independently. How often is the majority right?",
                null,
                ["About 78%", "70%", "About 34%", "100%"], 0,
                "The majority is right when all three are, or exactly two are.",
                "0.7³ + 3 × 0.7² × 0.3 = 0.343 + 0.441 = 0.784. Real models are not fully independent, so the gain is smaller.")),

        new("naive-bayes", "Naive Bayes", "Classify text by counting words.", Difficulty.Intermediate,
            QuestionBank.Q(
                "A word appears 0 times in the spam training mail. Without smoothing, what is the spam score of a message containing it?",
                null,
                ["0, whatever the other words are", "1", "It is decided by the other words", "An error in every library"], 0,
                "The score is a product.",
                "One zero factor makes the whole product zero. Add-one smoothing prevents that.")),

        new("principal-components", "Principal Components", "Describe many features with a few directions.", Difficulty.Advanced,
            QuestionBank.Q(
                "All points lie exactly on the line y = 2x. How much variance does the first principal component explain?",
                null,
                ["All of it", "Half", "Two thirds", "None of it"], 0,
                "Is there any spread at right angles to the line?",
                "Every point is on one line, so a single direction holds all the variation.")),

        new("attention-and-embeddings", "Embeddings & Attention", "How words become numbers that look at each other.", Difficulty.Advanced,
            QuestionBank.Q(
                "What does softmax return for the scores [0, 0]?",
                null,
                ["[0.5, 0.5]", "[0, 0]", "[1, 1]", "[1, 0]"], 0,
                "The results always add up to 1.",
                "e⁰ is 1 for both, and 1 / (1 + 1) is a half each.")),
    ];
}
