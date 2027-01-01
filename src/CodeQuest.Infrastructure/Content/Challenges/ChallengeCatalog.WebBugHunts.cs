using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

/// <summary>Bug hunts for the web regions. They run in a browser, so tools/runner-tests/web checks them.</summary>
public static partial class ChallengeCatalog
{
    private static Challenge[] WebBugHunts() =>
    [
        new(
            "fix-bazaar-price-order", "Bug hunt: The price board", CodeLanguage.JavaScript, "javascript", Difficulty.Beginner, 25,
            """
            Read one line of prices, whole numbers separated by spaces. Print them from cheapest to most expensive, separated by spaces.

            The merchant swears that 100 coins is not cheaper than 9.
            """,
            """
            const prices = readLine().split(" ").map(Number);
            prices.sort();
            console.log(prices.join(" "));
            """,
            """
            const prices = readLine().split(" ").map(Number);
            prices.sort((a, b) => a - b);
            console.log(prices.join(" "));
            """,
            [
                "What does `sort` compare when you give it no function?",
                "A compare function such as `(a, b) => a - b` orders numbers by size.",
            ],
            [new("5 3 8", "3 5 8"), new("9 100 25", "9 25 100"), new("1000 2 30 4", "2 4 30 1000", Hidden: true), new("7", "7", Hidden: true)]),

        new(
            "fix-caravan-cargo", "Bug hunt: The last crate", CodeLanguage.TypeScript, "javascript", Difficulty.Beginner, 25,
            """
            Read one line of crate weights, whole numbers separated by spaces. Print their total.

            The caravan always arrives a little heavier than the program says.
            """,
            """
            const weights: number[] = (readLine() ?? "").split(" ").map(Number);
            let total = 0;
            for (let i = 0; i < weights.length - 1; i++) {
              total += weights[i];
            }
            console.log(total);
            """,
            """
            const weights: number[] = (readLine() ?? "").split(" ").map(Number);
            let total = 0;
            for (let i = 0; i < weights.length; i++) {
              total += weights[i];
            }
            console.log(total);
            """,
            [
                "Which positions does the loop visit in a list of three crates?",
                "The last position is `length - 1`, so the condition must still be true there.",
            ],
            [new("2 3 4", "9"), new("10 10", "20"), new("7", "7", Hidden: true), new("1 2 3 4 5", "15", Hidden: true)]),

        new(
            "fix-garden-sections", "Bug hunt: The bed inside the bed", CodeLanguage.Html, "html-css", Difficulty.Beginner, 25,
            """
            The garden page should have two sections side by side inside `main`: `Herbs` and `Flowers`.

            Somehow the flowers have ended up inside the herb bed.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>The garden</title>
            </head>
            <body>
              <main>
                <h1>The garden</h1>
                <section>
                  <h2>Herbs</h2>
                  <p>Mint and sage.</p>
                <section>
                  <h2>Flowers</h2>
                  <p>Poppies.</p>
                </section>
              </main>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>The garden</title>
            </head>
            <body>
              <main>
                <h1>The garden</h1>
                <section>
                  <h2>Herbs</h2>
                  <p>Mint and sage.</p>
                </section>
                <section>
                  <h2>Flowers</h2>
                  <p>Poppies.</p>
                </section>
              </main>
            </body>
            </html>
            """,
            [
                "Follow each opening tag down to the place where it is closed.",
                "Every `<section>` needs its own `</section>` before the next one starts.",
            ],
            [new("count main > section\ncount section section", "2\n0"), new("text main > section:nth-of-type(2) h2\ncount section > h2", "Flowers\n2", Hidden: true)]),

        new(
            "fix-lantern-highlight", "Bug hunt: The lantern that stays grey", CodeLanguage.Html, "html-css", Difficulty.Intermediate, 30,
            """
            The menu item with the class `today` should be dark red, `#8b0000`. The others stay grey.

            The class is there, and the rule is there, but nothing turns red.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Lanterns</title>
              <style>
                #menu li {
                  color: #555555;
                }

                .today {
                  color: #8b0000;
                }
              </style>
            </head>
            <body>
              <ul id="menu">
                <li>Monday</li>
                <li class="today">Tuesday</li>
                <li>Wednesday</li>
              </ul>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Lanterns</title>
              <style>
                #menu li {
                  color: #555555;
                }

                #menu .today {
                  color: #8b0000;
                }
              </style>
            </head>
            <body>
              <ul id="menu">
                <li>Monday</li>
                <li class="today">Tuesday</li>
                <li>Wednesday</li>
              </ul>
            </body>
            </html>
            """,
            [
                "Two rules set the colour of the same item. Which selector is more specific?",
                "A selector with an id beats one with only a class.",
            ],
            [new("style .today color\nstyle li color", "rgb(139, 0, 0)\nrgb(85, 85, 85)"), new("style li:last-child color\ncount .today\ntext .today", "rgb(85, 85, 85)\n1\nTuesday", Hidden: true)]),

        new(
            "fix-spring-basket", "Bug hunt: The basket that never fills", CodeLanguage.React, "react", Difficulty.Intermediate, 30,
            """
            Each click on `Add pebble` should add one `li` to the list.

            The button is clicked, the pebble goes in, and the pool shows nothing.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [pebbles, setPebbles] = useState([]);

              function add() {
                pebbles.push("pebble " + (pebbles.length + 1));
                setPebbles(pebbles);
              }

              return (
                <main>
                  <button onClick={add}>Add pebble</button>
                  <ul>
                    {pebbles.map((p) => (
                      <li key={p}>{p}</li>
                    ))}
                  </ul>
                </main>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [pebbles, setPebbles] = useState([]);

              function add() {
                setPebbles([...pebbles, "pebble " + (pebbles.length + 1)]);
              }

              return (
                <main>
                  <button onClick={add}>Add pebble</button>
                  <ul>
                    {pebbles.map((p) => (
                      <li key={p}>{p}</li>
                    ))}
                  </ul>
                </main>
              );
            }
            """,
            [
                "How does React decide whether the state has changed?",
                "Give the setter a new array instead of changing the old one.",
            ],
            [new("click button\ncount li", "1"), new("click button\nclick button\nclick button\ncount li\ntext li:last-child", "3\npebble 3", Hidden: true), new("count li", "0", Hidden: true)]),

        new(
            "fix-double-ripple", "Bug hunt: Only one ripple", CodeLanguage.React, "react", Difficulty.Intermediate, 30,
            """
            The `p` shows the number of ripples. One click on `Two stones` should add 2.

            Two stones are thrown, and one ripple appears.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [ripples, setRipples] = useState(0);

              function drop() {
                setRipples(ripples + 1);
              }

              function dropTwo() {
                drop();
                drop();
              }

              return (
                <main>
                  <p>{ripples}</p>
                  <button onClick={dropTwo}>Two stones</button>
                </main>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [ripples, setRipples] = useState(0);

              function drop() {
                setRipples((r) => r + 1);
              }

              function dropTwo() {
                drop();
                drop();
              }

              return (
                <main>
                  <p>{ripples}</p>
                  <button onClick={dropTwo}>Two stones</button>
                </main>
              );
            }
            """,
            [
                "What is the value of `ripples` during the second call to `drop`?",
                "Pass a function to the setter when the new value depends on the one before.",
            ],
            [new("click button\ntext p", "2"), new("text p\nclick button\nclick button\ntext p", "0\n4", Hidden: true)]),
    ];
}
