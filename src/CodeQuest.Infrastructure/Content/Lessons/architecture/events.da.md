## Fortæl, hvad der skete

En **hændelse** (event) er en besked om, at noget allerede er sket: `LessonCompleted`. Afsenderen siger ikke, hvad der så skal ske. De dele, der er interesserede, **abonnerer** og reagerer.

?> Hvilket er et godt navn til en hændelse?
- `SendEmailNow`
+ `LessonCompleted`
- `DoStuff`
hint: En hændelse fortæller om noget, der er sket.
why: Det fastslår en kendsgerning; modtagerne bestemmer, hvad der skal ske.

## En lillebitte eventbus

```python
handlers = {}

def subscribe(event, handler):
    handlers.setdefault(event, []).append(handler)

def publish(event, data):
    for handler in handlers.get(event, []):
        handler(data)

subscribe("lesson_completed", lambda name: print(f"{name}: +10 XP"))
subscribe("lesson_completed", lambda name: print(f"{name}: check badges"))
publish("lesson_completed", "Ada")
```

En tredje reaktion kræver ét `subscribe` mere. Koden, der udgiver hændelsen, ændres ikke.

?> Hvad skal `publish` vide om abonnenterne?
+ Intet andet end, at de kan kaldes
- Deres navne
- Hvad hver af dem gør
hint: Den løber bare igennem det, der er blevet tilmeldt.
why: Afsenderen og abonnenterne er afkoblede.

## Prisen

Forløbet er sværere at følge: at læse `publish` viser ikke, hvad der sker bagefter. Mellem services kan en besked også komme **mere end én gang**, så handlers skal kunne klare gentagelser.

?> En beskedkø leverer den samme betalingshændelse to gange. Hvad skal handleren gøre?
- Trække betalingen to gange
+ Opdage, at den er behandlet, og ignorere gentagelsen
- Gå ned
hint: Hændelsen har et id.
why: En handler, der kan gentages uden skade, kaldes idempotent.
