## Summer uden at miste rækker

En **vinduesfunktion** regner på tværs af beslægtede rækker, men beholder alle rækker. `OVER ()` betyder hen over dem alle:

```sql
SELECT name, gold, SUM(gold) OVER () AS total FROM heroes;
```

Sammenlign med `SUM(gold)` alene, som klapper tabellen sammen til én række.

?> Fem helte. Hvor mange rækker giver forespørgslen ovenfor?
+ 5
- 1
- 25
hint: Vinduet beholder rækkerne.
why: Hver række viser også totalen.

## Rangér inden for grupper

`PARTITION BY` starter beregningen forfra for hver gruppe, og `ORDER BY` inde i `OVER` bestemmer rækkefølgen:

```sql
SELECT name, class,
  RANK() OVER (PARTITION BY class ORDER BY level DESC) AS place
FROM heroes;
```

`ROW_NUMBER` nummererer 1, 2, 3, også ved lighed. `RANK` giver lige rækker samme plads og springer derefter over (1, 1, 3). `DENSE_RANK` springer ikke over (1, 1, 2).

?> Niveauerne 9, 9 og 7. Hvad giver `RANK`?
+ 1, 1, 3
- 1, 2, 3
- 1, 1, 2
hint: `RANK` efterlader et hul efter lighed.
why: To deler førstepladsen, så den næste bliver nummer tre.

## Løbende summer

Med `ORDER BY` i `OVER` lægger `SUM` sammen fra første række til den aktuelle:

```sql
SELECT day, coins,
  SUM(coins) OVER (ORDER BY day) AS running
FROM takings;
```

Rækker med samme værdi i sorteringskolonnen lægges til samtidig, så sortér efter noget unikt.

?> Indtægterne er 5, 10 og 2 på dag 1, 2 og 3. Hvad er den løbende sum på dag 3?
+ 17
- 2
- 15
hint: Læg alt sammen til og med den dag.
why: 5 + 10 + 2.
