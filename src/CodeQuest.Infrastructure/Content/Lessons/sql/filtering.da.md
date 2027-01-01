## Behold kun nogle rækker

`WHERE` beholder de rækker, hvor en betingelse er sand. Sammenlign med `=`, `<>` (ikke lig med), `<`, `<=`, `>` og `>=`. Tekst står i **enkelte anførselstegn**.

```sql
SELECT name FROM heroes WHERE level >= 10;
SELECT name FROM heroes WHERE class = 'Mage';
```

?> Hvilken betingelse finder helte, som ikke er rogues?
+ `class <> 'Rogue'`
- `class == not 'Rogue'`
- `class > 'Rogue'`
hint: Find tegnet for "ikke lig med".
why: `<>` betyder ikke lig med. SQLite accepterer også `!=`.

## Kombinér betingelser

`AND` kræver, at begge sider er sande, `OR` kræver én af dem, og `NOT` vender en betingelse om. `AND` binder stærkere end `OR`, så brug parenteser, når du blander dem:

```sql
SELECT name FROM heroes
WHERE (class = 'Mage' OR class = 'Rogue') AND level > 5;
```

?> Hvad betyder `a OR b AND c` uden parenteser?
+ `a OR (b AND c)`
- `(a OR b) AND c`
- Det er en fejl
hint: `AND` kommer først.
why: `AND` bliver regnet ud før `OR`.

## Praktiske genveje

`IN` tjekker en liste, `BETWEEN` et interval med begge ender med, og `LIKE` et tekstmønster, hvor `%` står for vilkårlig tekst og `_` for ét tegn. I SQLite skelner `LIKE` ikke mellem store og små bogstaver for bogstaverne A til Z.

```sql
SELECT name FROM heroes WHERE class IN ('Mage', 'Rogue');
SELECT name FROM heroes WHERE level BETWEEN 5 AND 10;
SELECT name FROM heroes WHERE name LIKE 'A%';
```

?> Hvilke navne passer til `LIKE '_o%'`?
+ Navne, hvor andet bogstav er o
- Navne, der starter med o
- Navne, der indeholder `_o`
hint: `_` er præcis ét tegn.
why: Ét tegn, så et o og derefter hvad som helst.
