namespace CodeQuest.Core.Learning;

/// <summary>
/// A small moving picture of what some code does. The learner runs it a line at a time and watches things
/// move in a lit room. The browser draws it (<c>wwwroot/js/scenes.js</c>).
/// </summary>
/// <param name="Code">The lines shown, or the steps in words when the idea has no code.</param>
/// <param name="IsCode">False when the lines are words, so they are not set as code.</param>
/// <param name="Actors">Everything that can appear.</param>
/// <param name="Start">What is there before the first beat.</param>
/// <param name="Beats">What happens each time the learner presses the button.</param>
public sealed record LessonScene(
    IReadOnlyList<string> Code, bool IsCode, IReadOnlyList<SceneActor> Actors, IReadOnlyList<SceneMove> Start, IReadOnlyList<SceneBeat> Beats);

/// <param name="Kind">box, card, tag, chip, sign, zone, gate, dot, thread, bar or curve.</param>
/// <param name="At">Its numbers: position first, then size. What they mean depends on the kind.</param>
public sealed record SceneActor(string Kind, string Id, IReadOnlyList<double> At, string Text);

/// <summary>One press of the button: the lines that run, what to say about them and what moves.</summary>
public sealed record SceneBeat(int FirstLine, int LastLine, string Say, IReadOnlyList<SceneMove> Moves);

/// <param name="With">True when it happens together with the move before it.</param>
public sealed record SceneMove(string Do, IReadOnlyList<string> Ids, IReadOnlyList<double> At, string Text, bool With);
