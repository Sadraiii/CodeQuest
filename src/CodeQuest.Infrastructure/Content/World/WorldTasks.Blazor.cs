using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Blazor() =>
    [
        Quest("say-it-back", "Say it back", CodeLanguage.CSharp, "blazor", Difficulty.Intermediate,
            """
            Bind the parrot repeats everything you type. Bind your parent component to a text box the same way, with a
            `Value` parameter and a `ValueChanged` callback.

            The first input line is the parent's starting text. The child starts with the same `Value`. Every other line is
            an event:

            - `child <text>`: the user types in the child. If `<text>` differs from the child's `Value`, the child calls
              `ValueChanged`. The parent then prints `ValueChanged <text>`, stores the text and passes it down to the child.
              If it is the same, nothing is called.
            - `parent <text>`: the parent changes its own text and passes it down to the child. `ValueChanged` is not called.

            After every event, print `parent=<text> child=<text>`. The text is everything after the first space, and may
            contain spaces. It is never empty, and upper and lower case count as different.

            ```text
            hi
            child hi
            child hello
            parent bye now
            ```

            ```text
            parent=hi child=hi
            ValueChanged hello
            parent=hello child=hello
            parent=bye now child=bye now
            ```
            """,
            """
            string parent = Console.ReadLine()!;
            var child = new TextBox { Value = parent };
            child.ValueChanged = text =>
            {
                Console.WriteLine($"ValueChanged {text}");
                parent = text;
            };

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 2);
                if (parts[0] == "child")
                {
                    child.Type(parts[1]);
                }
                else
                {
                    parent = parts[1];
                }

                Console.WriteLine($"parent={parent} child={child.Value}");
            }

            class TextBox
            {
                public string Value { get; set; } = "";

                public Action<string>? ValueChanged { get; set; }

                // Bind repeats everything. This box should be pickier.
                public void Type(string text) => ValueChanged?.Invoke(text);
            }
            """,
            """
            string parent = Console.ReadLine()!;
            var child = new TextBox { Value = parent };
            child.ValueChanged = text =>
            {
                Console.WriteLine($"ValueChanged {text}");
                parent = text;
                child.Value = parent;
            };

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 2);
                if (parts[0] == "child")
                {
                    child.Type(parts[1]);
                }
                else
                {
                    parent = parts[1];
                    child.Value = parent;
                }

                Console.WriteLine($"parent={parent} child={child.Value}");
            }

            class TextBox
            {
                public string Value { get; set; } = "";

                public Action<string>? ValueChanged { get; set; }

                public void Type(string text)
                {
                    if (text != Value)
                    {
                        ValueChanged?.Invoke(text);
                    }
                }
            }
            """,
            [
                "When the parent gets a new text, who tells the child about it?",
                "Compare the typed text with `Value` before calling `ValueChanged`.",
                "Both places where `parent` changes must also set `child.Value`, just like a re-render passing the parameter down.",
            ],
            [
                new("hi\nchild hi\nchild hello\nparent bye now\n", "parent=hi child=hi\nValueChanged hello\nparent=hello child=hello\nparent=bye now child=bye now"),
                new("a\nchild ab\nchild ab\n", "ValueChanged ab\nparent=ab child=ab\nparent=ab child=ab"),
                new("cat\nparent dog\nchild dog\nchild cat\n", "parent=dog child=dog\nparent=dog child=dog\nValueChanged cat\nparent=cat child=cat", Hidden: true),
                new("Bind\nchild bind\nchild Polly wants a key\n", "ValueChanged bind\nparent=bind child=bind\nValueChanged Polly wants a key\nparent=Polly wants a key child=Polly wants a key", Hidden: true),
                new("x\nparent y\nparent x\nchild x\n", "parent=y child=y\nparent=x child=x\nparent=x child=x", Hidden: true),
            ]),

        Quest("who-moved", "Who moved?", CodeLanguage.CSharp, "blazor", Difficulty.Intermediate,
            """
            One item moved, and the whole list was drawn again, because it was compared by position. Compare by key instead,
            as `@key` lets Blazor do.

            The first input line holds the keys of the old list, the second line the keys of the new list, separated by
            spaces. A key appears at most once in each list, and a line may be empty (an empty list). Print three lines:

            - `kept:` the keys that are in both lists, in the order of the new list
            - `added:` the keys only in the new list, in the order of the new list
            - `removed:` the keys only in the old list, in the order of the old list

            Put one space between keys. Print `-` when a group has no keys.

            ```text
            sword map rope
            rope sword lamp
            ```

            ```text
            kept: rope sword
            added: lamp
            removed: map
            ```
            """,
            """
            string[] before = ReadKeys();
            string[] after = ReadKeys();

            Print("kept", after.Where((key, i) => i < before.Length && before[i] == key));
            Print("added", after.Where((key, i) => i >= before.Length || before[i] != key));
            Print("removed", before.Where((key, i) => i >= after.Length || after[i] != key));

            static string[] ReadKeys() => (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            static void Print(string label, IEnumerable<string> keys) =>
                Console.WriteLine($"{label}: {string.Join(' ', keys)}");
            """,
            """
            string[] before = ReadKeys();
            string[] after = ReadKeys();

            Print("kept", after.Where(key => before.Contains(key)));
            Print("added", after.Where(key => !before.Contains(key)));
            Print("removed", before.Where(key => !after.Contains(key)));

            static string[] ReadKeys() => (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            static void Print(string label, IEnumerable<string> keys)
            {
                string text = string.Join(' ', keys);
                Console.WriteLine($"{label}: {(text.Length == 0 ? "-" : text)}");
            }
            """,
            [
                "The program asks what is at the same position. What should it ask about a key instead?",
                "A key is kept when the other list contains it, wherever it is.",
                "Filter `after` with `before.Contains`, filter `before` with `after.Contains`, and handle the empty group inside `Print`.",
            ],
            [
                new("sword map rope\nrope sword lamp\n", "kept: rope sword\nadded: lamp\nremoved: map"),
                new("a b c\nc a b\n", "kept: c a b\nadded: -\nremoved: -"),
                new("\nkey lamp\n", "kept: -\nadded: key lamp\nremoved: -", Hidden: true),
                new("key lamp\n\n", "kept: -\nadded: -\nremoved: key lamp", Hidden: true),
                new("1 2 3 4\n5 4 2 6\n", "kept: 4 2\nadded: 5 6\nremoved: 1 3", Hidden: true),
            ]),

        Quest("say-it-once", "Say it once", CodeLanguage.CSharp, "blazor", Difficulty.Intermediate,
            """
            The page had one button per name, and they all said the last name. Someone fixed the crash that came first, not
            the bug.

            The first input line holds the names, separated by spaces. The second line holds the clicks: button numbers,
            separated by spaces. Button 1 belongs to the first name, and every number has a button. For each click, print
            `<number>: <name>`.

            ```text
            Ada Bo Cy
            2 1 3
            ```

            ```text
            2: Bo
            1: Ada
            3: Cy
            ```
            """,
            """
            string[] names = Console.ReadLine()!.Split(' ');

            var buttons = new List<Action>();
            for (int i = 0; i < names.Length; i++)
            {
                buttons.Add(() => Console.WriteLine($"{i + 1}: {NameAt(i)}"));
            }

            foreach (string click in Console.ReadLine()!.Split(' '))
            {
                buttons[int.Parse(click) - 1]();
            }

            // Added after a crash.
            string NameAt(int index) => names[Math.Min(index, names.Length - 1)];
            """,
            """
            string[] names = Console.ReadLine()!.Split(' ');

            var buttons = new List<Action>();
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                buttons.Add(() => Console.WriteLine($"{index + 1}: {names[index]}"));
            }

            foreach (string click in Console.ReadLine()!.Split(' '))
            {
                buttons[int.Parse(click) - 1]();
            }
            """,
            [
                "When does the code inside a button run: while the loop is going, or after it? What is `i` then?",
                "A lambda captures the variable itself, not its value. A `for` loop has one `i` for all its rounds.",
                "Give each round its own variable, declared inside the loop body, and let the lambda use that one.",
            ],
            [
                new("Ada Bo Cy\n2 1 3\n", "2: Bo\n1: Ada\n3: Cy"),
                new("Kim Lee\n1 1\n", "1: Kim\n1: Kim"),
                new("Solo\n1\n", "1: Solo", Hidden: true),
                new("a b c d e\n5 4 1 4\n", "5: e\n4: d\n1: a\n4: d", Hidden: true),
            ]),

        Secret("The quiet component", CodeLanguage.CSharp, "blazor",
            """
            This component renders all day, and nobody asked it to. Make `ShouldRender` say yes only when the screen would
            actually change.

            The component has two parameters, `title` and `score`, and two fields of its own: a click counter that starts
            at 0, and a panel that starts open. Each input line is one event:

            - `params <title> <score>`: the parent passes parameters. The title is one word, the score a whole number.
            - `click`: the click counter goes up by 1, also while the panel is closed.
            - `toggle`: closes the panel if it is open, and opens it if it is closed.
            - `tick`: a timer fires. It changes nothing.

            The markup is `<title> | score <score> | clicks <clicks>` when the panel is open, and only `<title>` when it is
            closed. The first line is always `params`, and it always renders. After each later event, render only if the
            markup differs from the markup of the last render.

            Print `render: <markup>` for each render, and `renders: <count>` after the last event.

            ```text
            params Quests 3
            tick
            params Quests 3
            toggle
            click
            toggle
            ```

            ```text
            render: Quests | score 3 | clicks 0
            render: Quests
            render: Quests | score 3 | clicks 1
            renders: 3
            ```
            """,
            """
            var component = new QuietComponent();
            int renders = 0;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "params":
                        component.SetParameters(parts[1], int.Parse(parts[2]));
                        break;
                    // The other events go here.
                }

                if (component.ShouldRender())
                {
                    renders++;
                    Console.WriteLine($"render: {component.Markup()}");
                }
            }

            Console.WriteLine($"renders: {renders}");

            class QuietComponent
            {
                private string title = "";
                private int score;

                public void SetParameters(string newTitle, int newScore)
                {
                    title = newTitle;
                    score = newScore;
                }

                public string Markup() => title;

                public bool ShouldRender() => true;
            }
            """,
            """
            var component = new QuietComponent();
            int renders = 0;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "params":
                        component.SetParameters(parts[1], int.Parse(parts[2]));
                        break;
                    case "click":
                        component.Click();
                        break;
                    case "toggle":
                        component.Toggle();
                        break;
                }

                if (component.ShouldRender())
                {
                    renders++;
                    Console.WriteLine($"render: {component.Markup()}");
                }
            }

            Console.WriteLine($"renders: {renders}");

            class QuietComponent
            {
                private string title = "";
                private int score;
                private int clicks;
                private bool open = true;
                private string? shown;

                public void SetParameters(string newTitle, int newScore)
                {
                    title = newTitle;
                    score = newScore;
                }

                public void Click() => clicks++;

                public void Toggle() => open = !open;

                public string Markup() => open ? $"{title} | score {score} | clicks {clicks}" : title;

                public bool ShouldRender()
                {
                    string next = Markup();
                    if (next == shown)
                    {
                        return false;
                    }

                    shown = next;
                    return true;
                }
            }
            """,
            [
                "Which events can leave the screen looking exactly as before? Is it enough to look at which event it was?",
                "Remember what was rendered last. `Markup()` already tells you what the screen would show now.",
                "Keep the last rendered markup in a `string?` field. `ShouldRender` compares it with `Markup()`, and stores the new one only when they differ.",
            ],
            [
                new("params Quests 3\ntick\nparams Quests 3\ntoggle\nclick\ntoggle\n", "render: Quests | score 3 | clicks 0\nrender: Quests\nrender: Quests | score 3 | clicks 1\nrenders: 3"),
                new("params Bag 1\nclick\nparams Bag 2\ntick\n", "render: Bag | score 1 | clicks 0\nrender: Bag | score 1 | clicks 1\nrender: Bag | score 2 | clicks 1\nrenders: 3"),
                new("params Map 5\ntoggle\nparams Map 9\nclick\ntick\nparams Cave 9\n", "render: Map | score 5 | clicks 0\nrender: Map\nrender: Cave\nrenders: 3", Hidden: true),
                new("params Log 0\ntick\ntick\ntick\n", "render: Log | score 0 | clicks 0\nrenders: 1", Hidden: true),
                new("params Den 4\ntoggle\nparams Den 7\nparams Den 4\ntoggle\nparams Den 4\n", "render: Den | score 4 | clicks 0\nrender: Den\nrender: Den | score 4 | clicks 0\nrenders: 3", Hidden: true),
            ]),
    ];
}
