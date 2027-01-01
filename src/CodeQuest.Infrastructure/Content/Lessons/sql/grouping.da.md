## Opgørelser pr. gruppe

`GROUP BY` deler rækkerne i grupper med samme værdi, og aggregaterne kører én gang for hver gruppe:

```sql
SELECT class, COUNT(*), MAX(level)
FROM heroes
GROUP BY class
ORDER BY class;
```

Vælg de grupperede kolonner og aggregater. SQLite lader dig også vælge andre kolonner, men deres værdi kommer fra en række, du som regel ikke kan regne med (SQLite gør en undtagelse ved et enkelt `MIN` eller `MAX`), og de fleste databaser afviser det.

?> Helte fra tre klasser. Hvor mange rækker giver en forespørgsel med `GROUP BY class`?
+ Tre
- Én
- Én pr. helt
hint: Én række for hver gruppe.
why: Hver klasse bliver til én række.

## Filtrér grupper med HAVING

`WHERE` filtrerer rækker **før** grupperingen. `HAVING` filtrerer grupper **bagefter**, så den kan bruge aggregater:

```sql
SELECT class, COUNT(*) FROM heroes
WHERE level > 2
GROUP BY class
HAVING COUNT(*) >= 2;
```

?> Hvor skriver du `SUM(gold) > 100`?
+ I `HAVING`
- I `WHERE`
- I `FROM`
hint: Summen findes først, når grupperne er dannet.
why: `WHERE` kan ikke bruge aggregater.

## Rækkefølgen af delene

Skriv dem som `SELECT`, `FROM`, `WHERE`, `GROUP BY`, `HAVING`, `ORDER BY`, `LIMIT`. Databasen arbejder sig nogenlunde igennem dem som `FROM`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `ORDER BY`, `LIMIT`.

?> Hvilken del kører først?
+ `WHERE`, før `GROUP BY`
- `ORDER BY`, før `WHERE`
- `HAVING`, før `GROUP BY`
hint: Rækker filtreres og grupperes derefter.
why: Kun de rækker, der slipper gennem `WHERE`, bliver grupperet.
