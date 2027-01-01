using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> Sql() => new()
    {
        ["sql/select-basics"] = Q(
            "Which part of a query says which table to read?",
            null,
            ["SELECT", "FROM", "ORDER BY", "AS"], 1,
            "It comes right after the list of columns.",
            "SELECT lists the columns and FROM names the table they come from."),
        ["sql/filtering"] = Q(
            "Which rows does this query keep?",
            "SELECT name FROM heroes WHERE level BETWEEN 3 AND 5;",
            ["Levels 3, 4 and 5", "Level 4 only", "Levels 3 and 4", "Every level except 3 to 5"], 0,
            "Think about whether the two ends count.",
            "BETWEEN includes both ends, so levels 3, 4 and 5 are kept."),
        ["sql/sorting-and-limits"] = Q(
            "What does this return?",
            "SELECT name FROM heroes ORDER BY level DESC LIMIT 1;",
            ["A hero with the highest level", "A hero with the lowest level", "Every hero, highest first", "The first hero that was added"], 0,
            "DESC puts the largest first, and LIMIT keeps one.",
            "Sorting by level from high to low and keeping one row gives a top hero."),
        ["sql/expressions-and-null"] = Q(
            "Which condition finds rows where guild has no value?",
            null,
            ["guild = NULL", "guild IS NULL", "guild == ''", "NOT guild"], 1,
            "An ordinary comparison with NULL is never true.",
            "NULL means unknown, so only IS NULL can ask whether a value is missing."),
        ["sql/aggregates"] = Q(
            "A table has 4 rows and one of them has NULL in gold. What does COUNT(gold) give?",
            null,
            ["4", "3", "0", "NULL"], 1,
            "Counting a column skips missing values.",
            "COUNT(gold) counts only the rows where gold is not NULL, so it gives 3."),
        ["sql/grouping"] = Q(
            "Which clause filters whole groups?",
            null,
            ["WHERE", "HAVING", "ORDER BY", "DISTINCT"], 1,
            "It runs after the groups have been made.",
            "HAVING filters groups and can use aggregates. WHERE filters rows before grouping."),
        ["sql/joins"] = Q(
            "Heroes has 6 rows and guilds has 3. How many rows does this give?",
            "SELECT * FROM heroes CROSS JOIN guilds;",
            ["6", "9", "18", "3"], 2,
            "Every row meets every row.",
            "A cross join pairs each of the 6 heroes with each of the 3 guilds, giving 18 rows."),
        ["sql/outer-joins"] = Q(
            "What does a LEFT JOIN do with a left row that has no match?",
            null,
            ["Keeps it and fills the right side with NULL", "Drops it", "Repeats it for every right row", "Raises an error"], 0,
            "Left means every row on that side stays.",
            "A left join keeps all left rows and uses NULL where the right side has nothing."),
        ["sql/subqueries"] = Q(
            "What is the inner query for in this statement?",
            "SELECT name FROM heroes WHERE level > (SELECT AVG(level) FROM heroes);",
            ["To work out one number to compare with", "To sort the heroes", "To join two tables", "To remove repeated names"], 0,
            "Read the part inside the brackets on its own.",
            "The inner query gives the average level, and the outer query keeps the heroes above it."),
        ["sql/changing-data"] = Q(
            "What happens to the table after this statement?",
            "UPDATE heroes SET gold = 0;",
            ["Every hero's gold becomes 0", "Only the first hero changes", "Heroes with 0 gold are removed", "Nothing, because there is no WHERE"], 0,
            "Without a condition, which rows are chosen?",
            "With no WHERE, UPDATE changes every row."),
        ["sql/designing-tables"] = Q(
            "Which constraint stops two rows from having the same name?",
            null,
            ["NOT NULL", "UNIQUE", "DEFAULT", "CHECK (name <> '')"], 1,
            "Think about the word for one of a kind.",
            "UNIQUE rejects a value that another row already has."),
        ["sql/window-functions"] = Q(
            "Three rows have coins 1, 2 and 3. How many rows does this give?",
            "SELECT coins, SUM(coins) OVER () FROM takings;",
            ["1", "3", "6", "9"], 1,
            "A window function keeps the rows.",
            "Each of the 3 rows is kept and shows the total 6 beside it."),
        ["sql/indexes-and-safety"] = Q(
            "A program puts a value from a user into a query. What is the safe way?",
            null,
            ["Pass it as a parameter", "Join it into the text with +", "Wrap it in double quotes", "Make it upper case"], 0,
            "The value should never be read as SQL.",
            "A parameter is sent separately from the command, so it can't change what the command does."),
    };
}
