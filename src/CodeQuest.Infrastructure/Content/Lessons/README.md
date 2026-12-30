# Lesson notes

Each file here is the teaching part of one lesson: `<track-slug>/<lesson-slug>.md`. The lesson's
trial question lives in `Data/QuestionBank.cs` and comes after the last step. A lesson without a
file goes straight to its trial.

The format is Markdown with two conventions:

- Every `## Heading` starts a new step (one screen in the lesson player).
- A step can end with a **quick check**. It earns nothing; it's there so the learner tries the idea
  straight away, with a hint before the answer.

````markdown
## Printing more than one value

`print()` takes any number of arguments and puts a space between them.

```python
print("Level", 3)
```

?> What does `print("XP:", 40 + 2)` show?
- `XP: 40 + 2`
+ `XP: 42`
- `XP:42`
hint: Python works out `40 + 2` before `print` ever sees it.
why: Arguments are evaluated first, so `print` receives `"XP:"` and `42`, and joins them with a space.
````

A check can show code: put a fenced code block straight after the `?>` line, before the options.
When one line is the key to the answer, add `look: 2` before `hint:`, and Lint points at that line after a wrong answer.

Rules the tests enforce: the file starts with a `##` step, every step has text, a check has at
least two options and exactly one `+`, and both `hint:` and `why:` are present. Raw HTML is escaped.

A Danish translation sits next to its lesson as `<lesson-slug>.da.md`, with the same steps and checks
in the same order (the learner's saved step is shared between languages). Tests compare the two files.
`look:`, `hint:` and `why:` stay in English, because they are part of the format. Code stays as it is.
A lesson without a translation is shown in English.

Keep explanations short, show real code, and check facts against the official docs
(docs.python.org, learn.microsoft.com, MDN). Don't invent APIs.
