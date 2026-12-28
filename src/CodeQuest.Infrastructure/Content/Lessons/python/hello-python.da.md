## Dit første program

Et Python-program er en tekstfil med instruktioner, som Python kører **oppefra og ned**, én linje ad gangen. Det klassiske første program er en enkelt linje:

```python
print("Hej, verden!")
```

`print()` er en indbygget **funktion**: du kalder den ved at skrive dens navn efterfulgt af parenteser, og det, du skriver i parenteserne, bliver vist på skærmen. Tekst i anførselstegn er en **streng** (på engelsk *string*). Du kan bruge både enkelte og dobbelte anførselstegn, så længe de passer sammen.

> **Prøv selv:** Gem linjen som `hello.py`, og kør `python hello.py` i en terminal (på nogle systemer hedder kommandoen `python3`). Du kan også køre Python-kode direkte her i appen.

?> Hvilken linje udskriver teksten `Klar`?
- `print(Klar)`
- `print "Klar"`
+ `print("Klar")`
- `Print("Klar")`
hint: Tekst skal have anførselstegn, funktioner skal have parenteser, og Python skelner mellem store og små bogstaver.
why: Strenge står i anførselstegn, og kald kræver parenteser (Python 3 har ingen `print "..."`-sætning). Python skelner også mellem store og små bogstaver, så `Print` er ikke det samme som `print`.

## Udskriv flere værdier

`print()` tager imod lige så mange argumenter, du vil, adskilt af kommaer. Den sætter et mellemrum mellem dem og slutter med et linjeskift.

```python
print("Niveau", 3)       # Niveau 3
print("XP:", 40 + 2)     # XP: 42
print()                  # en tom linje
```

Python beregner hvert argument, **før** `print` bliver kaldt, så `40 + 2` når frem som `42`. Alt efter et `#` er en **kommentar**: Python ignorerer den, og den er der kun for dem, der læser koden.

?> Hvad viser `print("Guld", 10 * 3)`?
- `Guld 10 * 3`
+ `Guld 30`
- `Guld30`
- En fejl, fordi man ikke kan blande tekst og tal
hint: Hvad sker først: gangestykket eller udskriften?
why: `10 * 3` bliver først beregnet til `30`. Derefter udskriver `print` `"Guld"` og `30` med et mellemrum imellem. Det er helt fint at blande typer i `print`.

## Sådan læser Python din kode

Python kører din fil i rækkefølge og stopper ved den første fejl med en **traceback**. Den sidste linje i en traceback fortæller, hvad problemet er:

```python
print("en")
prnt("to")
print("tre")
```

```text
en
Traceback (most recent call last):
  File "hello.py", line 2, in <module>
    prnt("to")
    ^^^^
NameError: name 'prnt' is not defined. Did you mean: 'print'?
```

`en` bliver udskrevet, men så stopper slåfejlen på linje 2 programmet, og `tre` når aldrig frem. Læs en traceback **nedefra og op**: først fejltypen og beskeden, så linjen, der udløste fejlen. Nyere versioner af Python foreslår endda en rettelse.

?> Hvorfor bliver `tre` aldrig udskrevet i eksemplet ovenfor?
- Python tjekker hele filen, før noget bliver kørt
+ Programmet stopper ved fejlen på linje 2
- `print` kan kun kaldes to gange
- Der mangler kommentarer
hint: Python kører én linje ad gangen. Hvad sker der, når en af dem fejler?
why: En fejl, der ikke bliver håndteret, afslutter programmet med det samme, og linjerne efter den bliver ikke kørt. (Syntaksfejl er anderledes: dem finder Python, før noget bliver kørt.)
