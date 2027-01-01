A scene is a moving picture of what a lesson step teaches: `<track>/<lesson>.scene`, one per lesson. The learner runs
the code a line at a time, and things move in a lit room. It comes before the step's quick check, so **it must not
show the answer to it**. Only make one where movement explains something that words don't.

```text
step 1                      which step of the lesson it belongs to
code                        the lines shown, up to "end" (use "words" when the steps are not code)
hero = {"name": "Ada"}
end

box name 290 "name"         what can appear: a kind, an id, numbers, a text
card ada "Ada"

start                       what is there from the beginning
  show name
line 1                      one press of the button. "line 2-3" lights two lines. A line may come back later
en What to say, in English. `Backticks` mark code.
da Det samme på dansk.
  drop ada name             a move
  & show other              "&" means together with the move before it
```

The stage is 720 wide and 480 high. Lint stands on the left up to x = 180, the floor is at y = 428, and the room's
round roof takes the upper corners. Positions are the middle of a thing, except where it says otherwise.
`English || Dansk` is a text in both languages. `\n` starts a new line. `//` starts a comment.

| Kind | Numbers | What it is |
|---|---|---|
| `box` | x, width | An open box with a label. It stands on the floor. |
| `card` | | A white card with a value. |
| `tag`, `chip` | | A name on a dark label, or something round and yellow. |
| `sign`, `zone` | left, top, width, height | A dark board (fill it with `text` or `print`), and an area with a heading. |
| `gate` | x | A door that can open. |
| `dot`, `bar` | x, y (and height for a bar, whose x is its left end) | For charts. A dot can hold a letter. |
| `thread`, `curve` | x1, y1, x2, y2, or many points | Threads between things. |

| Move | Does |
|---|---|
| `show a b`, `show a 300 200`, `hide a b` | Things are hidden until they are shown. |
| `move a 300 200`, `move a 300 200 0.8` | Glides there (and changes size). |
| `drop a b`, `lift a` | Puts a card in a box, or takes it out again. |
| `text a new`, `print a more` | New text, or one more line on a sign. |
| `good`, `bad`, `quiet`, `plain`, `one`, `two` | Colours. `one` and `two` are two groups in a chart. |
| `open`, `shut`, `shake`, `nod` | For gates, for "no", and for "me". |
| `grow a 200`, `bend a x1 y1 x2 y2` | A bar's length, and a line's new ends. |
| `wait 400`, `lint cheer` | A pause, and Lint's pose (point, hint, cheer, think, brave, rest, lint). |

Check every scene by running its code. Learners believe what they see.
