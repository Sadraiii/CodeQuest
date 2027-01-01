using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> Architecture() => new()
    {
        ["architecture/what-is-architecture"] = Q(
            "Which decision is hardest to undo later?",
            null,
            ["The wording of a button", "The way all data is stored", "The name of a variable", "The order of two functions"], 1,
            "Think about how much code depends on it.",
            "Code all over the system relies on how data is stored, so changing it is costly."),
        ["architecture/coupling-and-cohesion"] = Q(
            "A change to how a Hero stores items breaks the report code. What is the problem?",
            null,
            ["High coupling", "High cohesion", "Too few classes", "A slow loop"], 0,
            "The report knows too much.",
            "The report depends on the insides of Hero. That is tight coupling."),
        ["architecture/information-hiding"] = Q(
            "What should a module hide?",
            null,
            ["Its public method names", "The decisions that are likely to change", "Everything, so nothing can call it", "Its error messages"], 1,
            "Callers should survive the change.",
            "Hiding a likely change keeps it inside one module."),
        ["architecture/layers"] = Q(
            "In three layers, where does the rule \"a level is 100 XP\" live?",
            null,
            ["Presentation", "Domain", "Data", "In every layer"], 1,
            "It is a rule of the game.",
            "The domain holds the rules, so every screen uses the same one."),
        ["architecture/dependency-inversion"] = Q(
            "What lets a test replace the email sender with a fake?",
            null,
            ["The sender is passed in from outside", "The rules import the email library", "The sender is a global variable", "The test runs faster"], 0,
            "Who creates the sender?",
            "When the sender is handed in, the test can hand in its own."),
        ["architecture/ports-and-adapters"] = Q(
            "In ports and adapters, which dependency is right?",
            null,
            ["The rules on the database adapter", "The database adapter on the rules' port", "Both on the screen", "Neither may know anything"], 1,
            "Dependencies point inwards.",
            "The adapter implements the port that the middle defines."),
        ["architecture/domain-modelling"] = Q(
            "Which is a value object?",
            null,
            ["A player's account", "An amount of 5 gold", "A particular order", "A user session"], 1,
            "Two with the same contents are equal.",
            "Money has no identity of its own, so its value is what matters."),
        ["architecture/events"] = Q(
            "What is an event?",
            null,
            ["A request to do something", "A report that something already happened", "A kind of database", "A function that returns a value"], 1,
            "Its name is usually in the past tense.",
            "An event states a fact and leaves reactions to subscribers."),
        ["architecture/commands-and-queries"] = Q(
            "What does this print?",
            """
                stack = [1, 2]

                def take():
                    return stack.pop()

                print(take(), take(), len(stack))
                """,
            ["2 1 0", "2 2 2", "1 2 0", "2 1 2"], 0,
            "take changes the list every time.",
            "take removes the last item and returns it, so two calls empty the list."),
        ["architecture/monoliths-and-services"] = Q(
            "What does a call over the network add that a function call doesn't have?",
            null,
            ["It can fail or time out on its way", "It can take arguments", "It can return a value", "It can be named"], 0,
            "Think of a lost message.",
            "The network can drop or delay messages, so calls need timeouts and handling."),
        ["architecture/designing-for-failure"] = Q(
            "Which request is safe to retry without extra care?",
            null,
            ["Read a player's score", "Charge a card", "Send a welcome email", "Add 10 gold"], 0,
            "Which can be done twice with no new effect?",
            "Reading changes nothing. The others do something again each time."),
        ["architecture/caching-and-scaling"] = Q(
            "What is the danger of a cache that is never cleared?",
            null,
            ["It returns old values", "It makes the database faster", "It removes the data", "It stops the program from scaling"], 0,
            "The cache holds copies.",
            "If the data changes and the copy stays, readers see old values."),
        ["architecture/decisions-and-change"] = Q(
            "What does an architecture decision record keep?",
            null,
            ["Only the final code", "The reasons and consequences of a choice", "The meeting times", "A list of bugs"], 1,
            "Code shows what, not why.",
            "The record tells a later reader why the choice was made."),
    };
}
