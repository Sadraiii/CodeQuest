## Én opdeling kan snyde

Et enkelt testsæt er en lille stikprøve. En heldig eller uheldig opdeling flytter scoren, især når der er få data.

```python
scores = [0.70, 0.90, 0.80, 0.60, 0.75]     # five different splits
print(round(sum(scores) / len(scores), 2))  # 0.75
print(round(max(scores) - min(scores), 2))  # 0.3
```

?> To opdelinger af de samme data giver 60 % og 90 %. Hvad fortæller det dig?
- Modellen blev bedre mellem kørslerne
+ Én opdeling er for støjfyldt til at bedømme modellen på
- Testsættet bør bruges til træning
hint: Intet har ændret sig, ud over hvilke rækker der blev holdt tilbage.
why: En stor spredning mellem opdelinger betyder, at ét enkelt tal let kan snyde.

## k folds

**k-fold krydsvalidering** deler dataene i k dele. Hver del får en tur som testsæt, mens de andre træner. Du rapporterer gennemsnittet af de k scorer.

```python
data = list(range(6))
k = 3
for i in range(k):
    test = data[i::k]
    train = [x for x in data if x not in test]
    print(train, test)
```

?> Med 5 folds, hvor mange gange bruges hver række til test?
- Fem gange
- Aldrig
+ Præcis én gang
hint: Hver del får én tur.
why: Hver række ligger i ét fold, og det fold er testsæt én gang. Rækken træner i de fire andre runder.

## Valg af indstillinger

Indstillinger som k i nærmeste naboer vælges med krydsvalidering på træningsdataene. Gem et sidste testsæt, som du kun ser på én gang. Vælger du indstillinger efter testscoren, måler testen ikke længere nye data.

?> Du prøver 20 indstillinger og beholder den med den bedste testscore. Hvorfor er den score for optimistisk?
+ Valget er tilpasset testsættet
- 20 er for få indstillinger
- Testscorer er altid tilfældige
hint: Hvad brugte du testsættet til?
why: Vælger du vinderen efter testscoren, styrer testsættet modellen, og det er en lækage.

## I scikit-learn

Biblioteket kører runderne for dig (køres ikke i appen). Læg skaleringen i en pipeline, så den læres igen i hvert fold.

```python
from sklearn.model_selection import cross_val_score
from sklearn.neighbors import KNeighborsClassifier

X = [[i] for i in range(10)]
y = [0, 0, 0, 0, 0, 1, 1, 1, 1, 1]
scores = cross_val_score(KNeighborsClassifier(n_neighbors=3), X, y, cv=5)
print(len(scores))    # 5
```

?> Hvorfor lære skaleringen inde i hvert fold?
- Det kører hurtigere
+ Så det fold, der testes, ikke påvirker skaleringen
- Folds har brug for forskellige enheder
hint: Testfoldet skal være uset.
why: En skalering, der er tilpasset alle data, bærer viden fra testfoldet med ind i træningen.
