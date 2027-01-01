## The rules in the middle

**Ports and adapters**, also called hexagonal architecture (Alistair Cockburn), puts the application's rules in the middle. A **port** is a contract the middle needs or offers, such as "save a score". An **adapter** connects a port to the outside: a database, a web API, a screen.

?> What is an adapter?
+ Code that connects a port to a real technology
- A rule of the game
- A kind of test result
hint: It translates between the middle and the outside world.
why: The rules speak their own language; the adapter turns it into SQL, HTTP or files.

## Same rules, two adapters

The rules save through a port. One adapter writes to a database; another keeps scores in memory for tests.

```python
class MemoryScores:
    def __init__(self):
        self.data = {}

    def save(self, name, score):
        self.data[name] = score

    def best(self):
        return max(self.data, key=self.data.get)

def record(scores, name, score):
    if score >= 0:
        scores.save(name, score)

scores = MemoryScores()
record(scores, "Ada", 12)
record(scores, "Bo", 9)
print(scores.best())   # Ada
```

?> Why can `record` be tested without a database?
- It never saves anything
+ It only needs an object with `save`
- Tests replace Python's database
look: 11
hint: What is the first argument?
why: Any adapter with the right methods fits, including the in-memory one.

## Dependencies point inwards

The rules never import the database code. The adapter depends on the port, so swapping SQLite for another database leaves the middle untouched.

?> Which import would break the rule?
- The database adapter importing the rules
+ The rules importing the database adapter
- A test importing the rules
hint: The middle knows nothing about the outside.
why: If the middle imports an adapter, changing the technology changes the rules.
