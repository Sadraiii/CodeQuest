# The look of CodeQuest

CodeQuest has one helper, **Lint**, a tamandua (a small anteater) who eats bugs. Everything else follows from that: an anteater digs, so every region has a tunnel under it, and the lessons are rooms in the tunnel.

The tokens and shared classes are in `src/CodeQuest.Web/wwwroot/app.css`. The reference pages are Home (`Dashboard.razor`) and a lesson (`LessonPlayer.razor`).

## Lint

- Lint is silent while you read or type. Lint shows up at the start of a lesson, after an answer or a run, at a milestone, and when you ask.
- After a wrong answer Lint points at the line to look at (`look: N` in the lesson notes). Lint asks a question or names the place, and never just gives the answer.
- Lint stays out of error messages, settings and anything that deletes progress.
- Poses, all through `Sprite`: `lint` (sits), `lint-point`, `lint-hint`, `lint-cheer`, `lint-think`, `lint-brave` (bosses), `lint-rest` (nothing to do), `lint-head`.
- Moods (`LintMood`): on Home Lint cheers a streak of 3 days or more, holds up a hint when the streak needs today, and dozes after 3 days away. On a code task Lint remarks on a first-go pass, a hard-won pass, or 3 failed tries.
- One Lint on a screen at a time.

## Shapes

- A few big flat shapes. No outlines, gradients or shadows, and at most one darker tone on a figure.
- Boxes have one sharp corner and three round ones: `--leaf`, `--leaf-sm`. The sharp corner is at the top left. Buttons and speech use `--leaf-say`, with the sharp corner at the bottom left.
- Light rooms are lessons you have finished. Dark ones are still to dig. A boss you can't fight yet is a pair of eyes or a silhouette in the dark.
- Lists are rows with a rule between them, not grids of cards.
- Only Home, the map and battles have a big scene. Other pages open with a title, and a small picture at most.

## Buttons

| Class | Looks like | Use |
| --- | --- | --- |
| `btn btn-primary` | Solid ink (cream in the dark theme) | The one main action on the screen |
| `btn btn-ghost` | Outline | Every other button |
| `link` | Underlined text | Going somewhere else |
| `btn btn-claim` | Marigold | Collecting a reward |

A disabled button has a dashed outline, so it can't be mistaken for a quiet one.

## Colour

- Page, text and field colours are tokens with a light and a dark value (`light-dark()`). Never write a colour in a component.
- Marigold (`--yellow`) belongs to Lint, to the place you are in, and to rewards. Red (`--red`) is for hearts, errors and deleting.
- `data-region="python"` on an element gives everything inside it that region's `--accent`, `--sky`, `--sky-ink`, `--soil` and the rest. Text on a sky uses `--sky-ink`, text on soil is cream.

## Type

Gabarito for headings, numbers and buttons. Hanken Grotesk for reading. IBM Plex Mono for code only. Sentence case everywhere.

## Phones

- Up to 820px wide there is a bar at the bottom with five places. Pages that belong together have tabs at the top (`SectionTabs.razor`).
- Everything you tap is at least 44px high. Inputs have at least 16px text, or iPhones zoom in.
- Nothing may depend on hovering, and no page may scroll sideways at 375px.
- `env(safe-area-inset-*)` keeps things clear of the notch and the home bar.
- What a tap brings up (output, an answer, the next button) must not end up behind the bottom bar: call `player.reveal(element)` after rendering.
- The hero's pages are a list on the character page (`.hero-pages`), and each of them has a way back to it. `wide-only` and `phone-only` pick between that and the tabs. The language switch is only in Settings, once there is a hero.
- Spending gold or gems takes two taps: Buy, then Pay.
- The Home Screen icons in `wwwroot/icons` are `favicon.svg` at 70% on `#f5c433`, like the iPhone app's icon.

## Words

- Say what happens, with the number. One or two short sentences, to "you".
- Jokes come from real code, never from prophecies, whispers or legends.
- Hints, errors and settings are plain.

## Drawings

All of them are drawn by the scripts in `tools/art` and written to `Components/Shared/ArtSheet.razor` and `wwwroot/favicon.svg`:

```
python3 tools/art/build.py
```

`shapes.py` has the tools, and there is one file each for Lint, the heroes, their wardrobe, the bosses, the lands, the people in them (`folk.py`), what you find there (`things.py`), the secret room (`rooms.py`) and the small things. Change the script, never the sheet. Show a drawing with `Sprite`, or `Landscape` for a region.

## The bigger world

- `Burrow.razor` on the map page draws every region in the track list as a room, with the places worked out in `BurrowLayout.cs`. A new region shows up by itself. Give it a case in `BurrowLayout.View` if the standard crop of its landscape doesn't suit it.
- What a region has besides lessons and a boss is in `WorldMap.Regions.cs`: a character (`folk-<slug>`), three side quests, six finds (`thing-<name>`), a secret room and a second boss (`fig-<slug>-2`). It is optional: a region that isn't listed has none of it, and nothing looks missing.
- In a theory region the side quests are its only code tasks. They are small Python puzzles about the ideas and never pretend to be the real tools, and its secret room opens after two of them.
- The second line of `Scrap` has room for three characters before the cursor.
- Nothing about it is stored. `WorldService` works it out from dated progress, so a find can't be lost or paid twice.
- The code tasks are in `Content/World/WorldTasks.<Region>.cs`, and their Danish in `TaskTranslations.World<Region>.cs`.
- A second boss is an ordinary row in `GameContentSeed.CreateBosses`. `BossView.IsDeep` tells them apart: certificates, region quests and region achievements always mean the first one.
- The map shows that something is behind a wall, never how to get in.

## Moving pictures in lessons

A step can have a scene: the code on one side, and a stage where each line does something you can see. It comes before the quick check, so you watch first and answer after.

- One per lesson, on the step where movement explains more than words. Not every lesson needs one.
- The learner runs the lines. Nothing plays by itself, and a second tap hurries the current line along.
- Lint stands to the left and is the only Lint on the screen. Things are the same flat shapes everywhere: boxes hold values, cards are values, gates are conditions, and the dark sign is the output.
- One or two short sentences per line, and never the answer to the quick check.
- With reduced motion each line jumps straight to its end picture.
- Scenes are text files in `src/CodeQuest.Infrastructure/Content/Scenes`, with the format in its README. `wwwroot/js/scenes.js` draws them.

## Dressing a hero

`wardrobe.py` has the four heroes in parts. A dressed hero is an `<svg viewBox="0 0 120 170">` with these `<use>` layers, in this order. `c` is `mage`, `knight`, `smith` (Web Weaver) or `ranger`:

1. `c-base`
2. `c-hair-{hair}-back`
3. `c-clothes-{clothes}`
4. `c-armour-{armour}`, if any
5. `c-hair-{hair}`
6. `c-clothes-{clothes}-front`

| Class | Hair | Clothes | Cloth | Skin today |
| --- | --- | --- | --- | --- |
| mage | hat, curls, braid | robe, cloak, coat | violet, moss, brick, night | a |
| knight | helmet, crop, knot | plate, surcoat, quilt | royal, moss, brick, violet | b |
| smith | bun, moustache, wrap | apron, overalls, jacket | ember, moss, night, violet | c |
| ranger | hood, cap, locs | cape, poncho, jacket | teal, brick, night, violet | b |

- The first one in each column is the hero without any changes. Armour is `covers` or `scales` for every class. Everything goes with everything.
- Colours come from `data-cloth` and `data-skin` (`a` to `d`) on the `<svg>` or around it. Skin is a choice, never a reward.
- A few hair and clothes choices have no back or front layer, so that symbol is missing. A `<use>` without a target draws nothing.
- Lint wears `lint-…-lamp` and `lint-…-scarf`, laid over the pose of the same name in the same box. `lint-head` has no scarf. The lamp sticks out of the box, so its `<svg>` needs `overflow: visible`.
- The seasonal looks work the same way: `-bobble` (winter), `-flower` (spring) and `-sunhat` (summer) for every pose, and `-leaves` (autumn) for every pose but `lint-head`. The three on the head stick out of the box too.

## Code built from pieces

An early code task can have `Pieces`: the program with gaps, plus a few pieces that are common mistakes. Leave `for`, `if` and other structure in place, and make gaps of what the lesson teaches. Three to six gaps and one or two leftovers are enough. The program is run against the task's tests like any other, and "Type it" is always there.

## The player on a phone

Up to 820px, a page with `.player` (a lesson, a forge challenge) has the whole screen: no top or bottom bar, a slim marigold bar with a close button and the steps, and a `.dock` at the bottom with the one main button. Write the dock beside the wide layout's own buttons; CSS shows one or the other. A code task shows one part at a time (`data-part`): the task, the code or Lint. The dock is sticky, not fixed, because `.shell` is a size container. Each lesson step has its own address (`?step=2`), so the back swipe goes one step back.

A boss battle is a player too, but only while the fight is on (`InFight`), and its verdict is what sticks to the bottom. Leaving after the first answer asks first, on every screen: a `NavigationLock` opens the `.ask-leave` dialog, so the cross, the menu and the back swipe all do the same.
