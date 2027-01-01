## Ask or change, not both

**Command–query separation** (Bertrand Meyer) says a method should either **change** something (a command) or **answer** a question (a query), not both. Queries are then safe to call as often as you like.

?> Which method is a pure query?
+ `balance()` returns the gold
- `pay(5)` takes gold and returns the new balance
- `reset()` clears the account
hint: It must not change anything.
why: Reading the balance leaves the account as it was.

## A surprise to avoid

```python
def next_id(counter):
    counter["value"] += 1     # changes
    return counter["value"]   # and answers

c = {"value": 0}
print(next_id(c), next_id(c))   # 1 2
```

Calling it twice gives different answers, which surprises anyone who thinks it only reads. Split it into `advance()` and `current()` when you can.

?> Why do pure queries help testing?
+ Calling them changes nothing, so a test can ask freely
- They are always faster
- They need no arguments
hint: What happens if the test asks twice?
why: Asking never disturbs the state being tested.

## Separate models: CQRS

**CQRS** (Command Query Responsibility Segregation) goes further: one model for writing and another, shaped for reading, for queries. It adds moving parts, so use it only where reads and writes really differ.

?> When is CQRS most likely worth it?
- For a small to-do list
+ When reads and writes have very different needs and load
- Always, to be safe
hint: Extra parts should pay for themselves.
why: Most small systems do fine with one model.
