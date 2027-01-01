<div align="center">

<img src="src/CodeQuest.Web/wwwroot/favicon.svg" width="72" alt="CodeQuest logo" />

# CodeQuest

**A gamified programming academy that runs on your own machine.**
Pick a hero class, journey through fourteen regions, clear lesson trials, forge real Python, C# and web programs, defeat bosses and collect loot, all while learning Python, C#, Blazor, REST APIs, cybersecurity, machine learning, algorithms, software architecture, SQL, networking, JavaScript, TypeScript, HTML, CSS and React for real, plus the theory of Git, Docker and cloud.

![.NET 10 LTS](https://img.shields.io/badge/.NET-10%20LTS-512BD4?logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Web%20App-7c3aed)
![SQLite](https://img.shields.io/badge/SQLite-EF%20Core%2010-003B57?logo=sqlite&logoColor=white)
![Tests](https://img.shields.io/badge/tests-303%20passing-34d399)
![Status](https://img.shields.io/badge/phase-5%20in%20progress-d9a74a)

<img src="docs/images/dashboard.webp" alt="The CodeQuest dashboard: Lint the anteater sits in a lit tunnel under a forest, with a hydra at the far end, above today's quests and all paths" width="100%" />

</div>

---

## Why CodeQuest?

Think Duolingo meets an RPG, with a personal tutor and a real code editor. Short explanations, hands-on exercises, hints before answers, and difficulty that adapts to you. The game layer is there to keep you coming back, and it only ever rewards real learning: you earn XP by answering correctly, bosses quiz you on what you've studied, and nothing can be bought that makes you stronger.

| | |
|---|---|
| 🎯 **Learn by doing** | Short, step-by-step lessons with real code and a quick check on every step |
| 🔁 **Spaced review** | Cleared lessons become flashcards that come back just before you'd forget them |
| 🧙 **Hero classes** | Code Mage, Sharp Knight, Web Weaver or API Ranger, each with a home region and +10% XP there |
| 🗺️ **Fourteen regions** | Serpent Woods (Python), Sharp Citadel (C#), Ember Forge (Blazor), Gateway Plains (REST APIs), Lantern Keep (Cybersecurity), Oracle Observatory (machine learning), Clockwork Labyrinth (algorithms and data structures, in Python with a C# version of every task), Keystone Halls (software architecture), Ledger Vaults (SQL, in SQLite's dialect), Signal Isles (networking, simulated in Python), Cloud Harbour (Git, Docker and cloud, theory: no code tasks in the lessons), Sparkwire Bazaar (JavaScript and TypeScript), Loomlight Gardens (HTML and CSS), Mirrorpool Springs (React), each with a tunnel of lessons under it. The first four have a harder second map (22 advanced lessons) |
| 🎨 **Its own look** | Lint the anteater helps you find bugs, and every region has a tunnel of lessons under it. Light and dark theme |
| 🇩🇰 **English and Danish** | Menus, lessons, quests, code tasks and hints in both languages |
| ⚔️ **Trials and bosses** | Every lesson ends in a trial; every region has a boss that quizzes you on what you cleared |
| 💰 **XP, gold and loot** | Level up from *Novice* to *Grandmaster*, spend gold on titles and frames, win boss-only loot |
| 📜 **Quests and achievements** | Daily, weekly, monthly, main, boss and side quests with story text, plus 26 achievements, four of them hidden |
| 🔥 **Streaks** | Small daily goals that build a habit |
| 💻 **Real code** | A Monaco editor in the browser, with Python and C# running in a separate, time- and memory-limited process |
| 🔨 **Forge challenges** | Write a program that passes the tests: hidden tests, hints first, the solution only after a couple of tries |
| 🏠 **Local first** | Everything runs on `localhost` with a single SQLite file |

## Screenshots

<table>
  <tr>
    <td width="50%"><img src="docs/images/dashboard-danish-dark.webp" alt="The dashboard in Danish with the dark theme" /><p align="center"><b>Danish and dark</b>: switch language in the top bar and theme in Settings</p></td>
    <td width="50%"><img src="docs/images/hero-creation.webp" alt="Lint introduces the app above four heroes to choose from, with a name field below" /><p align="center"><b>Create your hero</b>: name and class on first launch</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/learn.webp" alt="The Learn page with the next lesson highlighted by Lint" /><p align="center"><b>Learn</b>: search every lesson, or open a region to see its road</p></td>
    <td width="50%"><img src="docs/images/skill-trees.webp" alt="A tunnel under the Serpent Woods with a room for each lesson and the hydra at its end" /><p align="center"><b>Map</b>: one region open at a time, its road ending at the boss</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/lesson.webp" alt="A lesson step with the explanation on the left, and Lint pointing at a line of code on the right" /><p align="center"><b>Lessons</b>: short steps, each with real code and a quick check</p></td>
    <td width="50%"><img src="docs/images/challenge.webp" alt="A code task with the brief, examples and Lint's question on the left, and the editor and failing test on the right" /><p align="center"><b>Code tasks and Lint</b>: a question about your own mistake first, hints after, the solution last</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/trial-cleared.webp" alt="A cleared trial with XP, gold and an achievement" /><p align="center"><b>Trials</b>: XP, gold, and a new review card</p></td>
    <td width="50%"><img src="docs/images/playground.webp" alt="The playground with Python code and its output" /><p align="center"><b>Forge</b>: run real Python and C#</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/bosses.webp" alt="The Null Reference Wraith in its den under the Sharp Citadel" /><p align="center"><b>Bosses</b>: one guardian per region</p></td>
    <td width="50%"><img src="docs/images/battle.webp" alt="A battle: the mage faces the wraith above a question with four answers" /><p align="center"><b>Battle</b>: the boss's health against your three hearts</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/review-answered.webp" alt="A review card answered correctly beside the deck" /><p align="center"><b>Review</b>: lessons come back just before you forget them</p></td>
    <td width="50%"><img src="docs/images/quests.webp" alt="The quest page with daily and side quests as checklists" /><p align="center"><b>Quests</b>: daily, side, main and boss quests</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/league.webp" alt="Your hero racing last week's you past signs for each league" /><p align="center"><b>Weekly league</b>: race your own past weeks</p></td>
    <td width="50%"><img src="docs/images/character.webp" alt="The character page with the hero in the home region, attributes and equipment" /><p align="center"><b>Character</b>: class, attributes, title and frame</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/armory.webp" alt="The Armory with titles and frames standing on shelves" /><p align="center"><b>Armory</b>: titles and frames that change your look, not your strength</p></td>
    <td width="50%"><img src="docs/images/achievements.webp" alt="Achievements as medals on ribbons, with the rest listed below" /><p align="center"><b>Achievements</b>: earned and still to earn</p></td>
  </tr>
  <tr>
    <td colspan="2"><img src="docs/images/certificate.webp" alt="A Python certificate with Lint and the Serpent Woods" /><p align="center"><b>Certificates</b>: one per region, ready to print</p></td>
  </tr>
</table>

<p align="center">
  <img src="docs/images/mobile-dashboard.webp" alt="Dashboard on a phone" width="260" />
  &nbsp;&nbsp;
  <img src="docs/images/mobile-quests.webp" alt="The quest log on a phone" width="260" />
  &nbsp;&nbsp;
  <img src="docs/images/mobile-lesson.webp" alt="A lesson step on a phone" width="260" />
  <br /><sub>Responsive down to phone size: the tabs scroll sideways.</sub>
</p>

> The screenshots use the optional **demo progress** (see [Configuration](#configuration)). A real profile starts at level 1 with 0 XP.

## Quick start

**You need:** the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.100 or later). For running Python in the playground, also install [Python 3](https://www.python.org/downloads/) and make sure `python3` (or `python` / `py` on Windows) is on your `PATH`. Everything else works without it, and C# needs nothing extra.

The first build downloads the [Monaco editor](https://microsoft.github.io/monaco-editor/) (0.57.0) from the npm registry, checks its SHA-512 hash and keeps it in `src/CodeQuest.Web/.monaco` (git-ignored). Offline? Build with `-p:SkipMonaco=true` and the playground falls back to a plain text box.

```bash
git clone https://github.com/Sadraiii/CodeQuest.git
cd CodeQuest
dotnet run --project src/CodeQuest.Web
```

Open **http://localhost:5275**. The SQLite database is created and seeded automatically on first run at `src/CodeQuest.Web/App_Data/codequest.db`.

Before an update changes an existing database, CodeQuest copies it to a `backups` folder beside it (the five newest versions are kept). To go back to a copy, stop the app, replace `codequest.db` with it, and delete `codequest.db-wal` and `codequest.db-shm`. An older copy is upgraded again the next time a newer version starts.

To keep your own copy, or to carry on with your progress on another device, use **Backup file** in Settings. It saves everything to one JSON file: progress, answers and code, unfinished and saved code, language and theme. Opening a file shows what is in it first and then replaces the progress on that device; what was there is kept in the `backups` folder, and Settings can go back to it.

Want to see a populated dashboard straight away?

```bash
dotnet run --project src/CodeQuest.Web -- --CodeQuest:DemoProgress=true --CodeQuest:LearnerName=Ada --ConnectionStrings:CodeQuest="Data Source=App_Data/demo.db"
```

Run the tests:

```bash
dotnet test
```

## How the game works

- **Your hero.** On first launch you pick a name and one of four classes. Your class sets your home region (+10% XP there) and your emblem. You can rename or change class later in Settings.
- **Lessons.** Each lesson is a few short steps: an explanation, a real code example, and a quick check. A wrong answer gets a hint; after two misses you see the answer. Quick checks earn nothing, so there's no pressure, but you can't skip them. Your place is saved, so you can stop mid-lesson.
- **Code tasks.** After the notes, every lesson asks you to write a small program in a split view: the task on the left, the editor on the right. **Run** tries it on the first example; **Submit** checks it against every test, including hidden ones. Pass them all to unlock the trial. Stuck? **Ask Lint** (below).
- **Lesson trials.** Each lesson ends with a trial question. A wrong answer shows a hint instead of the answer. After two misses the answer is revealed, and you earn half XP so you still finish the lesson. Getting it right first try earns a +5 gold bonus. Lessons unlock in order, and replays are for practice only.
- **Bosses.** Each region's boss wakes up once you've cleared 4 of its lessons. The boss has 4 HP and you have 3 hearts, and every question comes from lessons you've already cleared. The server re-checks every answer. The first win pays 200 XP, 100 gold and a unique Epic title. Rematches pay a quarter, once per boss per day.
- **Lint.** Lint is a tamandua, an anteater, who eats bugs. Every code task and forge challenge has a help ladder. First Lint reads your last attempt and asks a question that points at the problem: the line that differs, what an error means, or which input might break your code. Then come the task's written hints, one at a time, and the solution last. Asking is always free.
- **Gems and chests.** Gems are the rare currency. You earn 1 for each code task or forge challenge you pass without revealing the solution, 3 for a boss's first defeat, and 2 (plus 30 gold) from each chapter chest. Every region is split into chapters of three lessons, and clearing a chapter unlocks its chest on the dashboard. Spend gems on a **streak freeze** (3 gems, hold up to 2; each covers one missed day automatically) or to **peek at a solution early** (1 gem, and the task then pays no XP).
- **Gold and loot.** Gold comes from trials, bosses and quests. The Armory sells 12 titles and frames from Common to Legendary. They're cosmetic only, so nothing you buy makes learning easier.
- **Spaced review.** Every cleared lesson becomes a card on the **Review** page. Get it right and it moves up a box (back in 1, 3, 7, 14, then 30 days); miss it and it's back tomorrow. Only the first answer to a due card counts, and a right one earns +3 XP.
- **Extra practice.** Any time on the **Review** page: up to 10 questions from the lessons you have cleared, or only the ones you missed. It earns no XP and moves no card. The lesson's notes open under each question once you have answered.
- **What you know.** Under the review cards: mastery per region and lesson from your own answers, the lessons to work on, your recent mistakes with the right answers, and after four weeks how much you remember. Time away marks a lesson as due but never lowers it. Nothing leaves your device.
- **Spacing that follows you.** After ten reviews, cards come back a little later if you remember nearly everything and a little sooner if many slip.
- **Find your level.** An optional check of up to 10 questions per region that opens the lessons up to a suggested start. It pays no XP and marks nothing as finished.
- **Coding playground.** The scratchpad runs any Python or C# you write, with an input box for `input()` / `Console.ReadLine()`. Errors are underlined on the right line, and `Ctrl + Enter` runs.
- **Forge challenges.** 8 challenges (4 Python, 4 C#) plus 6 bug hunts where your program must print the right output for every test, including hidden ones. Hints are free. The solution unlocks after 2 failed tries, but revealing it means the challenge pays no XP. A first clear pays XP (with your class bonus) and gold, once. Clear 3 for the *Apprentice smith* side quest.
- **Bug hunts.** Six forge challenges (3 Python, 3 C#) start from a finished program with one bug: an off-by-one, a missing `range` step, a tie broken the wrong way, an `if` chain in the wrong order. Read it, find it, fix it.
- **Weekly league.** This week's XP sets your tier (Bronze 0, Silver 150, Gold 400, Sapphire 800, Diamond 1,500), and the standings race you against ghosts of yourself: last week, your best week and your 4-week average. It resets every Monday.
- **Certificates.** Clear every lesson in a region and defeat its boss to earn its certificate, with your name, the date and your stats. Print it or save it as a PDF.
- **Quests and achievements.** 15 story quests (daily, main, boss and side) and 12 achievements. Daily quests reset at local midnight. Every XP and gold change is written to a reward ledger.

## What's new: league, bug hunts and certificates

- **Weekly league** (new **League** tab): your tier for the week, the XP to the next one, days left, standings against your past weeks, and an 8-week chart with the tier lines. CodeQuest is a one-person app, so the rivals are you: last week, your best week and your recent average. Ties go to you.
- **Bug hunts**: six new forge challenges listed under their own heading. The starter is a complete program with one realistic bug, and the tests (as always) check that the starter fails and the fix passes.
- **Certificates** (Hero → **Certificates**): one per region, earned by clearing all its lessons and beating its boss. Each shows your name, the date you earned it, lessons, code tasks, the boss and XP, and has a clean print style.
- Every README screenshot is refreshed for the new top bar (gems) and features.

## What's new: Lint

boot.dev's tutor answers questions with questions. CodeQuest's Lint does the same, without an AI service: it reads your own results.

- **Look closer**: press *What went wrong?* and Lint names what it sees in your last Submit, as a question. For example: "In test 1, line 2 should be `ada grace linus`, but yours is `ada linus ada grace`. Which part of your code makes that line?"
- It recognises printing nothing, extra or missing lines, wrong order, capitals and spacing, compile errors (by C# error code), timeouts, and common runtime errors in Python (`TypeError` from `input()` text, `IndexError`, `EOFError`…) and C# (`FormatException`, `NullReferenceException`…). If only a hidden test fails, it asks about edge cases and never reveals the hidden input.
- **Hints**: the task's written hints, one per press. **Solution**: after two tries, or early for a gem.
- The ladder at the top of the panel shows how much help you've used. It answers once per attempt, so you change something before asking again.
- It's all in `CodeQuest.Core/Coding/Lint.cs`, a pure function with its own tests. An optional AI tutor (with your own API key) could plug in later; nothing here sends your code anywhere.

## What's new: gems and chapter chests

- **Gems** sit next to gold in the top bar. They come only from real work: passing a code task or forge challenge without revealing its solution (+1), beating a boss for the first time (+3) and opening chapter chests (+2).
- **Chapter chests**: every region is split into chapters of three lessons (18 chests in all). Clear a chapter and its chest appears, bobbing, on the dashboard. Each opens once, for 30 gold and 2 gems.
- **Streak freezes** (Armory → Supplies, 3 gems, hold up to 2): miss a day and a freeze is used automatically the next time you practise, so the streak carries on. The flame in the top bar stays lit while your freezes still cover the gap.
- **Peek early** (1 gem): see a task's solution before your two tries are up. As with any revealed solution, the task then pays no XP.
- Every gem gained or spent is written to the reward ledger, and resetting progress clears gems, freezes and opened chests.

## What's new: code in every lesson

Reading about loops isn't the same as writing one, so every one of the 36 lessons now ends with a **code task** before its trial.

- **Split view**: the task, examples, hints and solution on the left; the editor, console and test results on the right.
- **Run and Submit**: Run shows what your program prints for the first example. Submit runs every test (Ctrl + Enter does the same) and shows expected against actual output for the ones that fail.
- **One task per lesson**: 12 in Python, 24 in C#. Blazor and REST API tasks model the idea in a console program (a component's render output, a router, a JWT check, a paged response), because the sandbox runs programs, not web apps.
- **Pass to continue**: the trial unlocks once every test passes. Lessons you cleared before this change stay open, and if this machine can't run code you can skip the task.
- **Paid once**: a first clear pays XP (with your class bonus) and gold, and counts toward *Apprentice smith*. Revealing the solution (after 2 tries) means no XP.
- **Checked**: a test runs every solution and every starter in the sandbox; each solution must pass and each starter must fail.

The forge's challenge page now uses the same component, with the same Run and Submit buttons.

## What's new: the full curriculum

Every one of the 36 lessons now has notes: **109 short steps, each ending in a quick check**, across all four regions.

| Region | Lessons | Covers |
|---|---|---|
| Serpent Woods (Python) | 12 | decisions, loops, functions, lists and tuples, dictionaries and sets, comprehensions, exceptions, classes and dataclasses, pytest |
| Sharp Citadel (C#) | 10 | methods, classes and records, collections, LINQ, generics, async/await, dependency injection |
| Ember Forge (Blazor) | 7 | forms and validation, services and lifetimes, render modes and prerendering, JavaScript interop |
| Gateway Plains (REST APIs) | 7 | DTOs and validation, OpenAPI, JWT authentication, pagination and versioning |

- **Checked, not invented.** Every Python example was run with Python 3, and every self-contained C# and ASP.NET Core example was compiled against .NET 10. Facts follow docs.python.org and learn.microsoft.com, including .NET 10 features such as minimal API validation (`AddValidation`), OpenAPI 3.1 documents and Blazor's `[PersistentState]`.
- **Quick checks can show code.** Put a fenced code block under the `?>` line (see `Content/Lessons/README.md`).
- **No overlap with trials.** Quick checks practise the idea; the trial at the end asks something different.

## What's new: Lint, and tunnels under every region

The app has a new look on every screen, with one helper all the way through: Lint, a tamandua (a small anteater) who eats bugs. The rules are in [docs/design.md](docs/design.md).

- **Lint points at the line.** After a wrong answer about code, Lint shows you which line to look at. Otherwise Lint keeps quiet until you ask.
- **Lessons are rooms in a tunnel.** The ones you have finished are lit. The boss waits in the dark at the end.
- **Made for a phone.** A bar at the bottom holds the five main places, and every screen fits an iPhone upright or on its side.
- **Lists instead of cards**, one main button per screen, and shorter texts.
- **Light and dark themes**, following your device or picked in Settings.
- **Danish as well as English.** Switch with EN and DA in the top bar. All 36 lessons, the questions, code tasks, quests and Lint's hints are translated. Code and its output stay in English.
- **Type**: [Gabarito](https://fonts.google.com/specimen/Gabarito) for headings, [Hanken Grotesk](https://fonts.google.com/specimen/Hanken+Grotesk) for text and [IBM Plex Mono](https://github.com/IBM/plex) for code, all bundled.
- **The drawings are code**: the scripts in `tools/art` write them as SVG symbols to `Components/Shared/ArtSheet.razor`, so they stay sharp at any size and change colour with the theme.
- The game's rules and your saved progress are unchanged.

## What's in Phase 4

- **Coding Playground** at `/playground`: a Monaco editor with Python and C# tabs (each keeps its own code), a stdin box, Run / Reset, a console with output, errors and run time, and drafts saved in your browser.
- **A sandboxed code runner** in the new `CodeQuest.Sandbox` project. Every run gets its own process in a throwaway temp folder, with a stripped environment, a wall-clock timeout that kills the whole process tree, a CPU limit, a memory limit, an output cap and a limit on concurrent runs. Python runs in isolated mode (`python -I`). C# is compiled with Roslyn and the compiled program runs in a separate `dotnet` process.
- **Errors where they happen**: compile errors, Python tracebacks and C# exceptions are mapped back to a line and column, underlined in the editor, and clickable in the console.
- **8 forge challenges** at `/playground/<challenge>`, with examples, hidden tests, hints one at a time, a gated solution, and a per-test expected-versus-actual diff. Progress and rewards are stored per hero, and a new side quest counts clears.
- **New API endpoint**: read-only `GET /api/challenges`. There is deliberately **no** endpoint that runs code (see the design decisions).
- **161 automated tests** (up from 130), including real Python and C# runs that check the timeout, memory and output limits, and that every challenge's solution passes and every starter fails.

## What's in Phase 3

- **Lesson player** at `/learn/<region>/<lesson>`: steps with explanations, code examples and tables, a quick check per step with a hint before the answer, a step list to move around, and saved progress. The trial follows the last step.
- **Lesson notes as Markdown**, shipped inside the app (`src/CodeQuest.Infrastructure/Content/Lessons`), rendered with [Markdig](https://github.com/xoofx/markdig) with raw HTML switched off. The format is documented in that folder's README, and tests check every file.
- **Notes for the first 3 lessons of every region** (12 lessons, 36 quick checks), checked against docs.python.org and learn.microsoft.com. The rest followed in Phase 5.
- **Spaced review** in the new **Training Grounds** (`/review`), a "Review 3 cards" daily quest, and a reminder on the dashboard when cards are due.
- **Upgrades a Phase 2 database** in place: existing cleared lessons get review cards, and the new daily quest is added.
- **New API endpoints**: `/api/lessons/{track}/{lesson}` and `/api/review`.
- **130 automated tests** (up from 97).

## What's in Phase 2

- **RPG systems**: hero classes, regions with lore, lesson trials with a 36-question bank, 4 boss battles, gold, cosmetic loot, an Armory, 12 achievements, 13 story quests and a reward ledger.
- **New pages**: hero creation, lesson trial, Boss Battles, battle, Character sheet and Armory. Dashboard, Learn, Skill Trees, Quests, Achievements and Settings were rebuilt around the hero.
- **Toasts** for XP, gold, level-ups, streaks, achievements and loot.
- **Game rules live in `CodeQuest.Core/Game`** as plain, unit-tested classes (`RewardRules`, `BattleRules`, `AchievementEvaluator`, `QuestEvaluator`, `HeroClasses`), separate from the EF Core services.
- **Upgrades a Phase 1 database** in place: the migration adds the new tables, the seeder backfills regions and content, and earlier XP carries over into the ledger.
- **New API endpoints**: `/api/hero`, `/api/bosses`, `/api/achievements`, `/api/armory`.
- **97 automated tests** at the time (up from 47).

## What's in Phase 1

- **Blazor Web App** (.NET 10, Interactive Server render mode) with a custom dark, game-like design system: color tokens, cards, chips, progress bars and rings, glow and motion that respects `prefers-reduced-motion`. No CSS framework.
- **Main navigation** for every area of the app: Dashboard, Learn, Skill Trees, Quests, Coding Playground, Projects, Achievements, Profile and Settings. Areas planned for later phases show what's coming and when.
- **Dashboard**: level and XP bar, streak, daily quests, current path, recommended next lesson, skill tree progress and recent lessons. All of it comes from the database.
- **SQLite + EF Core 10** with migrations, applied on startup. Seeding uses EF Core's `UseSeeding`/`UseAsyncSeeding` hooks with a starter curriculum of 4 tracks and 36 lessons.
- **JSON API**: `GET /api/dashboard`, `/api/tracks`, `/api/quests`, a `/health` check, and an OpenAPI document at `/openapi/v1.json` in Development.
- **Automated tests** covering the level curve, streak rules, dashboard and track services against a real migrated SQLite database, every page and API endpoint through `WebApplicationFactory`, and components with bUnit.

## Architecture

```
CodeQuest.slnx
├── src/
│   ├── CodeQuest.Core            Domain: entities, level/streak rules, service contracts (no dependencies)
│   ├── CodeQuest.Infrastructure  EF Core + SQLite: DbContext, migrations, seeding, services, lesson notes and challenges (Content/)
│   ├── CodeQuest.Sandbox         Code runner: Roslyn compile, out-of-process Python and .NET runs with limits
│   └── CodeQuest.Web             Blazor Web App + minimal API endpoints; the only thing you run
└── tests/
    └── CodeQuest.Tests           xUnit v3 + bUnit + WebApplicationFactory
```

```mermaid
flowchart LR
    Browser -->|SignalR circuit| Pages[Blazor pages]
    Browser -->|HTTP JSON| Api["/api endpoints"]
    Pages --> Services[Dashboard / Track / Game / Hero / Learning services]
    Api --> Services
    Services --> Db[(SQLite via EF Core)]
    Services --> Rules[Game rules: rewards, battles, quests, achievements, review]
    Services --> Notes[Lesson notes: embedded Markdown]
    Pages --> Runner[CodeQuest.Sandbox runner]
    Services --> Runner
    Runner -->|own process, time/CPU/memory/output limits| Proc[python3 / dotnet]
```

Design decisions:

- **.NET 10 LTS, not .NET 11.** .NET 11 shipped in November 2026 as a standard-term release. .NET 10 is the current long-term support release, and every package used here supports it. Moving up later is a small change.
- **The look is a set of tokens.** Colours live in CSS variables at the top of `app.css`, each with a light and a dark value, and `data-region` swaps in the colours of a region. See [docs/design.md](docs/design.md).
- **Interactive Server render mode.** The app runs locally, so a server circuit is simple and fast. It also suits the Monaco editor and code runner that come next.
- **`IDbContextFactory`** instead of a scoped `DbContext`, as Microsoft recommends for Blazor Server, because components live longer than a request.
- **Daily quest progress is derived** from today's activity, and claims are stored per day, so daily quests reset without a background job.
- **Boss answers are graded on the server.** The battle page sends your answers, and `BattleRules.Replay` replays the fight from scratch, so the UI can't hand out a win.
- **Loot is cosmetic.** Rewards should motivate, not shortcut learning.
- **Lesson notes are files, not database rows.** Curriculum is content you review in a pull request; the database only holds the learner's progress. Adding or fixing a lesson needs no migration.
- **Leitner boxes for review.** Simple, predictable and easy to explain, and the intervals live in one place (`ReviewRules`) if they need tuning.
- **Learner code never runs in the web process.** C# is *compiled* in-process with Roslyn (compiling doesn't run anything), and the result runs in its own `dotnet` process. Python runs in its own interpreter process. Both get a temp folder, a stripped environment and hard limits.
- **No HTTP endpoint runs code.** Code only runs from the Blazor circuit. A `POST /api/run` would let any web page you visit make your browser run code on your machine, so it isn't there.
- **A process sandbox, not a container.** It stops runaway loops, memory blow-ups and output floods, which is what a learner's code actually does. It is **not** a security boundary against hostile code: programs run as your user and can reach the network. That's fine for code you write yourself on `localhost`, but don't expose the playground to other people. A container-based runner would be the next step for that.
- **Limits differ by OS.** On Linux the runner uses `prlimit` (CPU time for both languages, address space and file size for Python) when it's available. Everywhere, it polls memory use and enforces the timeout and output cap itself. .NET gets a GC heap limit instead of an address-space limit, because the runtime reserves a lot of virtual memory up front.

## Configuration

Settings live in `src/CodeQuest.Web/appsettings.json`. Any of them can be overridden with environment variables (for example `CodeQuest__DemoProgress=true`) or command-line arguments.

| Setting | Default | What it does |
|---|---|---|
| `ConnectionStrings:CodeQuest` | `Data Source=App_Data/codequest.db` | SQLite file. Relative paths resolve against the web project folder |
| `CodeQuest:LearnerName` | `Adventurer` | Suggested hero name on the creation screen |
| `CodeQuest:DemoProgress` | `false` | Seeds a sample hero (Code Mage, 13 lessons, one boss beaten) into a **new** database |
| `Sandbox:TimeoutSeconds` | `5` | Wall-clock limit for one run |
| `Sandbox:CompileTimeoutSeconds` | `20` | Wall-clock limit for compiling C# |
| `Sandbox:MemoryLimitMb` | `256` | Memory limit for one run |
| `Sandbox:MaxOutputChars` | `20000` | Output beyond this stops the program |
| `Sandbox:MaxCodeChars` | `20000` | Longest program the runner accepts |
| `Sandbox:MaxConcurrentRuns` | `2` | Runs that can happen at once; the rest wait |
| `Sandbox:PythonPath` | *(auto)* | Python interpreter to use; by default `python3`, `python` or `py` from `PATH` |
| `Sandbox:DotnetPath` | *(auto)* | `dotnet` host to use; by default the one running the app |
| `AllowedHosts` | `localhost;127.0.0.1;[::1]` | Names the app answers to. Other names get *400 Bad Request* |

### Opening it from your phone

The app only answers to the computer it runs on. To reach it over your home network, listen on the network and add your computer's address (here `192.168.1.20`) to the allowed names:

```bash
dotnet run --project src/CodeQuest.Web -- --urls "http://0.0.0.0:5275" --AllowedHosts "localhost;192.168.1.20"
```

Then open `http://192.168.1.20:5275` on the phone. There are no accounts, and anyone who can open the app can run programs on your computer, so only do this on a network you trust, and never make it reachable from the internet.

To start over, use **Settings → Reset progress**, or stop the app and delete the `.db` file.

## Roadmap

| Phase | Focus | Status |
|---|---|---|
| 1 | **Foundation**: app, Blazor, ASP.NET Core, SQLite/EF Core, design system, navigation, dashboard | ✅ Done |
| 2 | **RPG gamification**: hero classes, regions, trials, bosses, gold, loot, quests, achievements, toasts | ✅ Done |
| 3 | **Learning engine**: lesson player, Markdown lesson notes, quick checks, saved progress, spaced review | ✅ Done |
| 4 | **Coding playground**: Monaco editor, sandboxed Python and C# execution, forge challenges with tests | ✅ Done |
| 5 | **New look, Danish, curriculum and boot.dev-style features**: the Lint look with light and dark themes (done), Danish (done), full lesson content for all 36 lessons (done), code in every lesson with Run and Submit (done), gems and chests (done), the Lint hint ladder (done), weekly league, bug hunts and certificates (done), next: guided projects | 🚧 In progress |
| 6 | **Advanced**: adaptive difficulty, recommendations, analytics | |

## Credits

The code editor is [Monaco](https://github.com/microsoft/monaco-editor) (MIT), downloaded at build time; touch screens use [CodeMirror](https://codemirror.net) (MIT), bundled in `wwwroot/lib/codemirror` and built from `tools/codemirror`. Fonts are [Gabarito](https://fonts.google.com/specimen/Gabarito), [Hanken Grotesk](https://fonts.google.com/specimen/Hanken+Grotesk) and [IBM Plex Mono](https://github.com/IBM/plex), all under the SIL Open Font License and bundled in `wwwroot/fonts` with their licences. Icons are from [Phosphor](https://phosphoricons.com) (MIT). Heroes, bosses and landscapes are original drawings made for CodeQuest. Track badges use monograms, not official logos.
