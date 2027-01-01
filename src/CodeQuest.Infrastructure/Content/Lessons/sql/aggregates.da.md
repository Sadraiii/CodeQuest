## Ét svar fra mange rækker

**Aggregatfunktioner** læser mange rækker og giver én værdi: `COUNT`, `SUM`, `AVG`, `MIN` og `MAX`.

```sql
SELECT COUNT(*), MAX(level), SUM(gold) FROM heroes;
```

?> Hvor mange rækker returnerer `SELECT COUNT(*) FROM heroes;`?
+ Én
- Én pr. helt
- Ingen
hint: Et aggregat presser rækkerne sammen.
why: Alle rækkerne bliver til en enkelt resultatrække.

## Optælling og NULL

`COUNT(*)` tæller rækker. `COUNT(kolonne)` tæller kun rækker, hvor kolonnen ikke er `NULL`, og `COUNT(DISTINCT kolonne)` tæller forskellige værdier.

```sql
SELECT COUNT(*), COUNT(guild), COUNT(DISTINCT guild) FROM heroes;
```

De andre aggregater springer også `NULL` over.

?> Fem helte, to uden laug. Hvad er `COUNT(guild)`?
+ 3
- 5
- 2
hint: Manglende værdier tælles ikke med.
why: Kun de tre rækker med et laug tæller.

## Filtrér først, læg så sammen

`WHERE` kører før aggregatet, så du kan opgøre kun nogle rækker. `ROUND(x, 1)` beholder én decimal. Uden nogen rækker giver `SUM` `NULL`, og `COUNT` giver 0:

```sql
SELECT ROUND(AVG(level), 1) FROM heroes WHERE class = 'Mage';
```

?> Hvad er `SUM(gold)`, når ingen række matcher?
+ `NULL`
- 0
- En fejl
hint: Der er intet at lægge sammen.
why: `SUM` af ingen værdier er `NULL`. `COALESCE(SUM(gold), 0)` gør det til 0.
