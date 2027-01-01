## Two words to judge a design

**Coupling** is how much one part depends on the insides of another. **Cohesion** is how much the things inside one part belong together. Aim for low coupling and high cohesion: then a change stays in one place.

?> What do you want?
+ Low coupling and high cohesion
- High coupling and low cohesion
- High coupling and high cohesion
hint: Parts should stand on their own, and each should have one job.
why: Parts that need little from each other, and hold related things, can change alone.

## Tight coupling

Here `report` reaches into the way a hero stores things. If `bag` becomes a dictionary of amounts, such as `{"rope": 2, "lamp": 1}`, `len` counts the kinds, not the items, and `report` is quietly wrong.

```python
class Hero:
    def __init__(self):
        self.bag = ["rope", "lamp"]

def report(hero):
    return len(hero.bag)
```

Ask the object instead, and only `Hero` knows what `bag` is.

```python
class Hero:
    def __init__(self):
        self._bag = ["rope", "lamp"]

    def item_count(self):
        return len(self._bag)
```

?> With `item_count()`, what must change if the bag becomes a dictionary?
- Every caller
+ Only the `Hero` class
- Nothing at all
hint: Who still knows how items are stored?
why: Callers only know the method, so its inside is free to change.

## Things that change together

A class that saves files, sends mail **and** calculates XP has low cohesion: it changes for three unrelated reasons. Group code by the reason it changes.

?> Which belongs with a function that calculates XP?
- A function that formats an email
- A function that opens the database
+ The table of XP needed per level
hint: Which one changes when the game's rules change?
why: Both change when the reward rules change, so they belong together.
