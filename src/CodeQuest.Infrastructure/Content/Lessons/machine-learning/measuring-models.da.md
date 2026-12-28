## Når accuracy vildleder

**Accuracy** er andelen af forudsigelser, der er rigtige. Den er let at aflæse, og den er let at blive narret af.

Sig, at 10 ud af 100 mails er spam. Denne "model" kigger aldrig på mailen:

```python
actual = ["spam"] * 10 + ["ham"] * 90      # det rigtige svar
predicted = ["ham"] * 100                  # "ham" betyder ikke spam

correct = sum(a == p for a, p in zip(actual, predicted))
print(f"{correct / len(actual):.2f}")    # 0.90
```

Den får 90 % rigtige og fanger slet ingen spam. Når den ene klasse er meget sjældnere end den anden (**ubalancerede** data), fortæller accuracy mest om den almindelige klasse.

?> Kun 1 ud af 100 overførsler er svindel. En model svarer altid "ikke svindel". Hvad er dens accuracy?
- 1%
- 50%
+ 99%
- 0%
hint: Tæl, hvor mange af 100 svar der er rigtige.
why: Den har ret i alle 99 ærlige overførsler og tager fejl ved den ene svindel, altså 99 %, selvom den er ubrugelig til at finde svindel.

## Confusion matrix

Vil du se, *hvordan* en model tager fejl, så vælg den klasse, du leder efter, og kald den **positiv** (her: spam). Så havner hver forudsigelse i en af fire kasser:

| | forudsagt spam | forudsagt ikke spam |
|---|---|---|
| **er spam** | sand positiv (TP) | falsk negativ (FN) |
| **er ikke spam** | falsk positiv (FP) | sand negativ (TN) |

Det sidste ord er det, modellen sagde. Det første siger, om den havde ret.

```python
actual    = [1, 1, 1, 0, 0, 0, 0, 0]   # 1 = spam
predicted = [1, 1, 0, 1, 0, 0, 0, 0]

pairs = list(zip(actual, predicted))
tp = pairs.count((1, 1))
fn = pairs.count((1, 0))
fp = pairs.count((0, 1))
tn = pairs.count((0, 0))
print(tp, fn, fp, tn)    # 2 1 1 4
```

?> En rigtig mail fra din chef ender i spammappen. Hvilken kasse er det?
- Sand positiv
+ Falsk positiv
- Falsk negativ
- Sand negativ
hint: Hvad sagde modellen, og havde den ret?
why: Modellen sagde "spam" (positiv), og det var forkert (falsk): en falsk positiv.

## Precision og recall

To spørgsmål er vigtige for den positive klasse:

- **Precision**: hvor meget af det, modellen markerede, var faktisk spam? `TP / (TP + FP)`
- **Recall**: hvor meget af al den rigtige spam fangede modellen? `TP / (TP + FN)`

Et filter testes på 100 mails og giver TP = 8, FN = 2, FP = 4, TN = 86:

```python
tp, fn, fp, tn = 8, 2, 4, 86

accuracy = (tp + tn) / (tp + tn + fp + fn)
precision = tp / (tp + fp)
recall = tp / (tp + fn)
print(f"{accuracy:.2f} {precision:.2f} {recall:.2f}")    # 0.94 0.67 0.80
```

Siger modellen aldrig "positiv", er `TP + FP` lig med 0, og precision ville dividere med nul. Din kode må selv bestemme, hvad der så skal vises, ofte 0.

?> En test må ikke overse syge patienter, heller ikke selvom nogle raske bliver undersøgt en ekstra gang. Hvilket tal betyder mest?
- Precision
+ Recall
- Antallet af sande negative
- Antallet af raske patienter
hint: En overset syg patient er en falsk negativ. Hvilken formel indeholder FN?
why: Recall er TP / (TP + FN), så den falder, hver gang en syg patient bliver overset.

## Afvejningen

Mange modeller giver en score, og du vælger den **threshold** (tærskel), hvorfra svaret er "positiv". Flytter du den, bytter du den ene slags fejl for den anden:

```python
scores = [0.95, 0.90, 0.75, 0.60, 0.55, 0.40, 0.35, 0.10]
actual = [1, 1, 1, 0, 1, 0, 1, 0]

for threshold in (0.3, 0.5, 0.8):
    predicted = [int(s >= threshold) for s in scores]
    tp = sum(a == 1 and p == 1 for a, p in zip(actual, predicted))
    print(threshold, f"{tp / sum(predicted):.2f} {tp / sum(actual):.2f}")
```

```text
0.3 0.71 1.00
0.5 0.80 0.80
0.8 1.00 0.40
```

Kolonnerne er threshold, precision og recall. En højere threshold gør modellen mere forsigtig. **F1-scoren**, `2 * precision * recall / (precision + recall)`, samler de to til ét tal, som er lavt, hvis bare et af dem er lavt.

I rigtige projekter tæller scikit-learn for dig (det køres ikke i appen). Dens matrix har den sande klasse i rækkerne, så med labels 0 og 1 står der `[[TN, FP], [FN, TP]]`:

```python
from sklearn.metrics import confusion_matrix, precision_score, recall_score

actual = [1, 1, 1, 0, 0, 0, 0, 0]
predicted = [1, 1, 0, 1, 0, 0, 0, 0]
print(confusion_matrix(actual, predicted))    # [[4 1]
                                              #  [1 2]]
print(precision_score(actual, predicted))     # 0.6666666666666666
print(recall_score(actual, predicted))        # 0.6666666666666666
```

?> Du hæver thresholden i et spamfilter. Hvad sker der typisk?
+ Færre rigtige mails bliver markeret, men mere spam slipper igennem
- Både precision og recall stiger altid
- Modellen skal trænes forfra
- Recall stiger, og precision falder
hint: Med en højere threshold siger filteret sjældnere "spam".
why: Når filteret sjældnere siger "spam", giver det typisk færre falske positive og flere falske negative. Recall kan ikke stige, og selve modellen er uændret.
