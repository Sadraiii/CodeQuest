using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> JavaScript =>
    [
        Task("javascript", "hello-javascript", "Greet the newcomer", Difficulty.Beginner,
            """
            Read a name. Greet that person on one line, then print `Welcome to JavaScript.` on the next.

            ```text
            Ada
            ```

            ```text
            Hello, Ada
            Welcome to JavaScript.
            ```
            """,
            """
            const name = readLine();

            // Greet the person with their name, then add the second line
            console.log("Hello,");
            """,
            """
            const name = readLine();

            console.log("Hello,", name);
            console.log("Welcome to JavaScript.");
            """,
            [
                "Give `console.log` two values with a comma between them, and it adds the space for you.",
                "Each `console.log` prints its own line. The second one prints plain text in quotes.",
            ],
            [
                Show("Ada\n", "Hello, Ada\nWelcome to JavaScript."),
                Hide("Grace\n", "Hello, Grace\nWelcome to JavaScript."),
            ]) with
            {
                Pieces = new(
                    """
                    const name = «readLine()»;

                    console.«log»(«"Hello,"», «name»);
                    console.log(«"Welcome to JavaScript."»);
                    """,
                    "\"name\"", "print"),
            },

        Task("javascript", "variables-and-types", "Count the gold", Difficulty.Beginner,
            """
            You have some gold and get a reward. The input is two whole numbers, one per line: your gold, then the reward. Print the new total, then the type of that total.

            ```text
            100
            30
            ```

            ```text
            Total: 130
            number
            ```
            """,
            """
            const gold = readLine();
            const reward = readLine();

            // The input is text, so + glues it together
            const total = gold + reward;
            console.log("Total:", total);
            console.log(typeof total);
            """,
            """
            const gold = Number(readLine());
            const reward = Number(readLine());

            const total = gold + reward;
            console.log("Total:", total);
            console.log(typeof total);
            """,
            [
                "`readLine()` gives text. Turn each line into a number before you add.",
                "`Number(\"100\")` gives the number 100.",
            ],
            [
                Show("100\n30\n", "Total: 130\nnumber"),
                Hide("7\n5\n", "Total: 12\nnumber"),
                Hide("0\n250\n", "Total: 250\nnumber"),
            ]) with
            {
                Pieces = new(
                    """
                    const gold = «Number»(readLine());
                    const reward = Number(«readLine()»);

                    const total = «gold + reward»;
                    console.log("Total:", «total»);
                    console.log(«typeof» total);
                    """,
                    "String", "\"gold + reward\""),
            },

        Task("javascript", "strings-and-input", "Tidy the name tag", Difficulty.Beginner,
            """
            A name was typed carelessly, with spaces around it and random capitals. Print it with the first letter in upper case and the rest in lower case, followed by its number of letters.

            ```text
              mERLIN  
            ```

            ```text
            Merlin (6 letters)
            ```
            """,
            """
            const raw = readLine();

            // Clean up the name before you print it
            console.log(`${raw} (${raw.length} letters)`);
            """,
            """
            const raw = readLine();

            const clean = raw.trim().toLowerCase();
            const name = clean[0].toUpperCase() + clean.slice(1);
            console.log(`${name} (${name.length} letters)`);
            """,
            [
                "First `trim()` the spaces away and make everything lower case.",
                "Upper-case `clean[0]` and add `clean.slice(1)`, which is the rest of the text.",
            ],
            [
                Show("  mERLIN  \n", "Merlin (6 letters)"),
                Hide("ada\n", "Ada (3 letters)"),
                Hide("   GRACE\n", "Grace (5 letters)"),
            ]) with
            {
                Pieces = new(
                    """
                    const raw = readLine();

                    const clean = raw.«trim»().«toLowerCase»();
                    const name = clean[«0»].toUpperCase() + clean.slice(«1»);
                    console.log(`${name} (${name.«length»} letters)`);
                    """,
                    "size", "2"),
            },

        Task("javascript", "making-decisions", "Award the medal", Difficulty.Beginner,
            """
            Read a score from 0 to 100 and print the medal: `gold` for 90 or more, `silver` for 70 or more, `bronze` for 50 or more, otherwise `no medal`.

            ```text
            75
            ```

            ```text
            silver
            ```
            """,
            """
            const score = Number(readLine());

            if (score >= 50) {
              console.log("bronze");
            } else {
              console.log("no medal");
            }
            """,
            """
            const score = Number(readLine());

            if (score >= 90) {
              console.log("gold");
            } else if (score >= 70) {
              console.log("silver");
            } else if (score >= 50) {
              console.log("bronze");
            } else {
              console.log("no medal");
            }
            """,
            [
                "The first true condition wins, so test the highest limit first.",
                "Use `else if` for each further medal, and a plain `else` for no medal.",
            ],
            [
                Show("75\n", "silver"),
                Hide("90\n", "gold"),
                Hide("50\n", "bronze"),
                Hide("49\n", "no medal"),
                Hide("70\n", "silver"),
            ]) with
            {
                Pieces = new(
                    """
                    const score = Number(readLine());

                    if (score «>=» «90») {
                      console.log("gold");
                    } «else if» (score >= «70») {
                      console.log("silver");
                    } else if (score >= «50») {
                      console.log("bronze");
                    } «else» {
                      console.log("no medal");
                    }
                    """,
                    ">", "else when"),
            },

        Task("javascript", "loops", "Launch countdown", Difficulty.Beginner,
            """
            Read a whole number `n` (1 or more). Count down from `n` to 1, one number per line, then print `Lift off!`.

            ```text
            3
            ```

            ```text
            3
            2
            1
            Lift off!
            ```
            """,
            """
            const n = Number(readLine());

            // Print n, n - 1, ... down to 1
            console.log(n);
            console.log("Lift off!");
            """,
            """
            const n = Number(readLine());

            for (let i = n; i >= 1; i--) {
              console.log(i);
            }
            console.log("Lift off!");
            """,
            [
                "Start `i` at `n`, keep going while `i >= 1`, and use `i--` to step down.",
                "`Lift off!` goes after the loop, so it is printed only once.",
            ],
            [
                Show("3\n", "3\n2\n1\nLift off!"),
                Hide("1\n", "1\nLift off!"),
                Hide("5\n", "5\n4\n3\n2\n1\nLift off!"),
            ]) with
            {
                Pieces = new(
                    """
                    const n = Number(readLine());

                    «for» (let i = «n»; i «>=» 1; «i--») {
                      console.log(«i»);
                    }
                    console.log("Lift off!");
                    """,
                    "i++", "<="),
            },

        Task("javascript", "functions", "Damage calculator", Difficulty.Beginner,
            """
            Write the function `damage(attack, defence)`. It returns the attack minus the defence, but never less than 0. The program reads the two numbers and prints the result.

            ```text
            15
            4
            ```

            ```text
            Damage: 11
            ```
            """,
            """
            function damage(attack, defence) {
              // Return the damage, never below 0
              return attack;
            }

            const attack = Number(readLine());
            const defence = Number(readLine());
            console.log("Damage:", damage(attack, defence));
            """,
            """
            function damage(attack, defence) {
              const hit = attack - defence;
              return Math.max(hit, 0);
            }

            const attack = Number(readLine());
            const defence = Number(readLine());
            console.log("Damage:", damage(attack, defence));
            """,
            [
                "Subtract first. Then make sure a negative result becomes 0.",
                "`Math.max(hit, 0)` gives the larger of the two, so it is never below 0.",
            ],
            [
                Show("15\n4\n", "Damage: 11"),
                Hide("3\n10\n", "Damage: 0"),
                Hide("8\n8\n", "Damage: 0"),
                Hide("40\n1\n", "Damage: 39"),
            ]) with
            {
                Pieces = new(
                    """
                    «function» damage(attack, defence) {
                      const hit = «attack - defence»;
                      «return» Math.«max»(hit, «0»);
                    }

                    const attack = Number(readLine());
                    const defence = Number(readLine());
                    console.log("Damage:", damage(attack, defence));
                    """,
                    "min", "print"),
            },

        Task("javascript", "arrays", "Pack the bag", Difficulty.Beginner,
            """
            Each input line is an item. Read them all into an array. Print how many there are, the first, the last, and then all of them separated by `, `. There is at least one item.

            ```text
            rope
            torch
            map
            ```

            ```text
            Items: 3
            First: rope
            Last: map
            rope, torch, map
            ```
            """,
            """
            const bag = [];
            let item = readLine();
            // Keep reading until there are no more lines
            bag.push(item);

            console.log("Items:", bag.length);
            """,
            """
            const bag = [];
            let item = readLine();
            while (item !== undefined) {
              bag.push(item);
              item = readLine();
            }

            console.log("Items:", bag.length);
            console.log("First:", bag[0]);
            console.log("Last:", bag.at(-1));
            console.log(bag.join(", "));
            """,
            [
                "Loop `while (item !== undefined)`: push the item, then read the next line.",
                "`bag[0]` is the first, `bag.at(-1)` is the last, and `bag.join(\", \")` makes one line.",
            ],
            [
                Show("rope\ntorch\nmap\n", "Items: 3\nFirst: rope\nLast: map\nrope, torch, map"),
                Hide("gem\n", "Items: 1\nFirst: gem\nLast: gem\ngem"),
                Hide("a\nb\nc\nd\ne\n", "Items: 5\nFirst: a\nLast: e\na, b, c, d, e"),
            ]) with
            {
                Pieces = new(
                    """
                    const bag = [];
                    let item = readLine();
                    while (item !== «undefined») {
                      bag.«push»(item);
                      item = readLine();
                    }

                    console.log("Items:", bag.«length»);
                    console.log("First:", bag[«0»]);
                    console.log("Last:", bag.at(«-1»));
                    console.log(bag.«join»(", "));
                    """,
                    "pop", "1"),
            },

        Task("javascript", "objects", "Count the loot", Difficulty.Intermediate,
            """
            Each input line is the name of an item you picked up. Count them with an object, and print each item once as `name x count`, in the order it was first picked up. Then print `Kinds: ` and the number of different items.

            ```text
            gem
            rope
            gem
            ```

            ```text
            gem x 2
            rope x 1
            Kinds: 2
            ```
            """,
            """
            const counts = {};

            for (let item = readLine(); item !== undefined; item = readLine()) {
              // Add one to this item's count
              counts[item] = 1;
            }

            console.log(counts);
            """,
            """
            const counts = {};

            for (let item = readLine(); item !== undefined; item = readLine()) {
              counts[item] = (counts[item] ?? 0) + 1;
            }

            for (const [name, count] of Object.entries(counts)) {
              console.log(`${name} x ${count}`);
            }
            console.log("Kinds:", Object.keys(counts).length);
            """,
            [
                "A name you have not seen gives `undefined`. `counts[item] ?? 0` turns that into 0.",
                "`Object.entries(counts)` gives pairs of name and count, and `Object.keys(counts).length` counts the kinds.",
            ],
            [
                Show("gem\nrope\ngem\n", "gem x 2\nrope x 1\nKinds: 2"),
                Hide("potion\n", "potion x 1\nKinds: 1"),
                Hide("map\nkey\nkey\nmap\nkey\nbow\n", "map x 2\nkey x 3\nbow x 1\nKinds: 3"),
            ]),

        Task("javascript", "array-methods", "The scoreboard", Difficulty.Intermediate,
            """
            Each line is a player as `name,score`. Print the names of the players with a score of 50 or more, highest score first, separated by `, ` (or `nobody`). Then print `Total: ` and the sum of all scores. No two players have the same score.

            ```text
            Ada,72
            Bo,31
            Cy,90
            ```

            ```text
            Cy, Ada
            Total: 193
            ```
            """,
            """
            const players = [];
            for (let line = readLine(); line !== undefined; line = readLine()) {
              const [name, score] = line.split(",");
              players.push({ name, score: Number(score) });
            }

            // Filter, sort and add up
            const passed = players;
            console.log(passed.map((p) => p.name).join(", "));
            """,
            """
            const players = [];
            for (let line = readLine(); line !== undefined; line = readLine()) {
              const [name, score] = line.split(",");
              players.push({ name, score: Number(score) });
            }

            const passed = players.filter((p) => p.score >= 50).sort((a, b) => b.score - a.score);
            console.log(passed.map((p) => p.name).join(", ") || "nobody");
            console.log("Total:", players.reduce((sum, p) => sum + p.score, 0));
            """,
            [
                "`filter` first, then `sort((a, b) => b.score - a.score)` for highest first.",
                "An empty string is falsy, so `text || \"nobody\"` covers an empty list. `reduce` with start value 0 adds the scores.",
            ],
            [
                Show("Ada,72\nBo,31\nCy,90\n", "Cy, Ada\nTotal: 193"),
                Hide("Di,10\nEd,20\n", "nobody\nTotal: 30"),
                Hide("Fay,50\nGus,100\nHal,9\nIda,61\n", "Gus, Ida, Fay\nTotal: 220"),
            ]),

        Task("javascript", "errors-and-json", "Read the save files", Difficulty.Intermediate,
            """
            Each line should be a saved hero as JSON, such as `{"name":"Ada","hp":80}`. For each line print `name: hp`. If the line is not valid JSON, print `bad line`. If it is valid but `hp` is not a number, print `missing hp`. Every valid line is an object with a `name`.

            ```text
            {"name":"Ada","hp":80}
            oops
            {"name":"Bo"}
            ```

            ```text
            Ada: 80
            bad line
            missing hp
            ```
            """,
            """
            for (let line = readLine(); line !== undefined; line = readLine()) {
              // This crashes on the first broken line
              const hero = JSON.parse(line);
              console.log(`${hero.name}: ${hero.hp}`);
            }
            """,
            """
            function readHero(line) {
              const hero = JSON.parse(line);
              if (typeof hero.hp !== "number") {
                throw new Error("missing hp");
              }
              return hero;
            }

            for (let line = readLine(); line !== undefined; line = readLine()) {
              try {
                const hero = readHero(line);
                console.log(`${hero.name}: ${hero.hp}`);
              } catch (error) {
                console.log(error instanceof SyntaxError ? "bad line" : error.message);
              }
            }
            """,
            [
                "Put `try` and `catch` inside the loop, so one bad line does not stop the rest.",
                "`JSON.parse` throws a `SyntaxError`. Throw your own `Error` when `typeof hero.hp !== \"number\"`.",
            ],
            [
                Show("{\"name\":\"Ada\",\"hp\":80}\noops\n{\"name\":\"Bo\"}\n", "Ada: 80\nbad line\nmissing hp"),
                Hide("{\"name\":\"Cy\",\"hp\":0}\n{\"name\":\"Di\",\"hp\":\"9\"}\n{name: 'Ed'}\n", "Cy: 0\nmissing hp\nbad line"),
                Hide("{\"hp\":12,\"name\":\"Fay\"}\n", "Fay: 12"),
            ]),

        Task("javascript", "promises-and-async", "Load the party", Difficulty.Intermediate,
            """
            Each line is a hero and a loading time in milliseconds, such as `Ada 60`. `load` is ready for you: it returns a promise that prints `loaded NAME` when it is done and gives the name.

            Load all heroes at the same time. When every one is loaded, print `Party: ` and the names in input order, separated by `, `.

            ```text
            Ada 60
            Bo 20
            ```

            ```text
            loaded Bo
            loaded Ada
            Party: Ada, Bo
            ```
            """,
            """
            function load(name, ms) {
              return new Promise((resolve) => {
                setTimeout(() => {
                  console.log("loaded", name);
                  resolve(name);
                }, ms);
              });
            }

            async function main() {
              const heroes = [];
              for (let line = readLine(); line !== undefined; line = readLine()) {
                const [name, ms] = line.split(" ");
                heroes.push({ name, ms: Number(ms) });
              }

              // Load them all at once and wait for every one
              const names = heroes.map((h) => load(h.name, h.ms));
              console.log("Party:", names.join(", "));
            }

            main();
            """,
            """
            function load(name, ms) {
              return new Promise((resolve) => {
                setTimeout(() => {
                  console.log("loaded", name);
                  resolve(name);
                }, ms);
              });
            }

            async function main() {
              const heroes = [];
              for (let line = readLine(); line !== undefined; line = readLine()) {
                const [name, ms] = line.split(" ");
                heroes.push({ name, ms: Number(ms) });
              }

              const names = await Promise.all(heroes.map((h) => load(h.name, h.ms)));
              console.log("Party:", names.join(", "));
            }

            main();
            """,
            [
                "Call `load` for every hero first, so the timers run side by side. Do not `await` inside a loop.",
                "`await Promise.all(promises)` gives the names in the order of the promises.",
            ],
            [
                Show("Ada 60\nBo 20\n", "loaded Bo\nloaded Ada\nParty: Ada, Bo"),
                Hide("Cy 90\nDi 10\nEd 50\n", "loaded Di\nloaded Ed\nloaded Cy\nParty: Cy, Di, Ed"),
                Hide("Fay 30\n", "loaded Fay\nParty: Fay"),
            ]),

        Task("javascript", "typescript-types", "Average score", Difficulty.Intermediate,
            """
            Each input line is a score. Finish `average`: it returns the average of the numbers, or `null` when there are none. Print `Average: ` with one decimal, or `No scores`.

            ```text
            4
            5
            ```

            ```text
            Average: 4.5
            ```
            """,
            """
            function average(scores: number[]): number | null {
              // Return null for no scores, otherwise their average
              return null;
            }

            const scores: number[] = [];
            for (let line = readLine(); line !== undefined; line = readLine()) {
              scores.push(Number(line));
            }

            const result = average(scores);
            console.log(result === null ? "No scores" : `Average: ${result.toFixed(1)}`);
            """,
            """
            function average(scores: number[]): number | null {
              if (scores.length === 0) {
                return null;
              }
              return scores.reduce((sum, s) => sum + s, 0) / scores.length;
            }

            const scores: number[] = [];
            for (let line = readLine(); line !== undefined; line = readLine()) {
              scores.push(Number(line));
            }

            const result = average(scores);
            console.log(result === null ? "No scores" : `Average: ${result.toFixed(1)}`);
            """,
            [
                "Handle the empty array first: `scores.length === 0`.",
                "Add the scores with `reduce` and divide by `scores.length`.",
            ],
            [
                Show("4\n5\n", "Average: 4.5"),
                Hide("10\n20\n35\n", "Average: 21.7"),
                Hide("", "No scores"),
                Hide("0\n0\n", "Average: 0.0"),
            ]) with
            {
                Language = CodeLanguage.TypeScript,
            },

        Task("javascript", "interfaces-and-unions", "Area of shapes", Difficulty.Intermediate,
            """
            Each line is a shape: `circle r`, `rect w h` or `square s`. Print the area of each with two decimals, then `Total: ` and the sum of the areas with two decimals. Use `Math.PI` for circles.

            ```text
            circle 1
            rect 2 3
            ```

            ```text
            3.14
            6.00
            Total: 9.14
            ```
            """,
            """
            type Shape =
              | { kind: "circle"; r: number }
              | { kind: "rect"; w: number; h: number };
            // Add the square to the type

            function parse(line: string): Shape {
              const [kind, a, b] = line.split(" ");
              if (kind === "circle") return { kind: "circle", r: Number(a) };
              return { kind: "rect", w: Number(a), h: Number(b) };
            }

            function area(shape: Shape): number {
              // Work out the area of each kind
              return 0;
            }

            let total = 0;
            for (let line = readLine(); line !== undefined; line = readLine()) {
              const size = area(parse(line));
              total += size;
              console.log(size.toFixed(2));
            }
            console.log(`Total: ${total.toFixed(2)}`);
            """,
            """
            type Shape =
              | { kind: "circle"; r: number }
              | { kind: "rect"; w: number; h: number }
              | { kind: "square"; s: number };

            function parse(line: string): Shape {
              const [kind, a, b] = line.split(" ");
              if (kind === "circle") return { kind: "circle", r: Number(a) };
              if (kind === "square") return { kind: "square", s: Number(a) };
              return { kind: "rect", w: Number(a), h: Number(b) };
            }

            function area(shape: Shape): number {
              switch (shape.kind) {
                case "circle": return Math.PI * shape.r * shape.r;
                case "rect": return shape.w * shape.h;
                case "square": return shape.s * shape.s;
              }
            }

            let total = 0;
            for (let line = readLine(); line !== undefined; line = readLine()) {
              const size = area(parse(line));
              total += size;
              console.log(size.toFixed(2));
            }
            console.log(`Total: ${total.toFixed(2)}`);
            """,
            [
                "Add `| { kind: \"square\"; s: number }` to `Shape`, and let `parse` make one.",
                "In `area`, `switch (shape.kind)` with one `case` per kind narrows the type, so each case sees its own properties.",
            ],
            [
                Show("circle 1\nrect 2 3\n", "3.14\n6.00\nTotal: 9.14"),
                Hide("square 4\n", "16.00\nTotal: 16.00"),
                Hide("rect 1.5 2\nsquare 0.5\ncircle 2\n", "3.00\n0.25\n12.57\nTotal: 15.82"),
            ]) with
            {
                Language = CodeLanguage.TypeScript,
            },

        Task("javascript", "generics-and-modules", "Bracket checker", Difficulty.Advanced,
            """
            Check whether the brackets in each line match. The kinds are `()`, `[]` and `{}`, and other characters are ignored. For each line print `ok` and the greatest depth of brackets inside each other, or `broken`.

            Finish both files: the generic class `Stack<T>` in `stack.ts`, and `check` in `main.ts`, which uses it.

            ```text
            f(a[0])
            (]
            ```

            ```text
            ok 2
            broken
            ```
            """,
            """
            import { Stack } from "./stack";

            const pairs: Record<string, string> = { ")": "(", "]": "[", "}": "{" };

            function check(line: string): string {
              const open = new Stack<string>();
              let deepest = 0;
              for (const char of line) {
                // Push opening brackets. A closing bracket must match the one you pop.
              }
              return `ok ${deepest}`;
            }

            for (let line = readLine(); line !== undefined; line = readLine()) {
              console.log(check(line));
            }
            """,
            """
            import { Stack } from "./stack";

            const pairs: Record<string, string> = { ")": "(", "]": "[", "}": "{" };

            function check(line: string): string {
              const open = new Stack<string>();
              let deepest = 0;
              for (const char of line) {
                if (char === "(" || char === "[" || char === "{") {
                  open.push(char);
                  deepest = Math.max(deepest, open.size);
                } else if (char in pairs && open.pop() !== pairs[char]) {
                  return "broken";
                }
              }
              return open.size === 0 ? `ok ${deepest}` : "broken";
            }

            for (let line = readLine(); line !== undefined; line = readLine()) {
              console.log(check(line));
            }
            """,
            [
                "A stack gives back the newest item first, which is exactly the bracket that has to close next.",
                "`pop()` returns `undefined` on an empty stack, so a closing bracket with no partner does not match.",
                "At the end of the line the stack must be empty. Otherwise something was never closed.",
            ],
            [
                Show("f(a[0])\n(]\n", "ok 2\nbroken"),
                Hide("{[()()]}\n((\n)\n", "ok 3\nbroken\nbroken"),
                Hide("no brackets here\n([)]\n[]{}\n", "ok 0\nbroken\nok 1"),
            ]) with
            {
                Language = CodeLanguage.TypeScript,
                Files = [new("stack.ts",
                    """
                    export class Stack<T> {
                      private items: T[] = [];

                      push(item: T): void {
                        // Put the item on top
                      }

                      pop(): T | undefined {
                        // Remove and return the top item
                        return undefined;
                      }

                      get size(): number {
                        return 0;
                      }
                    }
                    """)
                    {
                        Solution = """
                            export class Stack<T> {
                              private items: T[] = [];

                              push(item: T): void {
                                this.items.push(item);
                              }

                              pop(): T | undefined {
                                return this.items.pop();
                              }

                              get size(): number {
                                return this.items.length;
                              }
                            }
                            """,
                    }],
            },
    ];
}
