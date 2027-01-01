## En opskrift

En **Dockerfile** beskriver, hvordan et image bygges, én instruktion ad gangen.

```dockerfile
FROM python:3.14-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY . .
CMD ["python", "app.py"]
```

`FROM` vælger base-image, `COPY` tilføjer dine filer, `RUN` kører en kommando, **mens der bygges**, og `CMD` bestemmer, hvad der kører, **når en container starter**.

```text
docker build -t my-app .
```

?> Hvornår kører `RUN`-linjen?
+ Mens imaget bygges
- Hver gang en container starter
- Kun når du sletter imaget
hint: Resultatet bliver en del af imaget.
why: `RUN` sker, når der bygges. `CMD` er standard ved start.

## Lag og cache

Resultatet af hvert trin gemmes. Ved næste build genbruger Docker det, indtil den møder et trin, hvor instruktionen eller de kopierede filer er ændret. Alt efter det trin bygges igen.

Kopiér derfor listen over afhængigheder først, installér, og kopiér koden bagefter. Så geninstallerer en kodeændring ikke pakkerne.

?> Du ændrer kun `app.py` og bygger filen ovenfor igen. Køres `pip install` igen?
- Ja, hvert build starter forfra
+ Nej, det trin kommer fra cachen
- Kun med netværk
hint: Hvilke filer kopierede de tidligere trin?
why: `requirements.txt` er uændret, så trinene til og med installationen genbruges.

## Lille og sikkert

- En `.dockerignore`-fil holder filer som `.git` og hemmeligheder ude af build.
- Et **multi-stage build** kompilerer i ét trin og kopierer kun resultatet over i et lille slut-image.
- `USER` kører programmet som en bruger uden administratorrettigheder.

Skriv aldrig en adgangskode i en Dockerfile: alle med imaget kan finde den.

?> Hvad bruges et multi-stage build mest til?
+ At holde build-værktøjer ude af det færdige image
- At køre flere containere på én gang
- At gemme adgangskoder sikkert
hint: Compilere skal bruges til at bygge, ikke til at køre.
why: Kun det, du kopierer ind i sidste trin, ender i det image, du sender af sted.
