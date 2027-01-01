## Vend spørgsmålet om

Du vil kende P(spam givet ordene). Det er nemmere at tælle P(ordene givet spam) i gamle mails. **Bayes' regel** binder dem sammen.

```python
p_spam = 0.2
p_free_spam = 0.5
p_free_ham = 0.05

spam = p_spam * p_free_spam            # 0.1
ham = (1 - p_spam) * p_free_ham        # 0.04
print(round(spam / (spam + ham), 2))   # 0.71
```

?> Kun 20 % af alle mails er spam, men en besked med "free" er spam med 71 % sandsynlighed. Hvorfor?
+ "free" er ti gange mere almindeligt i spam end i normale mails
- De fleste mails indeholder "free"
- De 20 % fra start bliver ignoreret
hint: Sammenlign 0,5 med 0,05.
why: Beviset er stærkt nok til at flytte en lav sandsynlighed fra start langt opad.

## Det naive

Med mange ord ganger **naive Bayes** én sandsynlighed pr. ord, som om ordene ikke afhang af hinanden, når klassen er kendt. Det er sjældent sandt, og alligevel rangerer den klasserne godt.

?> Hvad antager "naive"?
- At alle ord er lige almindelige
+ At ordene er uafhængige af hinanden, når man kender klassen
- At der kun er to klasser
hint: Hvorfor kan sandsynlighederne bare ganges sammen?
why: At gange sandsynligheder er kun præcist for uafhængige hændelser.

## Nuller og bittesmå tal

Et ord, der aldrig er set i spam, ville gøre hele produktet til nul. **Laplace smoothing** lægger én til hver optælling. At gange mange små tal kan også ende i nul, så læg i stedet deres logaritmer sammen.

```python
import math

count = {"spam": 0, "ham": 3}
total, vocab = 10, 5
print((count["spam"] + 1) / (total + vocab))     # 0.06666666666666667
print(1e-200 * 1e-200)                           # 0.0
print(round(math.log(1e-200) * 2, 1))            # -921.0
```

?> Hvorfor lægge logaritmer sammen i stedet for at gange sandsynligheder?
- Logaritmer er mere præcise for store tal
+ Produktet af mange små tal bliver for lille til en float
- Så behøver man ikke smoothing
hint: Se på den anden linje i outputtet.
why: En float runder et meget lille produkt til nul. Summen af logaritmer bevarer rækkefølgen mellem klasserne.

## I scikit-learn

```python
from sklearn.naive_bayes import MultinomialNB

X = [[2, 0], [3, 0], [0, 2], [0, 3]]      # counts of two words
y = ["spam", "spam", "ham", "ham"]
model = MultinomialNB(alpha=1.0).fit(X, y)
print(model.predict([[1, 0]]))            # ['spam']
```

Det køres ikke i appen. `alpha=1.0` er den samme "læg én til" som ovenfor.

?> Hvad styrer `alpha` her?
+ Hvor meget der lægges til hver optælling
- Antallet af klasser
- Hvor hurtigt modellen lærer
hint: Du lagde selv én til i hånden.
why: En større alpha trækker alle ordenes sandsynligheder tættere på hinanden.
