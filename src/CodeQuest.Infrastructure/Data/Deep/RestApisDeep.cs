using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The Far Frontier: the deeper rest-apis lessons and their trial questions.</summary>
internal static class RestApisDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new("controllers", "Controllers", "Attribute routing, parameter binding and automatic validation with [ApiController].", Difficulty.Intermediate,
            QuestionBank.Q(
                "A client posts {\"name\":\"Ada\"} to this [ApiController] action. What happens?",
                """
                public class NewHero
                {
                    public string Name { get; set; } = "";

                    [Required]
                    public int Level { get; set; }
                }

                [HttpPost]
                public IActionResult Create(NewHero hero) => Ok(hero.Level);
                """,
                ["400, because Level is required", "200 with the body 0", "500, because Level is null", "415, because Level is missing"], 1,
                "Which value does an int property have when nothing sets it?",
                "An int can't be null, so a missing Level is 0 and [Required] is satisfied. Declare int? to reject a missing value.")),

        new("error-handling", "Error Handling", "One problem details shape for every failure, and where exceptions belong.", Difficulty.Intermediate,
            QuestionBank.Q(
                "In .NET 10, an IExceptionHandler returns true for an exception. What does the exception handler middleware log for it by default?",
                null,
                ["An error with the stack trace", "A warning with the message only", "Nothing: the handler has to log it itself", "An information entry with the status code"], 2,
                "Returning true says the exception is taken care of.",
                "Since .NET 10 the middleware records no diagnostics for handled exceptions. Log in the handler, or set SuppressDiagnosticsCallback.")),

        new("caching-and-concurrency", "Caching & Concurrency", "Cache-Control, ETags and If-Match: skip repeat work and stop lost updates.", Difficulty.Advanced,
            QuestionBank.Q(
                "The hero's current ETag is the weak tag W/\"4\". A client sends PUT with If-Match: W/\"4\" to a server that follows the HTTP standard. What is the result?",
                null,
                ["200, because the tags are identical", "304 Not Modified", "412 Precondition Failed", "428 Precondition Required"], 2,
                "If-Match and If-None-Match do not compare tags the same way.",
                "If-Match uses strong comparison, and a weak tag never matches strongly, even against itself. Use strong ETags for updates.")),

        new("rate-limiting", "Rate Limiting", "Limit callers fairly and tell them when to come back.", Difficulty.Advanced,
            QuestionBank.Q(
                "A fixed window allows 100 requests per minute. What is the most one caller can get through within two seconds?",
                null,
                ["100", "200", "About 3", "101"], 1,
                "Think about the moment one window ends and the next begins.",
                "100 at the very end of one window and 100 at the start of the next. A sliding window or token bucket smooths this out.")),

        new("testing-apis", "Testing APIs", "Integration tests through the real pipeline, with fakes only where they help.", Difficulty.Advanced,
            QuestionBank.Q(
                "All unit tests of a handler method pass, but the live endpoint lets anonymous users delete heroes. Which test would have caught it?",
                null,
                ["Another unit test of the method", "A test that sends a DELETE without credentials through WebApplicationFactory", "A test of the Hero class", "A load test of the database"], 1,
                "Authorization is not part of the method body.",
                "Authorization runs in the pipeline before the method. Only a request sent through the pipeline shows that it is missing.")),
    ];
}
