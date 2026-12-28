## Hold trinene samlet

En model står sjældent alene. Du udfylder manglende værdier, skalerer features og forudsiger så. Hvert trin, der *lærer* noget (for eksempel et gennemsnit), skal kun lære det af træningsdata, og de samme tal skal genbruges senere.

```python
train = [10, 20, 30]
new = [40]

mean = sum(train) / len(train)          # lært af træningsdata
print([x - mean for x in train])        # [-10.0, 0.0, 10.0]
print([x - mean for x in new])          # [20.0]
```

scikit-learns **Pipeline** limer trinene sammen til ét objekt, så du ikke kan glemme et eller fitte det på de forkerte data (køres ikke i appen):

```python
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

X_train = [[10], [20], [30], [40]]
y_train = [0, 0, 1, 1]
model = make_pipeline(StandardScaler(), LogisticRegression())
model.fit(X_train, y_train)    # scaler og model lærer af træningsdata
print(model.predict([[35]]))   # [1]
```

?> Du skalerer med træningsdatas gennemsnit og standardafvigelse. Der kommer et nyt eksempel. Hvad skal du bruge til at skalere det?
- Det nye eksempels egen værdi som gennemsnit
+ Gennemsnittet og standardafvigelsen fra træningen
- Et gennemsnit beregnet ud fra testdata
- Ingen skalering, da det kun er ét eksempel
hint: Modellen forstår kun tal, der er forberedt på samme måde som dem, den så.
why: Modellen blev tilpasset på data skaleret med tallene fra træningen, så nye data skal omregnes med præcis de samme.

## Se ind bag gennemsnittet

Én score kan skjule meget. En model kan have ret 90% af tiden samlet set og være meget dårligere for én gruppe. Mål altid også pr. gruppe:

```python
results = [("north", True)] * 90 + [("south", True)] * 5 + [("south", False)] * 5

for group in ["north", "south"]:
    hits = [ok for g, ok in results if g == group]
    print(group, f"{sum(hits) / len(hits):.2f}")
print("all", f"{sum(ok for _, ok in results) / len(results):.2f}")
```

Programmet udskriver `north 1.00`, `south 0.50` og `all 0.95`. De 95% ser fine ud, men for syd er det plat eller krone.

Sådan en **bias** starter ofte i data. Ved **selection bias** afspejler eksemplerne ikke virkeligheden, for eksempel fordi få folk fra syd blev registreret. Ved **historical bias** bærer gamle data gammel uretfærdighed med sig, og en model lærer at gentage den. Det er ikke altid nok at fjerne gruppekolonnen, fordi andre features kan træde i stedet for den.

?> En model scorer 95% samlet. Hvad bør du gøre, før du stoler på den over for mennesker?
- Ingenting, 95% er højt nok
+ Tjekke scoren for hver gruppe, den berører
- Tilføje flere lag
- Teste den på træningsdata igen
hint: Gennemsnittet blander alle sammen.
why: En stor gruppe kan løfte gennemsnittet, mens en lille gruppe får dårlige resultater.

## Verden ændrer sig

En model lærer af fortiden. Hvis de data, den møder senere, ser anderledes ud, bliver den dårligere, ofte uden nogen fejlmeddelelse. Det kaldes typisk **drift**. Priserne stiger, et nyt telefonkamera ændrer billederne, spammere skifter ordvalg.

En simpel alarm sammenligner en feature nu med den samme feature i træningen:

```python
from statistics import mean, stdev

train = [20, 22, 19, 21, 18]
now = [27, 29, 26, 30, 28]

shift = abs(mean(now) - mean(train)) / stdev(train)
print(f"{shift:.2f}")   # 5.06
```

Gennemsnittet har flyttet sig omkring fem standardafvigelser, så noget er anderledes. Tjek, om data er i stykker, eller om verden har flyttet sig, og modellen skal trænes igen. Sammenlign også forudsigelserne med de rigtige udfald, når de kommer, for nogle former for drift ses ikke i en enkelt feature.

?> Din model bliver dårligere over flere måneder, men koden har aldrig ændret sig. Hvad er en sandsynlig årsag?
+ De indkommende data ligner ikke længere træningsdata
- Python glemmer vægtene med tiden
- Testsættet var for stort
- Modellen er begyndt at træne sig selv
hint: Hvad indgår i en forudsigelse ud over koden?
why: Modellen ligger fast, så hvis inputtene eller deres forhold til labels ændrer sig, passer forudsigelserne dårligere til virkeligheden.

## Brug en model ansvarligt

Spørg før og efter udgivelsen:

- **Sammenlignet med hvad?** En model bør slå en simpel baseline, for eksempel altid at gætte på den mest almindelige label.
- **Hvad koster en fejl?** Et forkert sangforslag betyder lidt. Et forkert afslag på et lån gør ikke. Når meget står på spil, så lad et menneske se på sagen, og lad brugerne klage.
- **Hvilke data er det?** Indsaml kun det, du har brug for, og hav lov til at bruge det.
- **Hvordan opdager du problemer?** Log, overvåg, og hav en måde at slå modellen fra eller gå tilbage på.

```python
labels = ["ok"] * 98 + ["fraud"] * 2
baseline = labels.count("ok") / len(labels)
print(f"{baseline:.2f}")   # 0.98
```

Her er en model med 97% accuracy dårligere end slet ikke at gøre noget smart, og derfor betyder precision og recall også noget.

Folk har desuden en tendens til at stole for meget på en computers svar (**automation bias**), så vis usikkerheden, og gør det let at være uenig.

?> 1% af transaktionerne er svindel. En model har 99% accuracy. Hvad ved du?
- Den fanger næsten al svindel
- Den er klar til at blokere betalinger på egen hånd
+ Ikke meget: altid at svare "ikke svindel" scorer det samme
- Den har ingen bias
hint: Regn baseline ud først.
why: At svare "ikke svindel" hver gang giver også 99% accuracy og fanger ingenting, så du har brug for precision og recall.
