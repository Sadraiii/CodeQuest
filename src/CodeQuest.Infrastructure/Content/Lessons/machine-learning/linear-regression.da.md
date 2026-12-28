## En linje som model

**Regression** betyder, at man forudsiger et tal: en pris, en temperatur, en karakter i point. Den simpleste regressionsmodel er en ret linje:

```python
def predict(x, slope, intercept):
    return slope * x + intercept

print(f"{predict(3, 4, 50):.1f}")   # 62.0
```

Her er `x` vores feature (for eksempel antal læste timer), og resultatet er den forudsagte label (antal point). **Hældningen** (`slope`) fortæller, hvor meget forudsigelsen ændrer sig, når `x` vokser med 1. **Skæringen** (`intercept`) er forudsigelsen, når `x` er 0. De to tal er alt, modellen ved. At træne den er at vælge dem.

?> Med `slope = 5` og `intercept = 40`, hvad forudsiger modellen for `x = 6`?
- `45`
+ `70`
- `270`
hint: Gang først, og læg så til.
why: `5 * 6 + 40` giver `70`.

## Hvor forkert er linjen?

For hvert eksempel er **residualet** den sande værdi minus den forudsagte. Vil du bedømme hele linjen, kvadrerer du residualerne og tager gennemsnittet. Det kaldes **mean squared error** (MSE), den gennemsnitlige kvadrerede fejl.

```python
xs = [1, 2, 3, 4, 5]
ys = [52, 55, 61, 64, 68]

def mse(slope, intercept):
    errors = [y - (slope * x + intercept) for x, y in zip(xs, ys)]
    return sum(e * e for e in errors) / len(errors)

print(f"{mse(5, 45):.2f}")       # 2.00
print(f"{mse(4.1, 47.7):.2f}")   # 0.38
```

Den anden linje har den mindste MSE, så den passer bedre til punkterne. Kvadreringen gør to ting: positive og negative fejl kan ikke ophæve hinanden, og én stor fejl koster meget mere end flere små.

Kvadratroden af MSE hedder **RMSE** og har samme enhed som `y`. En RMSE på 0,62 betyder, at linjen typisk rammer cirka 0,62 point ved siden af.

?> To residualer er `3` og `-3`. Hvad er MSE?
- `0`
- `3`
+ `9`
hint: Kvadrér hvert residual, før du tager gennemsnittet.
why: Begge kvadrater er `9`, så gennemsnittet er `9`.

## Find den bedste linje

For en linje med én feature findes der en formel for den hældning og skæring, der giver den lavest mulige MSE. Den kaldes **mindste kvadraters metode**.

```python
def fit(xs, ys):
    mean_x = sum(xs) / len(xs)
    mean_y = sum(ys) / len(ys)
    top = sum((x - mean_x) * (y - mean_y) for x, y in zip(xs, ys))
    bottom = sum((x - mean_x) ** 2 for x in xs)
    slope = top / bottom
    intercept = mean_y - slope * mean_x
    return slope, intercept

slope, intercept = fit([1, 2, 3, 4, 5], [52, 55, 61, 64, 68])
print(f"{slope:.2f} {intercept:.2f}")   # 4.10 47.70
```

`top` er positiv, når `x` og `y` har det med at vokse sammen, og negativ, når den ene falder, mens den anden vokser. Udregningen af `intercept` sørger for, at linjen går gennem gennemsnitspunktet `(mean_x, mean_y)`.

Formlen kræver mindst to forskellige `x`-værdier. Er de alle ens, bliver `bottom` nul.

?> Når `x` vokser, har `y` det med at falde. Hvilket fortegn får hældningen?
- Positivt
+ Negativt
- Den er altid nul
hint: Forestil dig linjen gennem punkterne.
why: En linje, der falder fra venstre mod højre, har negativ hældning.

## Det samme i scikit-learn

Biblioteker gør det for dig, også med mange features på én gang. Dette eksempel bliver ikke kørt i appen, for appen har ikke scikit-learn:

```python
from sklearn.linear_model import LinearRegression

model = LinearRegression()
model.fit([[1], [2], [3], [4], [5]], [52, 55, 61, 64, 68])
print(f"{model.coef_[0]:.2f} {model.intercept_:.2f}")   # 4.10 47.70
print(f"{model.predict([[6]])[0]:.2f}")                 # 72.30
```

Hvert eksempel er sin egen liste af features, og derfor er `X` en liste af lister. Pas på med forudsigelser langt uden for træningsdata: linjen fortsætter i det uendelige, også dér hvor rigtige resultater stopper ved 100 point.

?> Hvorfor skrives `X` som `[[1], [2], [3], [4], [5]]` og ikke som `[1, 2, 3, 4, 5]`?
+ Hvert eksempel er en liste af sine features, også når der kun er én
- De inderste klammer gør tallene til floats
- scikit-learn tæller eksemplerne ud fra klammerne og ser bort fra tallene
hint: Hvordan ville ét eksempel se ud, hvis det både havde læsetimer og sovetimer?
why: `X` har én række pr. eksempel og én kolonne pr. feature. Med én feature er hver række en liste med ét tal.
