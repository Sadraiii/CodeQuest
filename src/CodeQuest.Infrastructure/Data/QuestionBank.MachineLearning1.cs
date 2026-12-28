using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> MachineLearning1() => new()
    {
        ["machine-learning/what-is-machine-learning"] = Q(
            "You want to predict whether a message is spam from its length and its number of links. Which is the label?",
            null,
            ["The length of the message", "The number of links", "Whether the message is spam", "The number of messages in the data"], 2,
            "The label is the answer the model should give.",
            "Length and number of links are features, the inputs. Spam or not spam is the label, and predicting a category is classification."),
        ["machine-learning/data-and-splits"] = Q(
            "What is wrong with this code?",
            """
                mean = sum(values) / len(values)
                centred = [v - mean for v in values]
                train, test = centred[:80], centred[80:]
                """,
            ["The mean is computed with the test values, so information leaks into training", "A list cannot be sliced after a comprehension", "The test set must be larger than the training set", "Subtracting the mean removes the labels"], 0,
            "Which values went into mean?",
            "mean is computed from all the values, including those that end up in the test set. Split first, compute the mean from the training values, and use it on both parts."),
        ["machine-learning/nearest-neighbours"] = Q(
            "These are the known examples as (distance to the new point, label). What does a 3 nearest neighbours vote predict?",
            """
                [(0.5, "cat"), (0.9, "dog"), (1.2, "dog"), (3.0, "cat"), (3.5, "cat")]
                """,
            ["cat", "dog", "It is always a tie", "cat, because most of all five examples are cats"], 1,
            "Only the three smallest distances get a vote.",
            "The three closest are cat, dog, dog, so dog wins 2 to 1. The two cats further away have no say when k is 3."),
    };
}
