## Name things as the experts do

A **domain model** is code that uses the words of the problem: Order, Quest, Reward. Eric Evans calls this shared vocabulary the **ubiquitous language**: the same words in talk and in code.

?> A guild master says "a quest is abandoned". What should the method be called?
+ `abandon()`
- `set_flag_3()`
- `update_row()`
hint: Use the speaker's words.
why: Code that reads like the conversation is easier to check against what was meant.

## Values and entities

A **value object** is defined by its contents: two amounts of 5 gold are equal. An **entity** has an identity: two heroes named Ada are still different heroes.

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Gold:
    amount: int

print(Gold(5) == Gold(5))   # True
```

`frozen=True` means it can't be changed after it is made.

?> Which is an entity?
- The colour red
- An amount of 5 gold
+ A particular player's account
hint: Would two with the same contents still be two different things?
why: An account keeps its identity even if all its data matches another.

## Invariants

An **invariant** is something that must always be true, such as "a party holds at most 4 heroes". Let the object that owns the data enforce it.

```python
class Party:
    def __init__(self):
        self._heroes = []

    def join(self, name):
        if len(self._heroes) == 4:
            return False
        self._heroes.append(name)
        return True
```

?> Why check the limit inside `join`?
- So the list can be printed
+ So no caller can ever break the rule
- So it runs faster
hint: What if five screens all add heroes?
why: One guarded way in keeps the rule true everywhere.
