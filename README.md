<div align="center">

<img src="src/CodeQuest.Web/wwwroot/favicon.svg" width="72" alt="CodeQuest logo" />

# CodeQuest

**A gamified programming academy that runs on your own machine.**
Learn Python, C#, Blazor and REST APIs by writing real code, earning XP, keeping streaks and growing your skill trees.

![.NET 10 LTS](https://img.shields.io/badge/.NET-10%20LTS-512BD4?logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Web%20App-7c3aed)
![SQLite](https://img.shields.io/badge/SQLite-EF%20Core%2010-003B57?logo=sqlite&logoColor=white)
![Tests](https://img.shields.io/badge/tests-47%20passing-34d399)
![Status](https://img.shields.io/badge/phase-1%20of%206-22d3ee)

<img src="docs/images/dashboard.webp" alt="CodeQuest dashboard showing level, XP bar, streak, daily quests, recommended next lesson, skill tree progress and recent lessons" width="100%" />

</div>

---

## Why CodeQuest?

Think Duolingo meets an RPG, with a personal tutor and a real code editor. Short explanations, hands-on exercises, hints before answers, and difficulty that adapts to you. The game layer is there to keep you coming back. You still learn by doing the work.

| | |
|---|---|
| 🎯 **Learn by doing** | Bite-sized lessons with real exercises, not walls of text |
| ⚡ **XP and levels** | Every lesson earns XP; level up from *Novice* to *Grandmaster* |
| 🔥 **Streaks and daily quests** | Small daily goals that build a habit |
| 🌳 **Skill trees** | One tree per technology. Light up nodes as you master them |
| 💻 **Real code** *(Phase 4)* | Monaco editor, Python and C# running in an isolated sandbox |
| 🏠 **Local first** | Everything runs on `localhost` with a single SQLite file |

## Screenshots

<table>
  <tr>
    <td width="50%"><img src="docs/images/skill-trees.webp" alt="Skill trees with completed, available and locked lesson nodes" /><p align="center"><b>Skill trees</b>: completed, available and locked nodes</p></td>
    <td width="50%"><img src="docs/images/learn.webp" alt="Learn page listing tracks and lessons with progress" /><p align="center"><b>Learn</b>: every track and lesson, with what's next</p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/quests.webp" alt="Quests page with daily, main and side quests" /><p align="center"><b>Quests</b>: daily, main and side goals</p></td>
    <td width="50%"><img src="docs/images/profile.webp" alt="Profile page with level, stats and per-track skill levels" /><p align="center"><b>Profile</b>: level, stats and skill levels</p></td>
  </tr>
</table>

<p align="center">
  <img src="docs/images/mobile-dashboard.webp" alt="Dashboard on a phone" width="260" />
  &nbsp;&nbsp;
  <img src="docs/images/mobile-nav.webp" alt="Slide-out navigation on a phone" width="260" />
  <br /><sub>Responsive down to phone size, with a slide-out menu.</sub>
</p>

> The screenshots use the optional **demo progress** (see [Configuration](#configuration)). A real profile starts at level 1 with 0 XP.

## Quick start

**You need:** the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.100 or later).

```bash
git clone https://github.com/Sadraiii/CodeQuest.git
cd CodeQuest
dotnet run --project src/CodeQuest.Web
```

Open **http://localhost:5275**. The SQLite database is created and seeded automatically on first run at `src/CodeQuest.Web/App_Data/codequest.db`.

Want to see a populated dashboard straight away?

```bash
dotnet run --project src/CodeQuest.Web -- --CodeQuest:DemoProgress=true --ConnectionStrings:CodeQuest="Data Source=App_Data/demo.db"
```

Run the tests:

```bash
dotnet test
```

## What's in Phase 1

- **Blazor Web App** (.NET 10, Interactive Server render mode) with a custom dark, game-like design system: color tokens, cards, chips, progress bars and rings, glow and motion that respects `prefers-reduced-motion`. No CSS framework.
- **Main navigation** for every area of the app: Dashboard, Learn, Skill Trees, Quests, Coding Playground, Projects, Achievements, Profile and Settings. Areas planned for later phases show what's coming and when.
- **Dashboard**: level and XP bar, streak, daily quests, current path, recommended next lesson, skill tree progress and recent lessons. All of it comes from the database.
- **SQLite + EF Core 10** with migrations, applied on startup. Seeding uses EF Core's `UseSeeding`/`UseAsyncSeeding` hooks with a starter curriculum of 4 tracks, 36 lessons and 6 quests.
- **JSON API**: `GET /api/dashboard`, `/api/tracks`, `/api/quests`, a `/health` check, and an OpenAPI document at `/openapi/v1.json` in Development.
- **47 automated tests** covering the level curve, streak rules, dashboard and track services against a real migrated SQLite database, every page and API endpoint through `WebApplicationFactory`, and components with bUnit.

## Architecture

```
CodeQuest.slnx
├── src/
│   ├── CodeQuest.Core            Domain: entities, level/streak rules, service contracts (no dependencies)
│   ├── CodeQuest.Infrastructure  EF Core + SQLite: DbContext, migrations, seeding, service implementations
│   └── CodeQuest.Web             Blazor Web App + minimal API endpoints; the only thing you run
└── tests/
    └── CodeQuest.Tests           xUnit v3 + bUnit + WebApplicationFactory
```

```mermaid
flowchart LR
    Browser -->|SignalR circuit| Pages[Blazor pages]
    Browser -->|HTTP JSON| Api["/api endpoints"]
    Pages --> Services[IDashboardService / ITrackService]
    Api --> Services
    Services --> Db[(SQLite via EF Core)]
    Services --> Rules[LevelCalculator / StreakCalculator]
```

Design decisions:

- **.NET 10 LTS, not .NET 11.** .NET 11 shipped in November 2026 as a standard-term release. .NET 10 is the current long-term support release, and every package used here supports it. Moving up later is a small change.
- **Interactive Server render mode.** The app runs locally, so a server circuit is simple and fast. It also suits the Monaco editor and code runner that come next.
- **`IDbContextFactory`** instead of a scoped `DbContext`, as Microsoft recommends for Blazor Server, because components live longer than a request.
- **Daily quest progress is derived** from today's lesson completions, so no per-day bookkeeping is needed yet.
- **Code will never run in the web process.** The Phase 4 runner is a separate, sandboxed process with time and memory limits.

## Configuration

Settings live in `src/CodeQuest.Web/appsettings.json`. Any of them can be overridden with environment variables (for example `CodeQuest__DemoProgress=true`) or command-line arguments.

| Setting | Default | What it does |
|---|---|---|
| `ConnectionStrings:CodeQuest` | `Data Source=App_Data/codequest.db` | SQLite file. Relative paths resolve against the web project folder |
| `CodeQuest:LearnerName` | `Adventurer` | Display name for the learner created on first run |
| `CodeQuest:DemoProgress` | `false` | Seeds a week of sample progress into a **new** database |

To start over, stop the app and delete the `.db` file.

## Roadmap

| Phase | Focus | Status |
|---|---|---|
| 1 | **Foundation**: app, Blazor, ASP.NET Core, SQLite/EF Core, design system, navigation, dashboard | ✅ Done |
| 2 | **Gamification**: earning XP, streak updates, achievements and toasts, quest rewards, settings | ⏳ Next |
| 3 | **Learning engine**: lesson player, explanations, hints-before-answers, quizzes | |
| 4 | **Coding playground**: Monaco editor, sandboxed Python and C# execution, validation | |
| 5 | **Curriculum and projects**: full lesson content per track, guided and cross-track projects | |
| 6 | **Advanced**: adaptive difficulty, recommendations, analytics | |

## Credits

Icons are hand-written SVG paths in the style of [Lucide](https://lucide.dev) (ISC). Track badges use monograms, not official logos.
