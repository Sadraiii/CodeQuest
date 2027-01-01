using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> HtmlCss =>
    [
        Task("html-css", "your-first-page", "Your first page", Difficulty.Beginner,
            """
            Finish the page.

            - The title on the browser tab is `My first page`.
            - A main heading (`h1`) says `Hello, web`.
            - Below it, a paragraph says `I made this page myself.`
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Untitled</title>
            </head>
            <body>
              <!-- Add your heading and paragraph here -->
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>My first page</title>
            </head>
            <body>
              <h1>Hello, web</h1>
              <p>I made this page myself.</p>
            </body>
            </html>
            """,
            [
                "The title goes inside `<title>` in the head. The heading and paragraph go in the body.",
                "An element needs an opening and a closing tag, like `<h1>...</h1>`.",
            ],
            [
                Show("title\ntext h1\ntext p", "My first page\nHello, web\nI made this page myself."),
                Hide("count body h1\ncount body p\ntext body h1 + p\ntitle", "1\n1\nI made this page myself.\nMy first page"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>«My first page»</title>
                    </head>
                    <body>
                      <«h1»>Hello, web</«h1»>
                      <p>«I made this page myself.»</p>
                    </body>
                    </html>
                    """,
                    "h6", "Untitled"),
            },

        Task("html-css", "headings-and-text", "The quest log", Difficulty.Beginner,
            """
            Give the quest log its structure.

            - One `h1`: `Quest log`.
            - Two `h2` headings: `Today` and `Tomorrow`.
            - Under `Today`, a paragraph `Find three herbs.` where `three` is marked as important.
            - Under `Tomorrow`, a paragraph `Walk slowly past the dragon.` where `slowly` is emphasised.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Quest log</title>
            </head>
            <body>
              Quest log
              Today
              Find three herbs.
              Tomorrow
              Walk slowly past the dragon.
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Quest log</title>
            </head>
            <body>
              <h1>Quest log</h1>

              <h2>Today</h2>
              <p>Find <strong>three</strong> herbs.</p>

              <h2>Tomorrow</h2>
              <p>Walk <em>slowly</em> past the dragon.</p>
            </body>
            </html>
            """,
            [
                "Use `<h1>` for the name of the page and `<h2>` for each day, with a `<p>` after each.",
                "Important is `<strong>`, emphasis is `<em>`.",
            ],
            [
                Show("text h1\ncount h2\ntext p strong\ntext p em", "Quest log\n2\nthree\nslowly"),
                Hide("count h1\ntext h1 + h2\ntext h2 + p\ntext p + h2\ntext h2 ~ h2 + p\ncount p", "1\nToday\nFind three herbs.\nTomorrow\nWalk slowly past the dragon.\n2"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>Quest log</title>
                    </head>
                    <body>
                      <«h1»>Quest log</«h1»>

                      <h2>«Today»</h2>
                      <p>Find <«strong»>three</«strong»> herbs.</p>

                      <h2>Tomorrow</h2>
                      <p>Walk <«em»>slowly</«em»> past the dragon.</p>
                    </body>
                    </html>
                    """,
                    "h6", "br"),
            },

        Task("html-css", "links-and-images", "The way to the castle", Difficulty.Beginner,
            """
            Add a picture and two links below the heading.

            - An image with the file `castle.png` and the alternative text `A grey castle on a hill`.
            - A link with the text `Open the map` to the page `map.html`, which is in the same folder.
            - A link with the text `Read the MDN docs` to `https://developer.mozilla.org/`.

            The picture file isn't included, so the preview shows the alternative text.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>The castle</title>
            </head>
            <body>
              <h1>The castle</h1>
              <!-- Add the image and the two links here -->
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>The castle</title>
            </head>
            <body>
              <h1>The castle</h1>
              <img src="castle.png" alt="A grey castle on a hill">
              <p><a href="map.html">Open the map</a></p>
              <p><a href="https://developer.mozilla.org/">Read the MDN docs</a></p>
            </body>
            </html>
            """,
            [
                "An image is `<img src=\"...\" alt=\"...\">`. A link is `<a href=\"...\">text</a>`.",
                "`map.html` is a relative address: just the file name.",
            ],
            [
                Show("attr img src\nattr img alt\nattr a[href=\"map.html\"] href\ntext a[href=\"map.html\"]", "castle.png\nA grey castle on a hill\nmap.html\nOpen the map"),
                Hide("count img\ncount a\ntext a[href=\"https://developer.mozilla.org/\"]\nattr img alt", "1\n2\nRead the MDN docs\nA grey castle on a hill"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>The castle</title>
                    </head>
                    <body>
                      <h1>The castle</h1>
                      <img «src»="castle.png" «alt»="A grey castle on a hill">
                      <p><a «href»="map.html">Open the map</a></p>
                      <p><a href="«https://developer.mozilla.org/»">Read the MDN docs</a></p>
                    </body>
                    </html>
                    """,
                    "link", "title"),
            },

        Task("html-css", "lists-and-tables", "The potion recipe", Difficulty.Beginner,
            """
            Write the recipe below the heading.

            - A numbered list with three steps: `Boil water`, `Add mint`, `Stir slowly`.
            - After it, a table with a header row, `Herb` and `Amount`, and two data rows: `Mint` with `2`, and `Sage` with `1`.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Potion</title>
            </head>
            <body>
              <h1>Healing potion</h1>
              <p>Boil water, add mint, stir slowly.</p>
              <!-- Turn the steps into a list and add the table -->
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Potion</title>
            </head>
            <body>
              <h1>Healing potion</h1>
              <ol>
                <li>Boil water</li>
                <li>Add mint</li>
                <li>Stir slowly</li>
              </ol>
              <table>
                <tr><th>Herb</th><th>Amount</th></tr>
                <tr><td>Mint</td><td>2</td></tr>
                <tr><td>Sage</td><td>1</td></tr>
              </table>
            </body>
            </html>
            """,
            [
                "A numbered list is an `<ol>` with one `<li>` per step.",
                "Each row is a `<tr>`. Header cells are `<th>`, the others `<td>`.",
            ],
            [
                Show("count ol li\ntext ol li:last-child\ncount table tr\ncount th", "3\nStir slowly\n3\n2"),
                Hide("text ol li\ntext ol li:nth-child(2)\ntext th + th\ncount td\ntext tr:nth-child(2) td\ntext tr:last-child td + td", "Boil water\nAdd mint\nAmount\n4\nMint\n1"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>Potion</title>
                    </head>
                    <body>
                      <h1>Healing potion</h1>
                      <«ol»>
                        <li>Boil water</li>
                        <li>Add mint</li>
                        <li>«Stir slowly»</li>
                      </«ol»>
                      <table>
                        <tr><«th»>Herb</th><th>Amount</th></«tr»>
                        <tr><«td»>Mint</td><td>2</td></tr>
                        <tr><td>Sage</td><td>1</td></tr>
                      </table>
                    </body>
                    </html>
                    """,
                    "ul", "caption"),
            },

        Task("html-css", "forms", "The guild sign-up", Difficulty.Intermediate,
            """
            The sign-up form of the guild doesn't work well. Fix it.

            - Both fields have a real `label`, connected with `for` and `id`. The ids are `name` and `email`.
            - Both fields are sent with the form, under the names `name` and `email`.
            - The email field checks that it holds an email address.
            - Both fields must be filled in.
            - The button says `Join`.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Join the guild</title>
            </head>
            <body>
              <h1>Join the guild</h1>
              <form action="/join" method="post">
                Name <input type="text">
                Email <input type="text">
                <button type="submit">Send</button>
              </form>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Join the guild</title>
            </head>
            <body>
              <h1>Join the guild</h1>
              <form action="/join" method="post">
                <label for="name">Name</label>
                <input id="name" name="name" type="text" required>

                <label for="email">Email</label>
                <input id="email" name="email" type="email" required>

                <button type="submit">Join</button>
              </form>
            </body>
            </html>
            """,
            [
                "A label is `<label for=\"email\">Email</label>`, and the input needs `id=\"email\"`.",
                "`name` decides what is sent, `type=\"email\"` checks the value and `required` demands one.",
            ],
            [
                Show("attr label[for=\"name\"] for\nattr input#email type\ncount input[required]\ntext button", "name\nemail\n2\nJoin"),
                Hide("count label\ntext label[for=\"email\"]\nattr input#name name\nattr input#email name\nattr input#name type\ncount form input[id][name][required]", "2\nEmail\nname\nemail\ntext\n2"),
            ]),

        Task("html-css", "semantic-html", "Out of the div soup", Difficulty.Intermediate,
            """
            This news page is built from `div` elements only. Replace every `div` with an element that says what it is.

            - The top of the page, with the heading, is the header.
            - The two links are the navigation, inside the header.
            - The news story is an article, inside the main content of the page.
            - The last part is the footer.

            Keep the text and the links as they are.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Forest news</title>
            </head>
            <body>
              <div>
                <h1>Forest news</h1>
                <div>
                  <a href="index.html">Home</a>
                  <a href="archive.html">Archive</a>
                </div>
              </div>
              <div>
                <div>
                  <h2>The bridge is open</h2>
                  <p>You can cross the river again.</p>
                </div>
              </div>
              <div>
                <p>Written by the rangers.</p>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Forest news</title>
            </head>
            <body>
              <header>
                <h1>Forest news</h1>
                <nav>
                  <a href="index.html">Home</a>
                  <a href="archive.html">Archive</a>
                </nav>
              </header>
              <main>
                <article>
                  <h2>The bridge is open</h2>
                  <p>You can cross the river again.</p>
                </article>
              </main>
              <footer>
                <p>Written by the rangers.</p>
              </footer>
            </body>
            </html>
            """,
            [
                "The elements are `header`, `nav`, `main`, `article` and `footer`.",
                "The `article` goes inside `main`. Remember to change the closing tags too.",
            ],
            [
                Show("count header nav a\ntext main article h2\ntext footer p\ncount div", "2\nThe bridge is open\nWritten by the rangers.\n0"),
                Hide("text header h1\ncount main\ntext main article p\ntext nav a[href=\"archive.html\"]\ncount body > header\ncount body > main\ncount body > footer", "Forest news\n1\nYou can cross the river again.\nArchive\n1\n1\n1"),
            ]),

        Task("html-css", "css-selectors", "Mark the quests", Difficulty.Beginner,
            """
            Write three CSS rules in the `style` element. Don't change the HTML in the body.

            - The element with the id `title` is centred.
            - Elements with the class `done` have green text (`green`).
            - The list item with the class `boss` is bold.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Quests</title>
              <style>
                /* Add your three rules here */
              </style>
            </head>
            <body>
              <h1 id="title">Quests</h1>
              <ul>
                <li class="done">Find the key</li>
                <li>Feed the owl</li>
                <li class="boss">Face the troll</li>
              </ul>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Quests</title>
              <style>
                #title {
                  text-align: center;
                }
                .done {
                  color: green;
                }
                li.boss {
                  font-weight: bold;
                }
              </style>
            </head>
            <body>
              <h1 id="title">Quests</h1>
              <ul>
                <li class="done">Find the key</li>
                <li>Feed the owl</li>
                <li class="boss">Face the troll</li>
              </ul>
            </body>
            </html>
            """,
            [
                "An id starts with `#` and a class with `.`.",
                "The properties are `text-align`, `color` and `font-weight`.",
            ],
            [
                Show("style #title text-align\nstyle .done color\nstyle li.boss font-weight", "center\nrgb(0, 128, 0)\n700"),
                Hide("style li.boss color\nstyle li.done font-weight\nstyle ul li + li color\nstyle li.done color\nstyle h1 text-align", "rgb(0, 0, 0)\n400\nrgb(0, 0, 0)\nrgb(0, 128, 0)\ncenter"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>Quests</title>
                      <style>
                        «#title» {
                          text-align: «center»;
                        }
                        «.done» {
                          color: green;
                        }
                        «li.boss» {
                          font-weight: «bold»;
                        }
                      </style>
                    </head>
                    <body>
                      <h1 id="title">Quests</h1>
                      <ul>
                        <li class="done">Find the key</li>
                        <li>Feed the owl</li>
                        <li class="boss">Face the troll</li>
                      </ul>
                    </body>
                    </html>
                    """,
                    ".title", "#done"),
            },

        Task("html-css", "colours-and-type", "Paint the poster", Difficulty.Beginner,
            """
            Style the poster in the `style` element.

            - The page: the font `Georgia`, with `serif` as fallback, and a white background (`#ffffff`).
            - The heading: the colour `#663399`, the size `2rem`, centred.
            - The paragraph: the colour `rgb(34, 34, 34)`, the size `18px`, in italics.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Poster</title>
              <style>
                body {
                  font-family: sans-serif;
                }
              </style>
            </head>
            <body>
              <h1>Wanted</h1>
              <p>A brave baker for the night shift.</p>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Poster</title>
              <style>
                body {
                  font-family: Georgia, serif;
                  background-color: #ffffff;
                }
                h1 {
                  color: #663399;
                  font-size: 2rem;
                  text-align: center;
                }
                p {
                  color: rgb(34, 34, 34);
                  font-size: 18px;
                  font-style: italic;
                }
              </style>
            </head>
            <body>
              <h1>Wanted</h1>
              <p>A brave baker for the night shift.</p>
            </body>
            </html>
            """,
            [
                "Write one rule each for `body`, `h1` and `p`.",
                "Italics is `font-style: italic`, and the background is `background-color`.",
            ],
            [
                Show("style h1 color\nstyle h1 font-size\nstyle p font-size\nstyle body background-color", "rgb(102, 51, 153)\n32px\n18px\nrgb(255, 255, 255)"),
                Hide("style p color\nstyle p font-style\nstyle h1 text-align\nstyle p font-family", "rgb(34, 34, 34)\nitalic\ncenter\nGeorgia, serif"),
            ]) with
            {
                Pieces = new(
                    """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                      <meta charset="utf-8">
                      <title>Poster</title>
                      <style>
                        body {
                          font-family: Georgia, «serif»;
                          background-color: «#ffffff»;
                        }
                        h1 {
                          color: «#663399»;
                          font-size: «2rem»;
                          text-align: center;
                        }
                        p {
                          color: rgb(«34, 34, 34»);
                          «font-size»: 18px;
                          font-style: italic;
                        }
                      </style>
                    </head>
                    <body>
                      <h1>Wanted</h1>
                      <p>A brave baker for the night shift.</p>
                    </body>
                    </html>
                    """,
                    "px", "bold"),
            },

        Task("html-css", "box-model", "A card that fits", Difficulty.Intermediate,
            """
            Style the `.card` in `style.css`.

            - The card is exactly 200px wide, with padding and border included.
            - It has 16px of padding on all sides.
            - It has a solid border, 2px wide, in `#333333`.
            - It has 24px of margin above and below, and is centred horizontally.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Card</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="card">
                <h2>Map piece</h2>
                <p>One of four.</p>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Card</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="card">
                <h2>Map piece</h2>
                <p>One of four.</p>
              </div>
            </body>
            </html>
            """,
            [
                "`box-sizing: border-box` makes `width` include padding and border.",
                "`margin: 24px auto` sets top and bottom to 24px and shares the free space on the sides.",
            ],
            [
                Show("style .card width\nstyle .card box-sizing\nstyle .card padding-left\nstyle .card margin-left", "200px\nborder-box\n16px\n300px"),
                Hide("width 400\nstyle .card margin-left\nstyle .card margin-top\nstyle .card padding-top\nstyle .card border-top-width\nstyle .card border-top-style\nstyle .card border-top-color", "100px\n24px\n16px\n2px\nsolid\nrgb(51, 51, 51)"),
            ]) with
            {
                Files = [new("style.css",
                    """
                    body {
                      margin: 0;
                    }

                    .card {
                      width: 200px;
                    }
                    """)
                    { Solution = """
                    body {
                      margin: 0;
                    }

                    .card {
                      box-sizing: border-box;
                      width: 200px;
                      padding: 16px;
                      border: 2px solid #333333;
                      margin: 24px auto;
                    }
                    """ }],
            },

        Task("html-css", "flexbox", "The inn's menu bar", Difficulty.Intermediate,
            """
            Lay out the menu bar of the inn in `style.css`.

            - The items of `.bar` stand in one row.
            - They are centred vertically.
            - There is a 12px gap between them, and 8px of padding inside the bar.
            - The element with the class `search` grows to take all the free space.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Inn</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <nav class="bar">
                <span class="logo">The Inn</span>
                <span class="search">Search rooms</span>
                <a href="book.html">Book</a>
              </nav>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Inn</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <nav class="bar">
                <span class="logo">The Inn</span>
                <span class="search">Search rooms</span>
                <a href="book.html">Book</a>
              </nav>
            </body>
            </html>
            """,
            [
                "`display: flex` on `.bar` puts its children in a row.",
                "`align-items` and `gap` belong on `.bar`, `flex: 1` on `.search`.",
            ],
            [
                Show("style .bar display\nstyle .bar align-items\nstyle .bar column-gap\nstyle .search flex-grow", "flex\ncenter\n12px\n1"),
                Hide("style .bar flex-direction\nstyle .bar padding-left\nstyle .bar padding-top\nstyle .search flex-basis\nstyle .logo flex-grow", "row\n8px\n8px\n0%\n0"),
            ]) with
            {
                Files = [new("style.css",
                    """
                    body {
                      margin: 0;
                    }

                    .bar {
                      background-color: #eeeeee;
                    }
                    """)
                    { Solution = """
                    body {
                      margin: 0;
                    }

                    .bar {
                      background-color: #eeeeee;
                      display: flex;
                      align-items: center;
                      gap: 12px;
                      padding: 8px;
                    }

                    .search {
                      flex: 1;
                    }
                    """ }],
            },

        Task("html-css", "grid", "The monster gallery", Difficulty.Intermediate,
            """
            Turn the gallery into a grid in `style.css`.

            - `.gallery` is a grid with three equally wide columns.
            - There is a 10px gap between rows and between columns.
            - The element with the class `wide` covers two columns.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Gallery</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="gallery">
                <div class="wide">Dragon</div>
                <div>Owl</div>
                <div>Fox</div>
                <div>Troll</div>
              </div>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Gallery</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="gallery">
                <div class="wide">Dragon</div>
                <div>Owl</div>
                <div>Fox</div>
                <div>Troll</div>
              </div>
            </body>
            </html>
            """,
            [
                "`repeat(3, 1fr)` makes three equal columns.",
                "Spanning is set on the item: `grid-column: span 2`.",
            ],
            [
                Show("width 620\nstyle .gallery display\nstyle .gallery grid-template-columns\nstyle .wide width", "grid\n200px 200px 200px\n410px"),
                Hide("width 920\nstyle .gallery grid-template-columns\nstyle .gallery column-gap\nstyle .gallery row-gap\nstyle .wide width", "300px 300px 300px\n10px\n10px\n610px"),
            ]) with
            {
                Files = [new("style.css",
                    """
                    body {
                      margin: 0;
                    }
                    """)
                    { Solution = """
                    body {
                      margin: 0;
                    }

                    .gallery {
                      display: grid;
                      grid-template-columns: repeat(3, 1fr);
                      gap: 10px;
                    }

                    .wide {
                      grid-column: span 2;
                    }
                    """ }],
            },

        Task("html-css", "responsive-design", "From phone to desktop", Difficulty.Advanced,
            """
            The harbour town's page only fits a wide screen. Make it responsive, starting with the small screen.

            - In `index.html`, add the viewport `meta` tag with the content `width=device-width, initial-scale=1`.
            - Images are never wider than their container, and keep their proportions.
            - `.layout` has one column by default.
            - From a width of 600px, it has two columns: 200px, and the rest.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Harbour town</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="layout">
                <nav>Rooms, Food, Maps</nav>
                <main>
                  <img src="harbour.jpg" alt="Boats in the harbour" width="1200" height="800">
                  <p>Welcome to the harbour town.</p>
                </main>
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
              <title>Harbour town</title>
              <link rel="stylesheet" href="style.css">
            </head>
            <body>
              <div class="layout">
                <nav>Rooms, Food, Maps</nav>
                <main>
                  <img src="harbour.jpg" alt="Boats in the harbour" width="1200" height="800">
                  <p>Welcome to the harbour town.</p>
                </main>
              </div>
            </body>
            </html>
            """,
            [
                "Write the one-column layout first, then change it inside `@media (min-width: 600px)`.",
                "`max-width: 100%` with `height: auto` keeps an image inside its column. The rest of a grid is `1fr`.",
            ],
            [
                Show("width 360\nattr meta[name=\"viewport\"] content\nstyle .layout grid-template-columns\nstyle img max-width", "width=device-width, initial-scale=1\n360px\n100%"),
                Hide("width 800\nstyle .layout grid-template-columns\nstyle img max-width\nattr meta[name=\"viewport\"] content", "200px 600px\n100%\nwidth=device-width, initial-scale=1"),
                Hide("width 600\nstyle .layout grid-template-columns", "200px 400px"),
                Hide("width 599\nstyle .layout grid-template-columns", "599px"),
            ]) with
            {
                Files = [new("style.css",
                    """
                    body {
                      margin: 0;
                    }

                    .layout {
                      display: grid;
                      grid-template-columns: 200px 600px;
                    }
                    """)
                    { Solution = """
                    body {
                      margin: 0;
                    }

                    img {
                      max-width: 100%;
                      height: auto;
                    }

                    .layout {
                      display: grid;
                      grid-template-columns: 1fr;
                    }

                    @media (min-width: 600px) {
                      .layout {
                        grid-template-columns: 200px 1fr;
                      }
                    }
                    """ }],
            },

        Task("html-css", "accessibility", "Light the lighthouse for everyone", Difficulty.Advanced,
            """
            This page is hard to use with a screen reader or a keyboard. Fix it.

            - Put the whole content of the page in `main`.
            - `Visit us` is the level just below the main heading.
            - The photo gets the alternative text `A white lighthouse on a cliff`. The waves are only decoration.
            - The link text is `opening hours`.
            - The email field gets a label with the text `Email`.
            - `Subscribe` is a real button with the class `send`.
            - The `×` button is named `Close` for screen readers.
            - The note is too pale: give it the colour `#555555`.
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Lighthouse</title>
              <style>
                .note {
                  color: #bbbbbb;
                }
              </style>
            </head>
            <body>
              <h1>The lighthouse</h1>
              <h4>Visit us</h4>
              <img class="photo" src="lighthouse.jpg">
              <img class="divider" src="waves.png">
              <p class="note">Open on weekends.</p>
              <p>See our <a href="times.html">click here</a>.</p>
              <input id="mail" type="email" placeholder="Email">
              <div class="send">Subscribe</div>
              <button class="close" type="button">×</button>
            </body>
            </html>
            """,
            """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Lighthouse</title>
              <style>
                .note {
                  color: #555555;
                }
              </style>
            </head>
            <body>
              <main>
                <h1>The lighthouse</h1>
                <h2>Visit us</h2>
                <img class="photo" src="lighthouse.jpg" alt="A white lighthouse on a cliff">
                <img class="divider" src="waves.png" alt="">
                <p class="note">Open on weekends.</p>
                <p>See our <a href="times.html">opening hours</a>.</p>
                <label for="mail">Email</label>
                <input id="mail" type="email">
                <button class="send" type="button">Subscribe</button>
                <button class="close" type="button" aria-label="Close">×</button>
              </main>
            </body>
            </html>
            """,
            [
                "Decoration gets an empty `alt=\"\"`. A symbol button gets `aria-label`.",
                "A label needs `for=\"mail\"`. The heading below `h1` is `h2`.",
            ],
            [
                Show("text main h2\nattr img.photo alt\nattr img.divider alt\ntext a\ntext label[for=\"mail\"]\ntext button.send\nattr button.close aria-label\nstyle .note color", "Visit us\nA white lighthouse on a cliff\n\nopening hours\nEmail\nSubscribe\nClose\nrgb(85, 85, 85)"),
                Hide("count main\ncount main > *\ncount h4\ncount div\ncount button\ncount img[alt]\nattr a href", "1\n10\n0\n0\n2\n2\ntimes.html"),
            ]),
    ];
}
