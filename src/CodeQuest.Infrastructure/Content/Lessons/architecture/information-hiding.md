## Hide the decision

In 1972 David Parnas proposed splitting a program so that each module **hides one decision** that is likely to change: how data is stored, which file format is used, which algorithm runs. Others only see a small **interface**.

?> What should a module's interface show?
+ What callers can ask it to do
- Every list and dictionary it uses inside
- The order of its private helper calls
hint: Callers should not have to know how it works.
why: The less callers know, the less breaks when the inside changes.

## A small interface, a deep module

This wallet promises three things. Whether it stores a number or a list of transactions is its own secret.

```python
class Wallet:
    def __init__(self):
        self._history = []

    def add(self, amount):
        self._history.append(amount)

    def balance(self):
        return sum(self._history)

w = Wallet()
w.add(10)
w.add(-3)
print(w.balance())   # 7
```

?> If `Wallet` starts keeping a running total instead, what changes for callers?
+ Nothing, `add` and `balance` work as before
- They must read `_history`
- They must call `add` twice
look: 3
hint: Callers only use the two methods.
why: The history is hidden, so it can be replaced.

## Guard the rules

Because every change goes through methods, the module can refuse bad ones. A leading underscore is Python's way of saying "private, please don't touch"; C# enforces it with `private`.

```python
def spend(self, amount):
    if amount > self.balance():
        raise ValueError("not enough gold")
    self._history.append(-amount)
```

?> Why route spending through `spend` instead of editing the list?
- Lists can't hold negative numbers
+ The rule "never below zero" is checked in one place
- It uses less memory
hint: Where would you put the check if anyone could edit the list?
why: One door means one place for the rule.
