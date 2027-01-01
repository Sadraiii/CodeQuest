using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> React() =>
    [
        Quest("high-water", "High water", CodeLanguage.React, "react", Difficulty.Beginner,
            """
            Memo the elephant remembers how high the water has been. The spring itself only knows how high it is now.

            - `Rise` makes the water 1 higher, and `Fall` makes it 1 lower. It can't go below 0.
            - `p#now` shows `Water: ` and the level.
            - `p#highest` shows `Highest: ` and the highest level there has been. It never goes down.

            Both start at 0.
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [level, setLevel] = useState(0);

              return (
                <div>
                  <p id="now">Water: {level}</p>
                  <p id="highest">Highest: {level}</p>
                  <button id="rise" onClick={() => setLevel(level + 1)}>Rise</button>
                  <button id="fall" onClick={() => setLevel(level - 1)}>Fall</button>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            export default function App() {
              const [level, setLevel] = useState(0);
              const [highest, setHighest] = useState(0);

              function rise() {
                setLevel(level + 1);
                setHighest(Math.max(highest, level + 1));
              }

              function fall() {
                setLevel(Math.max(0, level - 1));
              }

              return (
                <div>
                  <p id="now">Water: {level}</p>
                  <p id="highest">Highest: {highest}</p>
                  <button id="rise" onClick={rise}>Rise</button>
                  <button id="fall" onClick={fall}>Fall</button>
                </div>
              );
            }
            """,
            [
                "The highest level can't be worked out from the level now, so it has to be remembered. How do you make a component remember one more thing?",
                "`level` doesn't change until the component is drawn again. Compare the highest level with the new one, `level + 1`, and remember the larger of the two.",
            ],
            [
                new(
                    "click #rise\nclick #rise\nclick #fall\ntext #now\ntext #highest",
                    "Water: 1\nHighest: 2"),
                new(
                    "click #fall\ntext #now\nclick #rise\ntext #now\ntext #highest",
                    "Water: 0\nWater: 1\nHighest: 1", Hidden: true),
                new(
                    "click #rise\nclick #rise\nclick #rise\nclick #fall\nclick #fall\nclick #rise\ntext #now\ntext #highest\nclick #rise\nclick #rise\ntext #highest",
                    "Water: 2\nHighest: 3\nHighest: 4", Hidden: true),
            ]),

        Quest("ten-litres", "Ten litres, two pools", CodeLanguage.React, "react", Difficulty.Intermediate,
            """
            There are ten litres in the two pools, and no more are coming. Pour some out of one, and it must end up in the other. But each pool keeps its own count, so the water disappears on the way.

            Move the state up to `App`, so there is only one truth about the water.

            - Each pool starts with 5 litres. Its `p` shows, for example, `Left: 5 litres`.
            - Pouring moves 1 litre to the other pool.
            - The button of an empty pool is disabled.
            - `p#total` shows how much there is in all. Work it out from the two pools.
            """,
            """
            import { useState } from "react";

            function Pool({ id, name }) {
              const [litres, setLitres] = useState(5);
              return (
                <section id={id}>
                  <p>{name}: {litres} litres</p>
                  <button onClick={() => setLitres(litres - 1)}>Pour into the other</button>
                </section>
              );
            }

            export default function App() {
              return (
                <main>
                  <Pool id="left" name="Left" />
                  <Pool id="right" name="Right" />
                  <p id="total">In all: 10 litres</p>
                </main>
              );
            }
            """,
            """
            import { useState } from "react";

            function Pool({ id, name, litres, onPour }) {
              return (
                <section id={id}>
                  <p>{name}: {litres} litres</p>
                  <button onClick={onPour} disabled={litres === 0}>Pour into the other</button>
                </section>
              );
            }

            export default function App() {
              const [left, setLeft] = useState(5);
              const [right, setRight] = useState(5);

              function pour(litres) {
                setLeft(left - litres);
                setRight(right + litres);
              }

              return (
                <main>
                  <Pool id="left" name="Left" litres={left} onPour={() => pour(1)} />
                  <Pool id="right" name="Right" litres={right} onPour={() => pour(-1)} />
                  <p id="total">In all: {left + right} litres</p>
                </main>
              );
            }
            """,
            [
                "A pool can't change its neighbour. Who knows both of them?",
                "Keep both amounts in `App`. Give each `Pool` the prop `litres` and a function, such as `onPour`, that the button calls.",
            ],
            [
                new(
                    "click #left button\nclick #left button\ntext #left p\ntext #right p\ntext #total",
                    "Left: 3 litres\nRight: 7 litres\nIn all: 10 litres"),
                new(
                    "click #right button\nclick #right button\nclick #right button\nclick #right button\nclick #right button\ntext #right p\ntext #left p\ncount #right button[disabled]\ncount #left button[disabled]\ntext #total",
                    "Right: 0 litres\nLeft: 10 litres\n1\n0\nIn all: 10 litres", Hidden: true),
                new(
                    "click #left button\nclick #right button\nclick #right button\ntext #left p\ntext #right p\nclick #left button\ntext #right p",
                    "Left: 6 litres\nRight: 4 litres\nRight: 5 litres", Hidden: true),
            ]),

        Quest("take-it-back", "Take it back", CodeLanguage.React, "react", Difficulty.Advanced,
            """
            Memo writes notes, regrets them, and regrets regretting them. Write the `reducer` that can undo and redo.

            The state has three parts: `now` is the list of notes on the screen, `past` is the earlier lists, and `future` is the lists that have been undone.

            - `{ type: "write", text }`: the note goes last in the list. When something new is written, there is nothing left to redo.
            - `{ type: "undo" }`: back to the list before.
            - `{ type: "redo" }`: forward again to the list that was undone last.
            - Undo and redo change nothing when there is nowhere to go.

            Don't change the old state. The rest of `App` is ready.
            """,
            """
            import { useReducer, useState } from "react";

            function reducer(state, action) {
              const { past, now, future } = state;
              switch (action.type) {
                case "write":
                  return { ...state, now: [...now, action.text] };
                // What about undo and redo?
                default:
                  return state;
              }
            }

            export default function App() {
              const [state, dispatch] = useReducer(reducer, { past: [], now: [], future: [] });
              const [text, setText] = useState("");

              return (
                <div>
                  <input id="text" value={text} onChange={(e) => setText(e.target.value)} />
                  <button id="write" onClick={() => dispatch({ type: "write", text })}>Write</button>
                  <button id="undo" onClick={() => dispatch({ type: "undo" })}>Undo</button>
                  <button id="redo" onClick={() => dispatch({ type: "redo" })}>Redo</button>
                  <p>{state.now.length === 0 ? "nothing" : state.now.join(", ")}</p>
                </div>
              );
            }
            """,
            """
            import { useReducer, useState } from "react";

            function reducer(state, action) {
              const { past, now, future } = state;
              switch (action.type) {
                case "write":
                  return { past: [...past, now], now: [...now, action.text], future: [] };
                case "undo":
                  if (past.length === 0) return state;
                  return { past: past.slice(0, -1), now: past[past.length - 1], future: [now, ...future] };
                case "redo":
                  if (future.length === 0) return state;
                  return { past: [...past, now], now: future[0], future: future.slice(1) };
                default:
                  return state;
              }
            }

            export default function App() {
              const [state, dispatch] = useReducer(reducer, { past: [], now: [], future: [] });
              const [text, setText] = useState("");

              return (
                <div>
                  <input id="text" value={text} onChange={(e) => setText(e.target.value)} />
                  <button id="write" onClick={() => dispatch({ type: "write", text })}>Write</button>
                  <button id="undo" onClick={() => dispatch({ type: "undo" })}>Undo</button>
                  <button id="redo" onClick={() => dispatch({ type: "redo" })}>Redo</button>
                  <p>{state.now.length === 0 ? "nothing" : state.now.join(", ")}</p>
                </div>
              );
            }
            """,
            [
                "Each action moves one list from one place to another. Where does `now` go when you write, and where does it go when you undo?",
                "Undo: the last list in `past` becomes `now`, and the old `now` goes first in `future`. Redo is the same the other way. `past.slice(0, -1)` is everything but the last.",
            ],
            [
                new(
                    "type #text | dive\nclick #write\ntype #text | float\nclick #write\nclick #undo\ntext p\nclick #redo\ntext p",
                    "dive\ndive, float"),
                new(
                    "click #undo\ntext p\nclick #redo\ntext p\ntype #text | swim\nclick #write\nclick #undo\nclick #undo\ntext p\nclick #redo\nclick #redo\ntext p",
                    "nothing\nnothing\nnothing\nswim", Hidden: true),
                new(
                    "type #text | a\nclick #write\ntype #text | b\nclick #write\ntype #text | c\nclick #write\nclick #undo\nclick #undo\ntext p\nclick #redo\ntext p\ntype #text | d\nclick #write\nclick #redo\ntext p\nclick #undo\nclick #undo\ntext p",
                    "a\na, b\na, b, d\na", Hidden: true),
            ]),

        Secret("Under the surface", CodeLanguage.React, "react",
            """
            Six stones lie in the pool, with a picture under each. There are two of every picture. Make the game where you find the pairs.

            - A stone is a `button.stone`. It shows `?` until it is turned. Then it shows its picture, which is the word from `pictures`.
            - You turn two stones at a time. If they are the same, they stay turned. If not, both can be seen until you click the next stone. Then they are turned back, and the new one is turned.
            - Nothing happens when you click a stone that shows its picture.
            - `p#tries` shows `Tries: ` and how many times two stones have been turned.
            - When every pair is found, there is a `p#done` with the text `All found`. Until then it isn't there.
            """,
            """
            import { useState } from "react";

            const pictures = ["fish", "shell", "fish", "frog", "shell", "frog"];

            export default function App() {
              const [turned, setTurned] = useState([]);

              return (
                <div>
                  {pictures.map((picture, i) => (
                    <button className="stone" key={i} onClick={() => setTurned([...turned, i])}>
                      {turned.includes(i) ? picture : "?"}
                    </button>
                  ))}
                  <p id="tries">Tries: 0</p>
                </div>
              );
            }
            """,
            """
            import { useState } from "react";

            const pictures = ["fish", "shell", "fish", "frog", "shell", "frog"];

            export default function App() {
              const [turned, setTurned] = useState([]);
              const [found, setFound] = useState([]);
              const [tries, setTries] = useState(0);

              const showing = (i) => turned.includes(i) || found.includes(pictures[i]);

              function turn(i) {
                if (showing(i)) return;
                if (turned.length !== 1) {
                  setTurned([i]);
                  return;
                }
                setTurned([turned[0], i]);
                setTries(tries + 1);
                if (pictures[turned[0]] === pictures[i]) {
                  setFound([...found, pictures[i]]);
                }
              }

              return (
                <div>
                  {pictures.map((picture, i) => (
                    <button className="stone" key={i} onClick={() => turn(i)}>
                      {showing(i) ? picture : "?"}
                    </button>
                  ))}
                  <p id="tries">Tries: {tries}</p>
                  {found.length * 2 === pictures.length && <p id="done">All found</p>}
                </div>
              );
            }
            """,
            [
                "You need to remember three things: which stones are turned right now, which pictures are found, and how many tries there have been. Whether the game is over can be worked out from those.",
                "A click means one of two things. If one stone is turned, this is the second, and you compare them. If none or two are turned, this is the first of a new try, and the two others are turned back by not being in the list any more.",
            ],
            [
                new(
                    "click .stone:nth-child(1)\nclick .stone:nth-child(2)\ntext .stone:nth-child(1)\ntext .stone:nth-child(2)\ntext #tries\nclick .stone:nth-child(3)\ntext .stone:nth-child(1)\ntext .stone:nth-child(3)",
                    "fish\nshell\nTries: 1\n?\nfish"),
                new(
                    "click .stone:nth-child(1)\nclick .stone:nth-child(1)\ntext #tries\nclick .stone:nth-child(3)\ntext #tries\nclick .stone:nth-child(4)\ntext .stone:nth-child(1)\nclick .stone:nth-child(1)\ntext #tries\nclick .stone:nth-child(5)\ntext #tries\ntext .stone:nth-child(5)\ncount #done",
                    "Tries: 0\nTries: 1\nfish\nTries: 1\nTries: 2\nshell\n0", Hidden: true),
                new(
                    "click .stone:nth-child(1)\nclick .stone:nth-child(3)\nclick .stone:nth-child(2)\nclick .stone:nth-child(5)\ncount #done\nclick .stone:nth-child(6)\nclick .stone:nth-child(4)\ntext #done\ntext #tries\nclick .stone:nth-child(2)\ntext #tries",
                    "0\nAll found\nTries: 3\nTries: 3", Hidden: true),
            ]),
    ];
}
