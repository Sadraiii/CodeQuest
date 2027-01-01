// Prints every C# code task (forge challenges and lesson exercises) as JSON.
using System.Text.Json;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;

var tasks = ChallengeCatalog.All.Concat(LessonExerciseCatalog.All).Concat(ProjectCatalog.All.SelectMany(p => p.Steps))
    .Where(c => c.Language == CodeLanguage.CSharp)
    .DistinctBy(c => c.Slug)
    .Select(c => new
    {
        slug = c.Slug,
        solution = c.Program(c.Solutions),
        starter = c.Program(new Dictionary<string, string>()),
        tests = c.Tests.Select(t => new { input = t.Input, expected = ChallengeRules.Normalize(t.ExpectedOutput) }),
    });

Console.WriteLine(JsonSerializer.Serialize(tasks, JsonSerializerOptions.Web));
