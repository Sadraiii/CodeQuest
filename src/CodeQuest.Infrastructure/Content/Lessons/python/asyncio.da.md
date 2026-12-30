## Coroutines gør intet, før du bruger await

`async def` laver en **coroutine-funktion**. Når du kalder den, bliver der kun bygget et coroutine-objekt. `await` kører det, og `asyncio.run()` starter den event loop, der driver det hele:

```python
import asyncio

async def brew():
    await asyncio.sleep(0.01)   # står for at vente på netværk eller disk
    return "eliksir"

async def main():
    drink = await brew()
    print(drink)                # eliksir

asyncio.run(main())
```

asyncio bruger én tråd, hvor tasks skiftes til at køre. En coroutine kører, indtil den når et `await`, hvor den må vente. Så får en anden task en tur.

?> Hvad sker der med `brew()` på en linje for sig selv uden `await`?
- Den kører i baggrunden
- Den kører med det samme, og resultatet bliver smidt væk
+ Dens krop kører aldrig, og Python advarer om, at den aldrig blev awaited
- Den blokerer, indtil den er færdig
hint: Hvad returnerer et kald af en coroutine-funktion?
why: Du får et coroutine-objekt, som ingen driver. Python giver en `RuntimeWarning`, når det bliver smidt væk.

## Vent side om side

To `await` i træk venter efter hinanden. Vil du have dem til at overlappe, skal du starte **tasks**. En `TaskGroup` (Python 3.11 og nyere) venter på dem alle, når blokken slutter:

```python
import asyncio

async def fetch(name, seconds):
    await asyncio.sleep(seconds)
    print("fik", name)
    return name

async def main():
    async with asyncio.TaskGroup() as tg:
        slow = tg.create_task(fetch("kort", 0.02))
        fast = tg.create_task(fetch("nøgle", 0.01))
    print(slow.result(), fast.result())

asyncio.run(main())
# fik nøgle, fik kort, kort nøgle
```

Den samlede tid er cirka den længste ventetid, ikke summen. `asyncio.gather()` kører også ting side om side og returnerer resultaterne i argumenternes rækkefølge.

?> Hvor lang tid tager dette cirka?
```python
await asyncio.sleep(1)
await asyncio.sleep(2)
```
- 1 sekund
- 2 sekunder
+ 3 sekunder
- Slet ingen tid
look: 2
hint: Bliver den anden sleep startet, før den første er færdig?
why: Hvert `await` bliver færdigt, før næste linje kører, så ventetiderne lægges sammen. Det er tasks, der får dem til at overlappe.

## Når en task fejler

Hvis én task i en gruppe udløser en exception, annullerer gruppen de andre og udløser en `ExceptionGroup`, som du håndterer med `except*`:

```python
import asyncio

async def fail():
    raise ValueError("forbandet")

async def main():
    try:
        async with asyncio.TaskGroup() as tg:
            tg.create_task(asyncio.sleep(10))
            tg.create_task(fail())
    except* ValueError as group:
        print(group.exceptions[0])   # forbandet

asyncio.run(main())
```

`gather()` er anderledes: den første fejl når frem til dig, men de andre awaitables kører videre. Bruger du `asyncio.create_task()` direkte, så gem en reference til tasken. Event loopen holder kun en svag reference, så en glemt task kan forsvinde, før den er færdig.

?> Hvad sker der i eksemplet med den sleep, der varer 10 sekunder?
+ Den bliver annulleret
- Programmet venter 10 sekunder på den
- Den kører videre, efter at `main` er returneret
- Den udløser også `ValueError`
hint: Hvad gør en `TaskGroup` med de resterende tasks?
why: Den første fejl annullerer de andre tasks i gruppen, så programmet slutter med det samme.

## Timeouts og annullering

At vente for evigt er en fejl. `asyncio.timeout()` (3.11 og nyere) annullerer arbejdet indeni og udløser `TimeoutError`, som du fanger **uden for** blokken:

```python
import asyncio

async def main():
    try:
        async with asyncio.timeout(0.01):
            await asyncio.sleep(5)
    except TimeoutError:
        print("for langsom")   # for langsom

asyncio.run(main())
```

Annullering viser sig som `asyncio.CancelledError` ved et `await`. Ryd op med `try`/`finally`. Fanger du den alligevel, så udløs den igen: sluger du den, holder timeouts og task groups op med at virke.

?> Hvorfor skal en coroutine udløse `CancelledError` igen?
- Ellers lukker Python ned
- Ellers genstarter event loopen tasken
- Det er en `SyntaxError` at lade være
+ Ellers kan den, der annullerede, ikke stoppe den, og timeouts holder op med at virke
hint: `asyncio.timeout()` er bygget på annullering.
why: Annullering er en anmodning om at stoppe. En coroutine, der sluger den, kører videre, og det ødelægger timeouts og task groups.

## Blokér ikke event loopen

Et enkelt blokerende kald fryser alle tasks, for der er kun én tråd:

```python
import asyncio
import time

async def bad(name):
    time.sleep(0.01)          # blokerer alt
    print(name)

async def good(name):
    await asyncio.sleep(0.01) # lader andre køre
    print(name)
```

Til et blokerende bibliotekskald flytter `await asyncio.to_thread(func, arg)` det over i en anden tråd. Python i en browser, også i appens runner på iPhone, kan ikke starte tråde eller processer: dér udløser `to_thread` en `RuntimeError`, så prøv det med Python på din computer.

asyncio hjælper, når dit program bruger tiden på at **vente** på mange ting. Det gør ikke tunge beregninger hurtigere: brug processer til det. Til et script, der gør én ting ad gangen, er almindelig kode enklere.

?> Hvilket program får mest ud af asyncio?
- Et, der ganger store matricer i ren Python
+ Et, der venter på svar fra 200 servere
- Et, der læser et tal og udskriver dets kvadrat
- Et, der sorterer en liste én gang
hint: asyncio overlapper ventetid, ikke beregning.
why: Mens én request venter, kan andre blive sendt. Ren beregning giver aldrig slip, så der er intet at overlappe.
