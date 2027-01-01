using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> HtmlCss() =>
    [
        Quest("made-of-spaces", "A table made of spaces", CodeLanguage.Html, "html-css", Difficulty.Beginner,
            """
            Div the silkworm has written a seed list, and it looked fine in the editor. In the browser, all the spaces are gone.

            Make it the thing it is trying to be.

            - The three seeds become a table. The first row has the three column headings `Seed`, `Row` and `Days`, as real heading cells. Each seed has a row with three ordinary cells.
            - The three steps become a numbered list. The browser writes the numbers, so leave them out of the text.
            - There are no paragraphs left on the page.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Seeds</title>
            </head>
            <body>
              <h1>Seeds</h1>
              <p>Seed     Row   Days</p>
              <p>Poppy    1     12</p>
              <p>Flax     2     9</p>
              <p>Madder   3     21</p>

              <h2>How to sow</h2>
              <p>1. Dig a row</p>
              <p>2. Drop the seeds</p>
              <p>3. Water them</p>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Seeds</title>
            </head>
            <body>
              <h1>Seeds</h1>
              <table>
                <tr><th>Seed</th><th>Row</th><th>Days</th></tr>
                <tr><td>Poppy</td><td>1</td><td>12</td></tr>
                <tr><td>Flax</td><td>2</td><td>9</td></tr>
                <tr><td>Madder</td><td>3</td><td>21</td></tr>
              </table>

              <h2>How to sow</h2>
              <ol>
                <li>Dig a row</li>
                <li>Drop the seeds</li>
                <li>Water them</li>
              </ol>
            </body>
            </html>
            """,
            [
                "A table is built row by row: `<tr>` is a row, `<th>` a heading cell and `<td>` an ordinary one.",
                "The numbered list is `<ol>`, with an `<li>` for each step.",
            ],
            [
                new(
                    "count table\ncount tr\ntext th\ncount td\ntext ol li\ncount p",
                    "1\n4\nSeed\n9\nDig a row\n0"),
                new(
                    "count tr th\ntext tr:last-child td:nth-child(1)\ntext tr:last-child td:nth-child(3)",
                    "3\nMadder\n21", Hidden: true),
                new(
                    "text ol li:nth-child(3)\ncount ol > li\ntext h2",
                    "Water them\n3\nHow to sow", Hidden: true),
            ]),

        Quest("three-beds", "Three beds and a gate", CodeLanguage.Html, "html-css", Difficulty.Intermediate,
            """
            The beds lie on top of each other, and the gate is as wide as the garden. Put them right with CSS, using flexbox. Leave the HTML as it is.

            - The beds and the gate stand in one row, with a `gap` of 10px.
            - The garden has 20px of padding on all sides, and is exactly as wide as the page with the padding included.
            - The gate is always 80px wide. The three beds share the rest equally, however wide the page is.
            - The beds are equally tall. The gate is only as tall as its text, and stands at the bottom. Use `align-self` for that.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Garden</title>
              <style>
                body {
                  margin: 0;
                }

                .garden {
                  background-color: #dfe8cf;
                  line-height: 20px;
                }

                .bed {
                  background-color: #b98f5d;
                }

                .gate {
                  background-color: #8a5f3c;
                }
              </style>
            </head>
            <body>
              <div class="garden">
                <div class="bed">Poppy</div>
                <div class="bed">Flax<br>and<br>hemp</div>
                <div class="bed">Madder</div>
                <div class="gate">Gate</div>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Garden</title>
              <style>
                body {
                  margin: 0;
                }

                .garden {
                  background-color: #dfe8cf;
                  box-sizing: border-box;
                  display: flex;
                  gap: 10px;
                  line-height: 20px;
                  padding: 20px;
                  width: 100%;
                }

                .bed {
                  background-color: #b98f5d;
                  flex: 1;
                }

                .gate {
                  background-color: #8a5f3c;
                  align-self: flex-end;
                  width: 80px;
                }
              </style>
            </head>
            <body>
              <div class="garden">
                <div class="bed">Poppy</div>
                <div class="bed">Flax<br>and<br>hemp</div>
                <div class="bed">Madder</div>
                <div class="gate">Gate</div>
              </div>
            </body>
            </html>
            """,
            [
                "The row, the space between and the padding belong on `.garden`. How the free space is shared belongs on `.bed`.",
                "Items in a flex row are as tall as the tallest one unless you say otherwise. `align-self: flex-end` lets one item say otherwise.",
            ],
            [
                new(
                    "width 630\nstyle .garden display\nstyle .garden column-gap\nstyle .bed width\nstyle .gate width",
                    "flex\n10px\n160px\n80px"),
                new(
                    "width 330\nstyle .bed width\nstyle .bed:nth-child(3) width\nstyle .gate width\nstyle .garden padding-left\nstyle .garden padding-bottom",
                    "60px\n60px\n80px\n20px\n20px", Hidden: true),
                new(
                    "width 930\nstyle .bed:nth-child(2) width\nstyle .bed height\nstyle .gate height\nstyle .garden flex-direction",
                    "260px\n60px\n20px\nrow", Hidden: true),
            ]),

        Quest("read-it-aloud", "Read it aloud", CodeLanguage.Html, "html-css", Difficulty.Advanced,
            """
            Jump between the buttons with a screen reader, and you hear: “plus, button”, “plus, button”. Neither says which bed it waters. Fix it.

            - The two beds are items in a list that isn't numbered (each `<li>` has the class `bed`), and each bed's name is a heading one level below the main heading.
            - Only the colour of the dot says how a bed is doing. Write it in the dot as well: `Dry` in the red one and `Watered` in the green one. Keep the classes.
            - The buttons only show a `+`. Name them `Water the roses` and `Water the ferns` for screen readers with `aria-label`, and keep the `+` on the screen.
            - The text in the dots must be readable: give `.dot` the colour `#ffffff`.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Beds</title>
              <style>
                .dot {
                  border-radius: 1em;
                  display: inline-block;
                  min-height: 1em;
                  min-width: 1em;
                  padding: 0 8px;
                }

                .red {
                  background-color: #a83222;
                }

                .green {
                  background-color: #2f6b3a;
                }
              </style>
            </head>
            <body>
              <h1>Beds</h1>
              <div class="bed">
                <b>Roses</b>
                <span class="dot red"></span>
                <button type="button">+</button>
              </div>
              <div class="bed">
                <b>Ferns</b>
                <span class="dot green"></span>
                <button type="button">+</button>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Beds</title>
              <style>
                .dot {
                  border-radius: 1em;
                  color: #ffffff;
                  display: inline-block;
                  min-height: 1em;
                  min-width: 1em;
                  padding: 0 8px;
                }

                .red {
                  background-color: #a83222;
                }

                .green {
                  background-color: #2f6b3a;
                }
              </style>
            </head>
            <body>
              <h1>Beds</h1>
              <ul>
                <li class="bed">
                  <h2>Roses</h2>
                  <span class="dot red">Dry</span>
                  <button type="button" aria-label="Water the roses">+</button>
                </li>
                <li class="bed">
                  <h2>Ferns</h2>
                  <span class="dot green">Watered</span>
                  <button type="button" aria-label="Water the ferns">+</button>
                </li>
              </ul>
            </body>
            </html>
            """,
            [
                "What would you hear if you couldn't see the page? The name of a button that only shows a symbol goes in an attribute.",
                "The structure is `<ul>` with an `<li>` for each bed and an `<h2>` in each. The names of the buttons go in `aria-label`.",
            ],
            [
                new(
                    "count ul > li\ntext li h2\ntext .red\ntext .green\nattr li button aria-label",
                    "2\nRoses\nDry\nWatered\nWater the roses"),
                new(
                    "text li:nth-child(2) h2\nattr li:nth-child(2) button aria-label\ntext li:nth-child(2) button",
                    "Ferns\nWater the ferns\n+", Hidden: true),
                new(
                    "style .red color\ncount ul > li.bed\ncount .dot\nstyle .green background-color",
                    "rgb(255, 255, 255)\n2\n2\nrgb(47, 107, 58)", Hidden: true),
            ]),

        Secret("One garden, three plans", CodeLanguage.Html, "html-css",
            """
            Three plans of the same garden hang on the wall: one for a phone, one for a tablet and one for a computer. Draw all three with one piece of CSS. Leave the HTML as it is.

            - Every row is 100px tall, and there is 15px between the plots.
            - On a narrow page there is one column.
            - From 600px there are three equally wide columns, and the pond is two columns wide.
            - From 900px there are four equally wide columns, and the pond is two columns wide and two rows tall.
            - The garden is never wider than 945px. When there is more room, it stays in the middle.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>Garden plan</title>
              <style>
                body {
                  margin: 0;
                }

                .garden {
                  display: grid;
                  gap: 15px;
                }

                .plot {
                  background-color: #dfe8cf;
                }
              </style>
            </head>
            <body>
              <div class="garden">
                <div class="plot gate">Gate</div>
                <div class="plot pond">Pond</div>
                <div class="plot roses">Roses</div>
                <div class="plot ferns">Ferns</div>
                <div class="plot bench">Bench</div>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>Garden plan</title>
              <style>
                body {
                  margin: 0;
                }

                .garden {
                  display: grid;
                  gap: 15px;
                  grid-template-columns: 1fr;
                  grid-auto-rows: 100px;
                  max-width: 945px;
                  margin: 0 auto;
                }

                .plot {
                  background-color: #dfe8cf;
                }

                @media (min-width: 600px) {
                  .garden {
                    grid-template-columns: repeat(3, 1fr);
                  }

                  .pond {
                    grid-column: span 2;
                  }
                }

                @media (min-width: 900px) {
                  .garden {
                    grid-template-columns: repeat(4, 1fr);
                  }

                  .pond {
                    grid-row: span 2;
                  }
                }
              </style>
            </head>
            <body>
              <div class="garden">
                <div class="plot gate">Gate</div>
                <div class="plot pond">Pond</div>
                <div class="plot roses">Roses</div>
                <div class="plot ferns">Ferns</div>
                <div class="plot bench">Bench</div>
              </div>
            </body>
            </html>
            """,
            [
                "Write the narrow page first. Then add one `@media (min-width: …)` for each of the two others.",
                "The pond must only span two columns where there are two. On the narrow page, `span 2` would make an extra column by itself.",
                "`grid-auto-rows` is the height of the rows, and `grid-row: span 2` works like `grid-column: span 2`. `max-width` and `margin: 0 auto` keep the garden in the middle.",
            ],
            [
                new(
                    "width 360\nstyle .garden grid-template-columns\nstyle .pond width\nstyle .pond height",
                    "360px\n360px\n100px"),
                new(
                    "width 630\nstyle .garden grid-template-columns\nstyle .pond width\nstyle .pond height\nstyle .garden row-gap",
                    "200px 200px 200px\n415px\n100px\n15px"),
                new(
                    "width 1145\nstyle .garden grid-template-columns\nstyle .pond width\nstyle .pond height\nstyle .garden margin-left\nstyle .garden width",
                    "225px 225px 225px 225px\n465px\n215px\n100px\n945px", Hidden: true),
                new(
                    "width 599\nstyle .garden grid-template-columns\nstyle .bench height",
                    "599px\n100px", Hidden: true),
                new(
                    "width 600\nstyle .pond width",
                    "395px", Hidden: true),
                new(
                    "width 899\nstyle .pond height",
                    "100px", Hidden: true),
                new(
                    "width 900\nstyle .garden grid-template-columns\nstyle .pond height\nstyle .garden margin-left",
                    "213.75px 213.75px 213.75px 213.75px\n215px\n0px", Hidden: true),
            ]),
    ];
}
