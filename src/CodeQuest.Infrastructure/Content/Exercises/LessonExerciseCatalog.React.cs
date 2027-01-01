using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> React =>
    [
        Task("react", "components-and-jsx", "Two player cards", Difficulty.Beginner,
            """
            Make a component `Card` that returns a `div` with the class `card`. Inside it, an `h2` shows the variable `name` and a `p` shows `Level` followed by the variable `level`.

            `App` shows an `h1` with the text `Team` and then **two** cards. The texts on the page are:

            ```text
            Team
            Ada
            Level 3
            ```
            """,
            """
            function Card() {
              const name = "Ada";
              const level = 3;
              // Show the name and the level
              return <div></div>;
            }

            export default function App() {
              return (
                <main>
                  <h1>Team</h1>
                </main>
              );
            }
            """,
            """
            function Card() {
              const name = "Ada";
              const level = 3;
              return (
                <div className="card">
                  <h2>{name}</h2>
                  <p>Level {level}</p>
                </div>
              );
            }

            export default function App() {
              return (
                <main>
                  <h1>Team</h1>
                  <Card />
                  <Card />
                </main>
              );
            }
            """,
            [
                "JSX uses `className`, and braces show the value of a variable: `{name}`.",
                "Use your component like a tag, once per card: `<Card />`.",
            ],
            [
                Show("text h1\ncount .card\ntext .card h2\ntext .card p", "Team\n2\nAda\nLevel 3"),
                Hide("count h2\ntext .card:nth-of-type(2) p\nattr main div class", "2\nLevel 3\ncard"),
            ]) with
            {
                Pieces = new(
                    """
                    function Card() {
                      const name = "Ada";
                      const level = 3;
                      return (
                        <div «className="card"»>
                          <h2>«{name}»</h2>
                          <p>Level «{level}»</p>
                        </div>
                      );
                    }

                    export default function App() {
                      return (
                        <main>
                          <h1>Team</h1>
                          «<Card />»
                          <Card />
                        </main>
                      );
                    }
                    """,
                    "class=\"card\"", "\"name\"", "<card />"),
            },

        Task("react", "props", "Scoreboard rows", Difficulty.Beginner,
            """
            Finish the component `Player`. It gets the props `name` and `xp`, and returns an `li` with the text `name: xp XP`. When `xp` is left out it is `0`.

            `App` shows Ada with 120, Bo with 45 and Cy with no `xp` prop:

            ```text
            Ada: 120 XP
            Bo: 45 XP
            Cy: 0 XP
            ```
            """,
            """
            function Player() {
              return <li>?</li>;
            }

            export default function App() {
              return (
                <ul>
                  <Player name="Ada" />
                </ul>
              );
            }
            """,
            """
            function Player({ name, xp = 0 }) {
              return <li>{name}: {xp} XP</li>;
            }

            export default function App() {
              return (
                <ul>
                  <Player name="Ada" xp={120} />
                  <Player name="Bo" xp={45} />
                  <Player name="Cy" />
                </ul>
              );
            }
            """,
            [
                "Unpack the props in the parameter list, with a default: `{ name, xp = 0 }`.",
                "A number is passed in braces: `xp={120}`.",
            ],
            [
                Show("text li:nth-child(1)\ntext li:nth-child(2)\ntext li:nth-child(3)", "Ada: 120 XP\nBo: 45 XP\nCy: 0 XP"),
                Hide("count li\ntext ul", "3\nAda: 120 XPBo: 45 XPCy: 0 XP"),
            ]) with
            {
                Pieces = new(
                    """
                    function Player({ name, «xp = 0» }) {
                      return <li>«{name}»: «{xp}» XP</li>;
                    }

                    export default function App() {
                      return (
                        <ul>
                          <Player name="Ada" «xp={120}» />
                          <Player name="Bo" xp={45} />
                          <Player «name="Cy"» />
                        </ul>
                      );
                    }
                    """,
                    "xp: 0", "{props.name}", "name={Cy}"),
            },

        Task("react", "lists-and-keys", "Open tasks only", Difficulty.Beginner,
            """
            `App` has an array of tasks. Show a `p` with the number of tasks that are **not** done, followed by `open`, and a `ul` with one `li` per open task showing its title. Use the task's `id` as the key.

            For the array in the starter, the texts are:

            ```text
            2 open
            Read docs
            Write code
            ```
            """,
            """
            const tasks = [
              { id: 1, title: "Read docs", done: false },
              { id: 2, title: "Install Node", done: true },
              { id: 3, title: "Write code", done: false },
            ];

            export default function App() {
              return (
                <>
                  <p>0 open</p>
                  <ul></ul>
                </>
              );
            }
            """,
            """
            const tasks = [
              { id: 1, title: "Read docs", done: false },
              { id: 2, title: "Install Node", done: true },
              { id: 3, title: "Write code", done: false },
            ];

            export default function App() {
              const open = tasks.filter((task) => !task.done);
              return (
                <>
                  <p>{open.length} open</p>
                  <ul>
                    {open.map((task) => (
                      <li key={task.id}>{task.title}</li>
                    ))}
                  </ul>
                </>
              );
            }
            """,
            [
                "`filter` picks the open tasks and `map` turns each one into an `li`.",
                "`open.length` is the number to show, and `key={task.id}` goes on the `li`.",
            ],
            [
                Show("text p\ntext li:nth-child(1)\ntext li:nth-child(2)", "2 open\nRead docs\nWrite code"),
                Hide("count li\ntext ul", "2\nRead docsWrite code"),
            ]) with
            {
                Pieces = new(
                    """
                    const tasks = [
                      { id: 1, title: "Read docs", done: false },
                      { id: 2, title: "Install Node", done: true },
                      { id: 3, title: "Write code", done: false },
                    ];

                    export default function App() {
                      const open = tasks.«filter»((task) => «!task.done»);
                      return (
                        <>
                          <p>«{open.length}» open</p>
                          <ul>
                            {open.«map»((task) => (
                              <li key={«task.id»}>{task.title}</li>
                            ))}
                          </ul>
                        </>
                      );
                    }
                    """,
                    "forEach", "task.done", "task.title"),
            },

        Task("react", "events", "Take the order", Difficulty.Beginner,
            """
            Give the two buttons click handlers. Clicking `#tea` must log `One tea, please` and clicking `#coffee` must log `One coffee, please`. Use one function `order(drink)` for both.

            For the clicks tea, coffee, tea, the output is:

            ```text
            One tea, please
            One coffee, please
            One tea, please
            ```
            """,
            """
            export default function App() {
              function order(drink) {
                // Log the order here
              }

              return (
                <div>
                  <button id="tea">Tea</button>
                  <button id="coffee">Coffee</button>
                </div>
              );
            }
            """,
            """
            export default function App() {
              function order(drink) {
                console.log("One " + drink + ", please");
              }

              return (
                <div>
                  <button id="tea" onClick={() => order("tea")}>Tea</button>
                  <button id="coffee" onClick={() => order("coffee")}>Coffee</button>
                </div>
              );
            }
            """,
            [
                "The prop is `onClick`, with a capital C.",
                "To pass an argument, wrap the call: `onClick={() => order(\"tea\")}`.",
            ],
            [
                Show("click #tea\nclick #coffee\nclick #tea", "One tea, please\nOne coffee, please\nOne tea, please"),
                Hide("click #coffee\nclick #coffee\ntext #tea", "One coffee, please\nOne coffee, please\nTea"),
            ]) with
            {
                Pieces = new(
                    """
                    export default function App() {
                      function order(drink) {
                        console.log(«"One " + drink + ", please"»);
                      }

                      return (
                        <div>
                          <button id="tea" «onClick»={«() => order("tea")»}>Tea</button>
                          <button id="coffee" onClick={() => order(«"coffee"»)}>Coffee</button>
                        </div>
                      );
                    }
                    """,
                    "order(\"tea\")", "onclick", "drink"),
            },

        Task("react", "state", "A counter that triples", Difficulty.Beginner,
            """
            Make the counter work. The `p` shows the count, starting at `0`.

            - `#one` adds 1.
            - `#three` adds 1 **three times**, using an updater function.
            - `#reset` sets it back to 0.

            After one click on `#one` and one on `#three`, the `p` shows `4`.
            """,
            """
            import { useState } from "react";

            export default function App() {
              let count = 0;

              return (
                <div>
                  <p>{count}</p>
                  <button id="one">+1</button>
                  <button id="three">+3</button>
                  <button id="reset">Reset</button>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [count, setCount] = useState(0);

              function addThree() {
                setCount((c) => c + 1);
                setCount((c) => c + 1);
                setCount((c) => c + 1);
              }

              return (
                <div>
                  <p>{count}</p>
                  <button id="one" onClick={() => setCount(count + 1)}>+1</button>
                  <button id="three" onClick={addThree}>+3</button>
                  <button id="reset" onClick={() => setCount(0)}>Reset</button>
                </div>
              );
            }
            """,
            [
                "Replace the plain variable with `useState(0)`.",
                "An updater gets the latest value: `setCount((c) => c + 1)`.",
            ],
            [
                Show("text p\nclick #one\nclick #three\ntext p", "0\n4"),
                Hide("click #three\nclick #three\ntext p\nclick #reset\ntext p\nclick #one\ntext p", "6\n0\n1"),
            ]) with
            {
                Pieces = new(
                    """
                    import { useState } from "react";

                    export default function App() {
                      const [count, setCount] = «useState(0)»;

                      function addThree() {
                        setCount(«(c) => c + 1»);
                        setCount((c) => c + 1);
                        setCount((c) => c + 1);
                      }

                      return (
                        <div>
                          <p>{count}</p>
                          <button id="one" onClick={() => setCount(«count + 1»)}>+1</button>
                          <button id="three" onClick={«addThree»}>+3</button>
                          <button id="reset" onClick={() => «setCount(0)»}>Reset</button>
                        </div>
                      );
                    }
                    """,
                    "addThree()", "count = 0", "useState()"),
            },

        Task("react", "conditional-rendering", "The inbox badge", Difficulty.Intermediate,
            """
            `App` keeps the number of unread messages.

            - With none, show `<p>No new messages</p>` and **no** badge.
            - Otherwise show `<b class="badge">` with the number, and no `p`.
            - `#receive` adds one message.
            - `#read` marks all as read. It only exists while there are unread messages.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [unread, setUnread] = useState(0);

              return (
                <div>
                  <b className="badge">{unread}</b>
                  <button id="receive" onClick={() => setUnread(unread + 1)}>Receive</button>
                  <button id="read">Mark all read</button>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [unread, setUnread] = useState(0);

              return (
                <div>
                  {unread === 0 ? <p>No new messages</p> : <b className="badge">{unread}</b>}
                  <button id="receive" onClick={() => setUnread(unread + 1)}>Receive</button>
                  {unread > 0 && (
                    <button id="read" onClick={() => setUnread(0)}>Mark all read</button>
                  )}
                </div>
              );
            }
            """,
            [
                "A ternary can choose between the `p` and the badge.",
                "Use `unread > 0 && ...`, not `unread && ...`, or a `0` shows up.",
            ],
            [
                Show("text p\ncount .badge\nclick #receive\nclick #receive\ntext .badge\ncount p", "No new messages\n0\n2\n0"),
                Hide("count #read\ntext div\nclick #receive\ncount #read\nclick #read\ncount .badge\ntext p", "0\nNo new messagesReceive\n1\n0\nNo new messages"),
            ]),

        Task("react", "controlled-forms", "The guest list", Difficulty.Intermediate,
            """
            Build a guest form.

            - The input `#name` is controlled by state.
            - While the field holds something other than spaces, the `p` shows `Hello, <name>!` with the spaces trimmed off. Otherwise it shows `Who is there?`.
            - The button `#add` is `disabled` while the name is empty or only spaces.
            - A click on it adds the trimmed name as an `li` and empties the field.

            You can use the button's `onClick`, or a `form` with `onSubmit` where you call `e.preventDefault()`.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [name, setName] = useState("");
              const [guests, setGuests] = useState([]);

              return (
                <div>
                  <input id="name" />
                  <p>Who is there?</p>
                  <button id="add">Add</button>
                  <ul></ul>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [name, setName] = useState("");
              const [guests, setGuests] = useState([]);
              const trimmed = name.trim();

              function add() {
                setGuests([...guests, trimmed]);
                setName("");
              }

              return (
                <div>
                  <input id="name" value={name} onChange={(e) => setName(e.target.value)} />
                  <p>{trimmed ? `Hello, ${trimmed}!` : "Who is there?"}</p>
                  <button id="add" disabled={trimmed === ""} onClick={add}>Add</button>
                  <ul>
                    {guests.map((guest, i) => <li key={i}>{guest}</li>)}
                  </ul>
                </div>
              );
            }
            """,
            [
                "Give the input `value={name}` and set the state from `e.target.value`.",
                "Calculate `name.trim()` while rendering; it decides both the greeting and `disabled`.",
            ],
            [
                Show("count #add[disabled]\ntype #name | Ada\ntext p\ncount #add[disabled]\nclick #add\ntext li\ntext p", "1\nHello, Ada!\n0\nAda\nWho is there?"),
                Hide("type #name | Bo\nclick #add\ntype #name | Cy\nclick #add\ncount li\ntext li:nth-child(2)\nattr #name value\ncount #add[disabled]", "2\nCy\n\n1"),
            ]),

        Task("react", "updating-objects-and-arrays", "The backpack", Difficulty.Intermediate,
            """
            `App` keeps a list of items, each `{ id, name, qty }`. Every `li` shows `name x qty` and has two buttons.

            - `.more` raises that item's quantity by 1.
            - `.drop` removes the item.
            - The button `#add` adds an item named after the text in `#item`, with quantity 1, then empties the field.

            Never change the old array or its objects: React must get new ones.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [items, setItems] = useState([{ id: 1, name: "Rope", qty: 1 }]);
              const [text, setText] = useState("");

              function add() {
                items.push({ id: items.length + 1, name: text, qty: 1 });
                setItems(items);
              }

              return (
                <div>
                  <input id="item" value={text} onChange={(e) => setText(e.target.value)} />
                  <button id="add" onClick={add}>Add</button>
                  <ul>
                    {items.map((item) => (
                      <li key={item.id}>
                        <span>{item.name} x {item.qty}</span>
                        <button className="more">+</button>
                        <button className="drop">Drop</button>
                      </li>
                    ))}
                  </ul>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [items, setItems] = useState([{ id: 1, name: "Rope", qty: 1 }]);
              const [text, setText] = useState("");
              const [nextId, setNextId] = useState(2);

              function add() {
                setItems([...items, { id: nextId, name: text, qty: 1 }]);
                setNextId(nextId + 1);
                setText("");
              }

              function more(id) {
                setItems(items.map((item) => item.id === id ? { ...item, qty: item.qty + 1 } : item));
              }

              function drop(id) {
                setItems(items.filter((item) => item.id !== id));
              }

              return (
                <div>
                  <input id="item" value={text} onChange={(e) => setText(e.target.value)} />
                  <button id="add" onClick={add}>Add</button>
                  <ul>
                    {items.map((item) => (
                      <li key={item.id}>
                        <span>{item.name} x {item.qty}</span>
                        <button className="more" onClick={() => more(item.id)}>+</button>
                        <button className="drop" onClick={() => drop(item.id)}>Drop</button>
                      </li>
                    ))}
                  </ul>
                </div>
              );
            }
            """,
            [
                "Add with `[...items, newItem]`, remove with `filter`.",
                "To change one item, `map` over the list and spread it: `{ ...item, qty: item.qty + 1 }`.",
            ],
            [
                Show("type #item | Torch\nclick #add\ncount li\nclick li:nth-child(2) .more\ntext li:nth-child(2) span\ntext li:nth-child(1) span", "2\nTorch x 2\nRope x 1"),
                Hide("click .more\nclick .more\ntext span\ntype #item | Map\nclick #add\nattr #item value\nclick li:nth-child(1) .drop\ncount li\ntext span", "Rope x 3\n\n1\nMap x 1"),
            ]),

        Task("react", "sharing-state", "Only one panel open", Difficulty.Intermediate,
            """
            Each `Panel` now has its own state, so both answers can be open at once. Lift the state to `App` so that **at most one** panel is open.

            - At the start none is open.
            - Clicking a panel's button opens it and closes the other.
            - A closed panel has no `p.answer`.
            - The `p#open` in `App` shows the title of the open panel, or `none`.
            """,
            """
            import { useState } from "react";

            function Panel({ id, title, text }) {
              const [open, setOpen] = useState(false);
              return (
                <section>
                  <button id={id} onClick={() => setOpen(true)}>{title}</button>
                  {open && <p className="answer">{text}</p>}
                </section>
              );
            }

            export default function App() {
              return (
                <div>
                  <p id="open">none</p>
                  <Panel id="jsx" title="JSX" text="Markup in JavaScript" />
                  <Panel id="props" title="Props" text="Data from the parent" />
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            function Panel({ id, title, text, open, onShow }) {
              return (
                <section>
                  <button id={id} onClick={onShow}>{title}</button>
                  {open && <p className="answer">{text}</p>}
                </section>
              );
            }

            export default function App() {
              const [active, setActive] = useState("none");
              return (
                <div>
                  <p id="open">{active}</p>
                  <Panel id="jsx" title="JSX" text="Markup in JavaScript"
                    open={active === "JSX"} onShow={() => setActive("JSX")} />
                  <Panel id="props" title="Props" text="Data from the parent"
                    open={active === "Props"} onShow={() => setActive("Props")} />
                </div>
              );
            }
            """,
            [
                "Keep one state in `App`: which panel is open.",
                "Pass each `Panel` a boolean `open` and a function `onShow`.",
            ],
            [
                Show("count .answer\nclick #jsx\ntext .answer\nclick #props\ncount .answer\ntext .answer\ntext #open", "0\nMarkup in JavaScript\n1\nData from the parent\nProps"),
                Hide("text #open\nclick #props\nclick #jsx\ncount .answer\ntext #open\ntext .answer", "none\n1\nJSX\nMarkup in JavaScript"),
            ]),

        Task("react", "effects", "Join and leave rooms", Difficulty.Intermediate,
            """
            The chat has a selected `room`. Add an effect that:

            - logs `Joined <room>` when the component appears and whenever the room changes,
            - logs `Left <room>` for the old room **before** joining the new one.

            Clicking the room you are already in logs nothing. The `h2` already shows the room.

            For the clicks `#games` and then `#help`:

            ```text
            Joined lobby
            Left lobby
            Joined games
            Left games
            Joined help
            ```
            """,
            """
            import { useEffect, useState } from "react";

            export default function App() {
              const [room, setRoom] = useState("lobby");

              console.log("Joined " + room);

              return (
                <div>
                  <h2>{room}</h2>
                  <button id="lobby" onClick={() => setRoom("lobby")}>Lobby</button>
                  <button id="games" onClick={() => setRoom("games")}>Games</button>
                  <button id="help" onClick={() => setRoom("help")}>Help</button>
                </div>
              );
            }
            """,
            """
            import { useEffect, useState } from "react";

            export default function App() {
              const [room, setRoom] = useState("lobby");

              useEffect(() => {
                console.log("Joined " + room);
                return () => console.log("Left " + room);
              }, [room]);

              return (
                <div>
                  <h2>{room}</h2>
                  <button id="lobby" onClick={() => setRoom("lobby")}>Lobby</button>
                  <button id="games" onClick={() => setRoom("games")}>Games</button>
                  <button id="help" onClick={() => setRoom("help")}>Help</button>
                </div>
              );
            }
            """,
            [
                "Put the log inside `useEffect` with `[room]` as dependencies.",
                "Return a cleanup function from the effect; it logs the room that effect joined.",
            ],
            [
                Show("click #games\nclick #help", "Joined lobby\nLeft lobby\nJoined games\nLeft games\nJoined help"),
                Hide("click #lobby\nclick #help\nclick #help\ntext h2", "Joined lobby\nLeft lobby\nJoined help\nhelp"),
            ]),

        Task("react", "reducers", "A cart reducer", Difficulty.Advanced,
            """
            Write `reducer` for a shopping cart. The state is an array of `{ name, qty }`, and the actions are:

            - `{ type: "add", name }`: adds the item with `qty` 1, or raises its `qty` by 1 if it is there.
            - `{ type: "remove", name }`: lowers `qty` by 1 and removes the item at 0.
            - `{ type: "clear" }`: empties the cart.

            Do not change the old state. The rest of `App` is ready.
            """,
            """
            import { useReducer } from "react";

            function reducer(cart, action) {
              // Handle add, remove and clear
              return cart;
            }

            export default function App() {
              const [cart, dispatch] = useReducer(reducer, []);
              const total = cart.reduce((sum, item) => sum + item.qty, 0);

              return (
                <div>
                  <p>{total} items</p>
                  <button id="apple" onClick={() => dispatch({ type: "add", name: "apple" })}>Add apple</button>
                  <button id="pear" onClick={() => dispatch({ type: "add", name: "pear" })}>Add pear</button>
                  <button id="less" onClick={() => dispatch({ type: "remove", name: "apple" })}>Remove apple</button>
                  <button id="clear" onClick={() => dispatch({ type: "clear" })}>Clear</button>
                  <ul>
                    {cart.map((item) => <li key={item.name}>{item.name}: {item.qty}</li>)}
                  </ul>
                </div>
              );
            }
            """,
            """
            import { useReducer } from "react";

            function reducer(cart, action) {
              switch (action.type) {
                case "add":
                  if (cart.some((item) => item.name === action.name)) {
                    return cart.map((item) =>
                      item.name === action.name ? { ...item, qty: item.qty + 1 } : item);
                  }
                  return [...cart, { name: action.name, qty: 1 }];
                case "remove":
                  return cart
                    .map((item) => item.name === action.name ? { ...item, qty: item.qty - 1 } : item)
                    .filter((item) => item.qty > 0);
                case "clear":
                  return [];
                default:
                  throw new Error("Unknown action: " + action.type);
              }
            }

            export default function App() {
              const [cart, dispatch] = useReducer(reducer, []);
              const total = cart.reduce((sum, item) => sum + item.qty, 0);

              return (
                <div>
                  <p>{total} items</p>
                  <button id="apple" onClick={() => dispatch({ type: "add", name: "apple" })}>Add apple</button>
                  <button id="pear" onClick={() => dispatch({ type: "add", name: "pear" })}>Add pear</button>
                  <button id="less" onClick={() => dispatch({ type: "remove", name: "apple" })}>Remove apple</button>
                  <button id="clear" onClick={() => dispatch({ type: "clear" })}>Clear</button>
                  <ul>
                    {cart.map((item) => <li key={item.name}>{item.name}: {item.qty}</li>)}
                  </ul>
                </div>
              );
            }
            """,
            [
                "`switch` on `action.type` and return a new array in every case.",
                "For `remove`, lower the quantity with `map`, then `filter` away items at 0.",
            ],
            [
                Show("click #apple\nclick #apple\nclick #pear\ntext p\ntext li:nth-child(1)\nclick #less\ntext li:nth-child(1)", "3 items\napple: 2\napple: 1"),
                Hide("click #less\ntext p\nclick #apple\nclick #less\ncount li\nclick #pear\nclick #pear\ntext li\nclick #clear\ncount li\ntext p", "0 items\n0\npear: 2\n0\n0 items"),
            ]),

        Task("react", "context", "A theme for the whole tree", Difficulty.Advanced,
            """
            `Card` sits deep in the tree and needs the theme, but `Layout` should not have to pass it on.

            - Create a context and provide the current theme from `App`.
            - `Card` reads it: its `div` gets the theme as `className`, and its `p` shows `Theme: <theme>`.
            - The theme starts as `light`; `#toggle` switches between `light` and `dark`.

            Keep `Layout` without props.
            """,
            """
            import { createContext, useContext, useState } from "react";

            function Card() {
              return (
                <div className="light">
                  <p>Theme: ?</p>
                </div>
              );
            }

            function Layout() {
              return (
                <main>
                  <Card />
                </main>
              );
            }

            export default function App() {
              const [theme, setTheme] = useState("light");

              return (
                <>
                  <Layout />
                  <button id="toggle">Toggle</button>
                </>
              );
            }
            """,
            """
            import { createContext, useContext, useState } from "react";

            const ThemeContext = createContext("light");

            function Card() {
              const theme = useContext(ThemeContext);
              return (
                <div className={theme}>
                  <p>Theme: {theme}</p>
                </div>
              );
            }

            function Layout() {
              return (
                <main>
                  <Card />
                </main>
              );
            }

            export default function App() {
              const [theme, setTheme] = useState("light");

              return (
                <ThemeContext value={theme}>
                  <Layout />
                  <button id="toggle" onClick={() => setTheme(theme === "light" ? "dark" : "light")}>Toggle</button>
                </ThemeContext>
              );
            }
            """,
            [
                "`createContext` goes outside the components, and `useContext` inside `Card`.",
                "Wrap the tree in `<ThemeContext value={theme}>`.",
            ],
            [
                Show("text p\nattr main div class\nclick #toggle\ntext p\nattr main div class", "Theme: light\nlight\nTheme: dark\ndark"),
                Hide("click #toggle\nclick #toggle\ntext p\nclick #toggle\ncount div.dark\ncount div.light", "Theme: light\n1\n0"),
            ]),

        Task("react", "custom-hooks", "Write useToggle", Difficulty.Advanced,
            """
            Write the custom hook `useToggle(initial)`. It returns `[on, toggle]`, where `on` is a boolean that starts as `initial` and `toggle()` flips it.

            `App` already uses it twice: the lamp starts off and the door starts open. Each has its own state.
            """,
            """
            import { useState } from "react";

            function useToggle(initial) {
              // Keep the value in state and return it with a function that flips it
              return [initial, () => {}];
            }

            export default function App() {
              const [lamp, toggleLamp] = useToggle(false);
              const [door, toggleDoor] = useToggle(true);

              return (
                <div>
                  <p id="lamp">Lamp {lamp ? "on" : "off"}</p>
                  <button id="switch" onClick={toggleLamp}>Switch</button>
                  <p id="door">Door {door ? "open" : "closed"}</p>
                  <button id="push" onClick={toggleDoor}>Push</button>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            function useToggle(initial) {
              const [on, setOn] = useState(initial);
              const toggle = () => setOn((value) => !value);
              return [on, toggle];
            }

            export default function App() {
              const [lamp, toggleLamp] = useToggle(false);
              const [door, toggleDoor] = useToggle(true);

              return (
                <div>
                  <p id="lamp">Lamp {lamp ? "on" : "off"}</p>
                  <button id="switch" onClick={toggleLamp}>Switch</button>
                  <p id="door">Door {door ? "open" : "closed"}</p>
                  <button id="push" onClick={toggleDoor}>Push</button>
                </div>
              );
            }
            """,
            [
                "A custom hook can call `useState` like a component does.",
                "Flip with an updater: `setOn((value) => !value)`.",
            ],
            [
                Show("text #lamp\ntext #door\nclick #switch\ntext #lamp\ntext #door", "Lamp off\nDoor open\nLamp on\nDoor open"),
                Hide("click #push\ntext #door\ntext #lamp\nclick #switch\nclick #switch\nclick #push\ntext #lamp\ntext #door", "Door closed\nLamp off\nLamp off\nDoor open"),
            ]),
    ];
}
