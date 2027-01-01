## Three layers

A common way to arrange a program is in **layers**: presentation (screens and API), domain (the rules), and data (storage). A layer talks to the one below it, not back up.

```text
presentation  →  domain  →  data
```

This is the classic version. The next two lessons turn the arrow between domain and data around.

?> A hero finishes a lesson. Put the journey through the three layers in order.
```order
The screen takes the click
The domain decides the XP
The data layer saves it
The screen shows the new total
```
hint: The click starts at the top, and nothing can be shown before it has been worked out and saved.
why: Presentation takes input, the domain applies the rule, data stores the result, and presentation shows it.

## Keep the screen thin

The screen reads input and shows output. It asks the domain for the answer.

```python
def xp_for(lessons):          # domain
    return lessons * 10

def show(lessons):            # presentation
    print(f"XP: {xp_for(lessons)}")
```

If a phone app is added later, it calls `xp_for` too, and the rule is not copied.

?> Why not calculate XP inside `show`?
- `print` cannot multiply
+ A second screen would need a copy of the rule
- Functions must be short
hint: Think about adding a phone app.
why: Copies of a rule drift apart.

## The price of layers

Layers add steps. A tiny script needs none; a program that will grow benefits. In a strict layered design the presentation never touches data directly.

?> In a strict layered design, may the screen query the database itself?
- Yes, it is faster
+ No, it goes through the layer below it
- Only on weekends
hint: Which layer does the screen talk to?
why: Skipping a layer spreads storage details and rules into the screens.
