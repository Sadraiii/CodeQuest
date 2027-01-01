using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    /// <summary>The hidden program behind every SQL task: builds the database from the input and runs <c>query.sql</c>.</summary>
    internal const string SqlRunner =
        """
        import sqlite3
        import sys


        def statements(script):
            # Splits a script into statements, minding semicolons inside quotes and comments.
            buffer = ""
            for piece in script.split(";"):
                buffer += piece + ";"
                if sqlite3.complete_statement(buffer):
                    yield buffer
                    buffer = ""
            if buffer.strip(" ;\n"):
                yield buffer


        def show(cursor):
            if cursor.description:
                for row in cursor:
                    print(" | ".join("NULL" if value is None else str(value) for value in row))


        # The input builds the database. Anything after "-- check" looks at it once your SQL has run.
        setup, _, check = sys.stdin.read().partition("-- check\n")
        db = sqlite3.connect(":memory:", isolation_level=None)
        db.execute("PRAGMA foreign_keys = ON")
        db.executescript(setup)
        with open("query.sql", encoding="utf-8") as file:
            query = file.read()
        try:
            for statement in statements(query):
                show(db.execute(statement))
            for statement in statements(check):
                show(db.execute(statement))
        except (sqlite3.Error, sqlite3.Warning) as error:
            sys.exit(f"SQL error: {error}")
        """;
}

public static partial class LessonExerciseCatalog
{
    /// <summary>The learner writes <c>query.sql</c>; the hidden <c>main.py</c> runs it.</summary>
    private static Challenge SqlTask(
        string lesson, string title, Difficulty difficulty, string description,
        string starter, string solution, string[] hints, ChallengeTest[] tests) =>
        Task("sql", lesson, title, difficulty, description, starter, solution, hints, tests) with
        {
            FileName = "query.sql",
            Files = [new CodeFile("main.py", SqlRunner, Hidden: true)],
        };
}
