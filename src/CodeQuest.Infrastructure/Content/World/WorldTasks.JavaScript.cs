using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> JavaScript() =>
    [
        Quest("take-a-number", "Take a number", CodeLanguage.JavaScript, "javascript", Difficulty.Intermediate,
            """
            Await the heron stands in every queue in the bazaar. Keep track of this one.

            Each input line is one of these:

            - `come Ada`: Ada goes to the back of the queue. If she is already in it, nothing happens.
            - `leave Ada`: Ada gives up and goes home. If she isn't in the queue, nothing happens.
            - `next`: the first in the queue is served. Print the name, or `nobody` if the queue is empty.

            When there are no more lines, print `waiting: ` and the names of those still in the queue, in order and with `, ` between them, or `waiting: nobody`.

            `readLine()` gives `undefined` when there are no more lines, and the loop is ready for you.
            """,
            """
            const queue = [];
            let line = readLine();

            while (line !== undefined) {
              const [what, name] = line.split(" ");
              if (what === "come") {
                queue.push(name);
              }
              // What about leave and next?
              line = readLine();
            }

            console.log("waiting: " + queue.join(", "));
            """,
            """
            const queue = [];
            let line = readLine();

            while (line !== undefined) {
              const [what, name] = line.split(" ");
              const place = queue.indexOf(name);
              if (what === "come" && place === -1) {
                queue.push(name);
              } else if (what === "leave" && place !== -1) {
                queue.splice(place, 1);
              } else if (what === "next") {
                console.log(queue.length > 0 ? queue.shift() : "nobody");
              }
              line = readLine();
            }

            console.log("waiting: " + (queue.length > 0 ? queue.join(", ") : "nobody"));
            """,
            [
                "`queue.indexOf(name)` is the place in the queue, or -1 if the name isn't there. Both `come` and `leave` need to know.",
                "`queue.shift()` takes the first one out and gives it to you. `queue.splice(place, 1)` takes one out of the middle.",
            ],
            [
                new(
                    "come Ada\ncome Bo\ncome Cy\nleave Bo\nnext\ncome Dee\n",
                    "Ada\nwaiting: Cy, Dee"),
                new(
                    "next\ncome Ada\ncome Ada\nnext\nnext\n",
                    "nobody\nAda\nnobody\nwaiting: nobody", Hidden: true),
                new(
                    "come Ada\ncome Bo\nleave Cy\nleave Ada\ncome Ada\nnext\ncome Eli\nleave Eli\n",
                    "Bo\nwaiting: Ada", Hidden: true),
            ]),

        Quest("torn-receipts", "Torn receipts", CodeLanguage.JavaScript, "javascript", Difficulty.Intermediate,
            """
            Each input line is a receipt from a stall, written as JSON:

            ```text
            {"item":"lamp","price":40,"count":2}
            ```

            It has been windy, and some of the receipts are torn. JavaScript can't read those, and one torn receipt must not stop the rest.

            Print the total of all the receipts that can be read, where each costs `price` times `count`. If a receipt has no `count`, it is for 1. Then print the line numbers of the torn ones, counted from 1, or `none`:

            ```text
            total: 95
            torn: 2, 4
            ```
            """,
            """
            let total = 0;
            const torn = [];
            let number = 1;
            let line = readLine();

            while (line !== undefined) {
              const receipt = JSON.parse(line);
              total += receipt.price * receipt.count;
              number++;
              line = readLine();
            }

            console.log("total:", total);
            """,
            """
            let total = 0;
            const torn = [];
            let number = 1;
            let line = readLine();

            while (line !== undefined) {
              try {
                const receipt = JSON.parse(line);
                total += receipt.price * (receipt.count ?? 1);
              } catch {
                torn.push(number);
              }
              number++;
              line = readLine();
            }

            console.log("total:", total);
            console.log("torn:", torn.length > 0 ? torn.join(", ") : "none");
            """,
            [
                "`JSON.parse` throws an error when the text isn't JSON. Put `try` around one receipt, not around the whole loop.",
                "`receipt.count ?? 1` is the count if there is one, and otherwise 1. `|| 1` would also turn a count of 0 into 1.",
            ],
            [
                new(
                    "{\"item\":\"lamp\",\"price\":40,\"count\":2}\n{\"item\":\"rope\",\"pri\n{\"item\":\"tea\",\"price\":15}\n\"price\":3}\n",
                    "total: 95\ntorn: 2, 4"),
                new(
                    "{\"item\":\"tea\",\"price\":15,\"count\":3}\n{\"item\":\"cup\",\"price\":8,\"count\":0}\n",
                    "total: 45\ntorn: none", Hidden: true),
                new(
                    "{\"item\":\"te\n{\"item\":\"fan\",\"price\":7}\n{\"item\":\"fan\",\"price\":7,\"count\":1\n",
                    "total: 7\ntorn: 1, 3", Hidden: true),
            ]),

        Quest("ask-them-all", "Ask them all at once", CodeLanguage.JavaScript, "javascript", Difficulty.Advanced,
            """
            Await asks one stall for its price, waits for the answer, and then walks on to the next. It takes all day. Nobody has told Await that you can ask them all first, and then wait.

            Each input line is `<stall> <ms> <price>`: how long the stall thinks, and what it answers. If the price is `-`, the stall is closed.

            `ask(stall)` is ready. It prints when it starts and when it is done, and gives a promise. The promise is rejected if the stall is closed.

            Change `main` so that all the stalls are asked before you wait for any of them. When all of them are done, print one line for each, in the same order as the input: `<stall>: <price>` or `<stall>: closed`.
            """,
            """
            const stalls = [];
            let line = readLine();
            while (line !== undefined) {
              const [name, ms, price] = line.split(" ");
              stalls.push({ name, ms: Number(ms), price });
              line = readLine();
            }

            function ask(stall) {
              console.log("asking " + stall.name);
              return new Promise((resolve, reject) => {
                setTimeout(() => {
                  console.log(stall.name + " is done");
                  if (stall.price === "-") {
                    reject(new Error("closed"));
                  } else {
                    resolve(stall.price);
                  }
                }, stall.ms);
              });
            }

            async function main() {
              for (const stall of stalls) {
                const price = await ask(stall);
                console.log(`${stall.name}: ${price}`);
              }
            }

            main();
            """,
            """
            const stalls = [];
            let line = readLine();
            while (line !== undefined) {
              const [name, ms, price] = line.split(" ");
              stalls.push({ name, ms: Number(ms), price });
              line = readLine();
            }

            function ask(stall) {
              console.log("asking " + stall.name);
              return new Promise((resolve, reject) => {
                setTimeout(() => {
                  console.log(stall.name + " is done");
                  if (stall.price === "-") {
                    reject(new Error("closed"));
                  } else {
                    resolve(stall.price);
                  }
                }, stall.ms);
              });
            }

            async function priceOf(stall) {
              try {
                return await ask(stall);
              } catch {
                return "closed";
              }
            }

            async function main() {
              const prices = await Promise.all(stalls.map(priceOf));
              stalls.forEach((stall, i) => console.log(`${stall.name}: ${prices[i]}`));
            }

            main();
            """,
            [
                "`Promise.all` waits for many promises at once, and gives the answers in the order you asked. But if one is rejected, you lose all of them.",
                "Write a small async function that asks one stall with `try` and `catch` and returns `closed` when it fails. Then that one is never rejected, and you can give `Promise.all` one call for each stall.",
            ],
            [
                new(
                    "tea 250 15\nrope 50 40\nlamps 150 -\n",
                    "asking tea\nasking rope\nasking lamps\nrope is done\nlamps is done\ntea is done\ntea: 15\nrope: 40\nlamps: closed"),
                new(
                    "fans 50 -\n",
                    "asking fans\nfans is done\nfans: closed", Hidden: true),
                new(
                    "silk 50 90\nnuts 350 -\ndates 200 12\nmaps 125 30\n",
                    "asking silk\nasking nuts\nasking dates\nasking maps\nsilk is done\nmaps is done\ndates is done\nnuts is done\nsilk: 90\nnuts: closed\ndates: 12\nmaps: 30", Hidden: true),
            ]),

        Secret("Spot the difference", CodeLanguage.JavaScript, "javascript",
            """
            Two wires hang side by side in here. They look the same, and somewhere they aren't.

            The input lines come in pairs. Each line is JSON, and a pair is two versions of the same thing. For each pair, print `same`, or the path to the first difference.

            A path is the keys on the way in, with `.` between them. In a list, the key is the place, counted from 0. The path to the first tag in `{"tags":["a"]}` is `tags.0`.

            - Look through the keys of the first version in the order they are written, and go all the way into each before the next. Then look through the keys that only the second version has.
            - A key that is only in one of them is a difference, and so is a list against an object.
            - The order of the keys doesn't matter.
            - If the difference is the whole thing, print `everything`.
            """,
            """
            // Gives the path to the first difference, or null if there is none
            function difference(a, b, path) {
              return a === b ? null : path;
            }

            let line = readLine();
            while (line !== undefined) {
              const path = difference(JSON.parse(line), JSON.parse(readLine()), []);
              console.log(path === null ? "same" : path.join(".") || "everything");
              line = readLine();
            }
            """,
            """
            const isBox = (value) => typeof value === "object" && value !== null;

            function difference(a, b, path) {
              if (!isBox(a) || !isBox(b) || Array.isArray(a) !== Array.isArray(b)) {
                return a === b ? null : path;
              }
              for (const key of new Set([...Object.keys(a), ...Object.keys(b)])) {
                const found = difference(a[key], b[key], [...path, key]);
                if (found !== null) return found;
              }
              return null;
            }

            let line = readLine();
            while (line !== undefined) {
              const path = difference(JSON.parse(line), JSON.parse(readLine()), []);
              console.log(path === null ? "same" : path.join(".") || "everything");
              line = readLine();
            }
            """,
            [
                "`===` is right for numbers, text, `true`, `false` and `null`. Two objects are never `===` each other, even when they look alike. What do you have to do with those?",
                "Let the function call itself for each key with `[...path, key]`, and return as soon as one of the calls finds something.",
                "`typeof null` is `\"object\"`, so check for `null` first. `Object.keys` works on lists too, and a missing key gives `undefined`, which JSON never contains.",
            ],
            [
                new(
                    "{\"name\":\"lamp\",\"tags\":[\"red\",\"old\"]}\n{\"name\":\"lamp\",\"tags\":[\"red\",\"new\"]}\n{\"a\":1,\"b\":2}\n{\"b\":2,\"a\":1}\n7\n\"7\"\n",
                    "tags.1\nsame\neverything"),
                new(
                    "{\"a\":null,\"b\":{}}\n{\"a\":null,\"b\":[]}\n[1,2,3]\n[1,2]\nnull\n{\"a\":1}\n",
                    "b\n2\neverything", Hidden: true),
                new(
                    "{\"x\":{\"y\":{\"z\":false}}}\n{\"x\":{\"y\":{\"z\":0}}}\n{\"a\":1}\n{\"a\":1,\"b\":null}\n{\"a\":{\"q\":1},\"b\":2}\n{\"b\":3,\"a\":{\"p\":1,\"q\":1}}\n[]\n[]\n",
                    "x.y.z\nb\na.p\nsame", Hidden: true),
            ]),
    ];
}
