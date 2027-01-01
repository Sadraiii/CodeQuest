## Sortér efter mere end én kolonne

`ORDER BY` kan tage flere kolonner. Den næste afgør kun noget, hvor den første er ens, og hver kan have sin egen retning:

```sql
SELECT name, class, level FROM heroes
ORDER BY class ASC, level DESC;
```

?> Hvad sker der her med to mages på forskellige niveauer?
+ Det højeste niveau kommer først
- Det laveste niveau kommer først
- Rækkefølgen er tilfældig
hint: Den anden kolonne sorteres `DESC`.
why: Samme klasse, så niveauet afgør det, højest først.

## Kun de øverste

`LIMIT` begrænser, hvor mange rækker du får. `OFFSET` springer rækker over først, hvilket er praktisk til sideinddeling:

```sql
SELECT name, gold FROM heroes ORDER BY gold DESC LIMIT 3;
SELECT name, gold FROM heroes ORDER BY gold DESC LIMIT 3 OFFSET 3;
```

Brug `LIMIT` sammen med `ORDER BY`. Uden en rækkefølge betyder "de første 3" ingenting.

?> Sæt forespørgslen i rækkefølge: de tre rigeste helte.
```order
SELECT name, gold
FROM heroes
ORDER BY gold DESC
LIMIT 3;
```
hint: SQL-leddene har en fast rækkefølge, og du kan først skære listen til, når den er sorteret.
why: `SELECT`, så `FROM`, så `ORDER BY` og `LIMIT` til sidst, så den beholder toppen af de sorterede rækker.

## Fjern gentagelser

`DISTINCT` fjerner rækker, der er magen til en tidligere:

```sql
SELECT DISTINCT class FROM heroes ORDER BY class;
```

?> Seks helte: fire mages og to bards. Hvor mange rækker giver forespørgslen ovenfor?
+ 2
- 6
- 4
hint: Hver forskellig klasse én gang.
why: `DISTINCT` beholder én række for hver forskellig værdi.
