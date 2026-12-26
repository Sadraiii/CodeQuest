## Din første test

En **test** er kode, der kører din kode og tjekker resultatet. Med [pytest](https://docs.pytest.org/) er en test bare en funktion, hvis navn starter med `test_`, og som bruger et almindeligt `assert`:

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

Installér pytest med `python -m pip install pytest`, og kør `pytest` i mappen. Den finder filer, der hedder `test_*.py` (eller `*_test.py`), kører alle `test_`-funktioner og viser, hvilke der fejlede og hvorfor. pytest er en tredjepartspakke. Pythons standardbibliotek har også `unittest`.

?> `assert split_loot(100, 3) == 34` er falsk, når testen kører. Hvad gør pytest?
- Ignorerer det og går videre
+ Markerer testen som fejlet og viser begge værdier, 33 og 34
- Stopper Python med en `SyntaxError`
- Ændrer den forventede værdi til 33
hint: Et `assert`, der fejler, udløser en `AssertionError`. Hvad gør pytest ved den?
why: pytest fanger fejlen, markerer testen som fejlet og udvider beskeden med den faktiske og den forventede værdi, så du ser `33 == 34`.

## Test fejl og mange tilfælde

`pytest.raises` tjekker, at koden udløser en exception. `@pytest.mark.parametrize` kører den samme test med flere input:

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

Hvert sæt parametre tæller som sin egen test i rapporten, så du kan se præcis, hvilket tilfælde der fejlede.

?> Koden i en `pytest.raises(ValueError)`-blok kører uden at udløse noget. Hvad sker der?
- Testen består
+ Testen fejler
- pytest springer testen over
- pytest udløser selv en `ValueError`
hint: Hvad påstår testen om koden inde i blokken?
why: Testen siger, at koden skal udløse en `ValueError`. Hvis der ikke bliver udløst noget, holder påstanden ikke, og så fejler testen.

## Hvad er en god test?

Gode tests er **små, hurtige og fokuserede**. En nyttig opbygning er *arrange, act, assert*: Gør data klar, kald koden én gang, og tjek så resultatet.

```python
def test_buying_reduces_gold():
    hero = Hero("Ada", gold=100)      # arrange: gør klar
    hero.buy("eliksir", price=30)     # act: udfør
    assert hero.gold == 70            # assert: tjek
```

Navngiv tests efter den adfærd, de tjekker, test grænsetilfælde (nul, tom, negativ), og hold dine tests uafhængige af hinanden. Med **fixtures** i pytest (funktioner markeret med `@pytest.fixture`) kan flere tests dele den kode, der gør data klar.

?> Hvilket navn er bedst til en test?
- `def test_1():`
- `def test_hero():`
+ `def test_buying_with_too_little_gold_raises_an_error():`
- `def test_it_works():`
hint: Når testen fejler, hvilket navn fortæller dig så, hvad der er gået i stykker?
why: Med et navn, der beskriver adfærden, forklarer en fejlende test sig selv. `test_1` og `test_hero` siger intet om, hvad der var forventet.
