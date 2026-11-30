## Your first test

A **test** is code that runs your code and checks the result. With [pytest](https://docs.pytest.org/), a test is just a function whose name starts with `test_`, using plain `assert`:

```python
# loot.py
def split_loot(gold, heroes):
    return gold // heroes

# test_loot.py
from loot import split_loot

def test_split_loot_divides_evenly():
    assert split_loot(90, 3) == 30

def test_split_loot_rounds_down():
    assert split_loot(100, 3) == 33
```

Install pytest with `python -m pip install pytest` and run `pytest` in the folder. It finds files named `test_*.py` (or `*_test.py`), runs every `test_` function and reports which ones failed and why. pytest is a third-party package; Python's standard library also has `unittest`.

?> `assert split_loot(100, 3) == 34` is false when the test runs. What does pytest do?
- Ignores it and moves on
+ Marks the test as failed and shows both values, 33 and 34
- Stops Python with a `SyntaxError`
- Changes the expected value to 33
hint: A failed `assert` raises `AssertionError`. What does pytest do with that?
why: pytest catches the failed assertion, marks that test as failed and rewrites the message to show the actual and expected values, so you see `33 == 34`.

## Testing errors and many cases

`pytest.raises` checks that code raises an exception. `@pytest.mark.parametrize` runs one test with several inputs:

```python
import pytest
from loot import split_loot

def test_no_heroes_is_an_error():
    with pytest.raises(ZeroDivisionError):
        split_loot(100, 0)

@pytest.mark.parametrize("gold, heroes, expected", [
    (90, 3, 30),
    (10, 4, 2),
    (0, 5, 0),
])
def test_split_loot(gold, heroes, expected):
    assert split_loot(gold, heroes) == expected
```

Each parameter set shows up as its own test in the report, so you see exactly which case failed.

?> A `pytest.raises(ValueError)` block contains code that runs without raising anything. What happens?
- The test passes
+ The test fails
- pytest skips the test
- pytest raises `ValueError` itself
hint: What is the test claiming about the code inside the block?
why: The test says the code must raise `ValueError`. If nothing is raised, that claim is false, so pytest fails the test.

## What makes a good test

Good tests are **small, fast and focused**. A useful shape is *arrange, act, assert*: set up the data, call the code once, then check the result.

```python
def test_buying_reduces_gold():
    hero = Hero("Ada", gold=100)      # arrange
    hero.buy("potion", price=30)      # act
    assert hero.gold == 70            # assert
```

Name tests after the behavior they check, test edge cases (zero, empty, negative), and keep tests independent of each other. pytest **fixtures** (functions marked `@pytest.fixture`) let several tests share setup code.

?> Which is the best name for a test?
- `def test_1():`
- `def test_hero():`
+ `def test_buying_with_too_little_gold_raises_an_error():`
- `def test_it_works():`
hint: When the test fails, which name tells you what broke?
why: A name that describes the behavior makes a failing test self-explanatory. `test_1` or `test_hero` tells you nothing about what was expected.
