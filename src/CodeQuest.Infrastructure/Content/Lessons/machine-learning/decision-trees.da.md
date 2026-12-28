## Et træ af spørgsmål

Et **beslutningstræ** forudsiger ved at stille ja/nej-spørgsmål, indtil det når frem til et svar. Du har allerede skrevet et, som `if`-sætninger inde i hinanden:

```python
def predict(hours_studied, hours_slept):    # timer læst, timer sovet
    if hours_studied <= 3.5:
        return "fail"    # dumpet
    if hours_slept <= 4.5:
        return "fail"
    return "pass"        # bestået

print(predict(6, 8))    # pass
print(predict(6, 3))    # fail
```

Hvert spørgsmål er en **knude**, og hvert endeligt svar er et **blad**. Forskellen i machine learning er, at computeren vælger spørgsmål og grænseværdier ud fra træningsdata.

?> Hvad returnerer `predict(2, 9)`?
- `"pass"`
+ `"fail"`
- `None`
- `9`
hint: Start ved det første spørgsmål.
why: 2 er højst 3,5, så den første `if` returnerer "fail", og der bliver aldrig spurgt til søvnen.

## Gini impurity

Et godt spørgsmål deler data i grupper, der hver især mest består af én klasse. **Gini impurity** måler, hvor blandet en gruppe er: tag 1, og træk kvadratet på hver klasses andel fra.

```python
def gini(labels):
    total = len(labels)
    return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

print(f"{gini(['pass', 'pass', 'pass', 'pass']):.3f}")    # 0.000
print(f"{gini(['pass', 'pass', 'pass', 'fail']):.3f}")    # 0.375
print(f"{gini(['pass', 'pass', 'fail', 'fail']):.3f}")    # 0.500
```

0 betyder **ren**: alle har samme label. Med to klasser får den mest blandede gruppe 0,5.

?> Hvilken gruppe har den laveste Gini impurity?
- 5 bestået, 5 dumpet
+ 9 bestået, 1 dumpet
- 6 bestået, 4 dumpet
- 7 bestået, 3 dumpet
hint: Hvilken gruppe er tættest på kun at have én klasse?
why: 9 mod 1 giver 1 - 0,81 - 0,01 = 0,18, den laveste af de fire.

## Find den bedste opdeling

For en talfeature prøver du en grænse midt mellem hvert par af naboværdier. Giv hver opdeling en score ud fra de to siders impurity, vægtet efter deres størrelse, og behold den laveste.

```python
def gini(labels):
    total = len(labels)
    return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

hours = [1, 2, 3, 4, 5, 6]    # timer læst
result = ["fail", "fail", "fail", "pass", "fail", "pass"]

for i in range(1, len(hours)):
    threshold = (hours[i - 1] + hours[i]) / 2
    left, right = result[:i], result[i:]
    score = (len(left) * gini(left) + len(right) * gini(right)) / len(result)
    print(threshold, f"{score:.3f}")
```

```text
1.5 0.400
2.5 0.333
3.5 0.222
4.5 0.417
5.5 0.267
```

Vinderen er `hours <= 3.5`. Det korte loop virker, fordi værdierne allerede er sorteret og alle er forskellige. Med flere features prøver træet hver feature og tager den bedste opdeling af dem alle.

?> Hvorfor vægter man hver side efter størrelse?
- For at få større tal
+ Så en lillebitte ren gruppe ikke kan veje tungere end en stor blandet
- Fordi Gini kun virker på store grupper
- For at sortere data
hint: Tænk på en opdeling, der sætter ét eksempel alene på den ene side.
why: Et enkelt eksempel er altid rent. Vægtningen efter størrelse gør, at det ikke tæller lige så meget som en stor gruppe.

## Voks og stop

Derefter gentager træet søgningen inde i hver side, indtil en gruppe er ren, eller en regel siger stop. Uden bremser kan det blive ved med at dele, til det har lært træningsdata udenad, støj og det hele.

De sædvanlige bremser er en **maksimal dybde** (hvor mange spørgsmål i træk) og et **mindste antal eksempler pr. blad**. Vælg dem med valideringsdata.

I scikit-learn (det køres ikke i appen):

```python
from sklearn.tree import DecisionTreeClassifier, export_text

hours = [[1], [2], [3], [4], [5], [6]]
result = ["fail", "fail", "fail", "pass", "fail", "pass"]

tree = DecisionTreeClassifier(max_depth=1, random_state=0)
tree.fit(hours, result)
print(export_text(tree, feature_names=["hours"]))
```

```text
|--- hours <= 3.50
|   |--- class: fail
|--- hours >  3.50
|   |--- class: pass
```

Et enkelt træ er let at læse. En **random forest** træner mange forskellige træer og samler deres svar, hvilket som regel giver bedre forudsigelser.

?> Et træ uden dybdegrænse får 100 % på træningsdata og 70 % på valideringsdata. Hvad bør du prøve?
- Lade det vokse endnu dybere
+ Begrænse dybden eller kræve flere eksempler pr. blad
- Fjerne valideringsdata
- Lægge valideringsdata til accuracy
hint: Forskellen mellem de to scorer er et velkendt problem.
why: Træet overfitter. Mindre træer har mindre plads til at lære støj udenad.
