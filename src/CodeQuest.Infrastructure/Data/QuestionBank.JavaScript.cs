using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> JavaScript() => new()
    {
        ["javascript/hello-javascript"] = Q(
            "How do you print a line in JavaScript?",
            null,
            ["console.log(\"Hi\")", "print(\"Hi\")", "echo \"Hi\"", "Console.WriteLine(\"Hi\")"], 0,
            "It is a method of the console.",
            "console.log() writes its arguments as one line."),
        ["javascript/variables-and-types"] = Q(
            "What does this program print?",
            "let a = \"3\";\nlet b = 4;\nconsole.log(a + b);",
            ["34", "7", "12", "NaN"], 0,
            "Look at the quotes around one of the values.",
            "a is a string, so + joins the two as text and gives 34."),
        ["javascript/strings-and-input"] = Q(
            "What does this print?",
            "const word = \"hero\";\nconsole.log(`${word.toUpperCase()}!`);",
            ["HERO!", "hero!", "Hero!", "${word.toUpperCase()}!"], 0,
            "The part inside ${ } is run as code.",
            "The template literal inserts the result of toUpperCase(), followed by the exclamation mark."),
        ["javascript/making-decisions"] = Q(
            "What does this print?",
            "if (\"0\") {\n  console.log(\"yes\");\n} else {\n  console.log(\"no\");\n}",
            ["yes", "no", "0", "A TypeError"], 0,
            "Is this string empty?",
            "Only the empty string is falsy. \"0\" has one character, so it counts as true."),
        ["javascript/loops"] = Q(
            "What does this print?",
            "let sum = 0;\nfor (let i = 1; i <= 4; i++) {\n  sum += i;\n}\nconsole.log(sum);",
            ["10", "6", "4", "15"], 0,
            "The condition uses <=, so the last number is included.",
            "The loop adds 1, 2, 3 and 4, which makes 10."),
        ["javascript/functions"] = Q(
            "What does this print?",
            "const twice = (n) => { n * 2; };\nconsole.log(twice(4));",
            ["undefined", "8", "4", "A SyntaxError"], 0,
            "Look at the braces and look for return.",
            "With braces an arrow function only returns what follows return. There is none here."),
        ["javascript/arrays"] = Q(
            "What does this print?",
            "const a = [1, 2, 3];\nconst b = a;\nb.push(4);\nconsole.log(a.length);",
            ["4", "3", "1", "A TypeError"], 0,
            "Does const b = a copy the array?",
            "a and b are the same array, so the new item is seen through both names."),
        ["javascript/objects"] = Q(
            "What does this print?",
            "const hero = { name: \"Ada\" };\nconsole.log(hero.hp);",
            ["undefined", "null", "0", "A TypeError"], 0,
            "The object has no property with that name.",
            "Reading a property that does not exist gives undefined, not an error."),
        ["javascript/array-methods"] = Q(
            "Which method returns a new array with only the items that pass a test?",
            null,
            ["filter", "map", "find", "forEach"], 0,
            "It sieves the items.",
            "filter keeps the items where the function returns a truthy value. find gives only the first of them."),
        ["javascript/errors-and-json"] = Q(
            "What does JSON.parse do when the text is not valid JSON?",
            null,
            ["It throws a SyntaxError", "It returns null", "It returns undefined", "It returns the text unchanged"], 0,
            "You need try and catch around it.",
            "JSON.parse throws a SyntaxError for text it can't read."),
        ["javascript/promises-and-async"] = Q(
            "What does this print?",
            "async function f() {\n  console.log(\"B\");\n}\nconsole.log(\"A\");\nsetTimeout(() => console.log(\"C\"), 0);\nf();\nconsole.log(\"D\");",
            ["A, B, D, C", "A, D, B, C", "A, C, B, D", "A, B, C, D"], 0,
            "An async function runs straight away until its first await. A timer waits.",
            "f() has no await, so B is printed at once. The timer runs only when the other code has finished."),
        ["javascript/typescript-types"] = Q(
            "What happens to the types when TypeScript code is run?",
            null,
            ["They are removed before the program runs", "They are checked again while it runs", "They make the numbers take less memory", "They turn into if statements"], 0,
            "The result is plain JavaScript.",
            "Type annotations are erased. They help before the program runs, not while it runs."),
        ["javascript/interfaces-and-unions"] = Q(
            "Which type means a value is either the string on or the string off?",
            null,
            ["\"on\" | \"off\"", "\"on\" & \"off\"", "string[]", "[\"on\", \"off\"]"], 0,
            "A union is written with one character between the choices.",
            "The | makes a union of the two literal types."),
        ["javascript/generics-and-modules"] = Q(
            "What is the type of x?",
            "function last<T>(items: T[]): T | undefined {\n  return items.at(-1);\n}\nconst x = last([\"a\", \"b\"]);",
            ["string | undefined", "T | undefined", "string[]", "any"], 0,
            "What is T when the array holds strings?",
            "T is inferred as string, and the return type adds undefined for an empty array."),
    };
}
