## En forespørgsel inde i en forespørgsel

En **underforespørgsel** i parentes kan levere en værdi til den ydre forespørgsel:

```sql
SELECT name FROM heroes
WHERE level > (SELECT AVG(level) FROM heroes);
```

Den indre forespørgsel giver ét tal, og den ydre sammenligner med det.

?> Hvorfor ikke skrive `WHERE level > AVG(level)`?
+ `WHERE` kan ikke bruge et aggregat direkte
- `AVG` findes ikke
- Det ville sortere rækkerne
hint: `WHERE` ser på én række ad gangen.
why: Gennemsnittet kræver alle rækker, så det får sin egen forespørgsel.

## IN og EXISTS

En underforespørgsel kan give en liste til `IN`, og `EXISTS` spørger, om den overhovedet finder en række:

```sql
SELECT name FROM guilds
WHERE id IN (SELECT guild_id FROM heroes WHERE level >= 10);

SELECT name FROM guilds AS g
WHERE NOT EXISTS (SELECT 1 FROM heroes AS h WHERE h.guild_id = g.id);
```

Pas på med `NOT IN`: indeholder listen et `NULL`, slipper ingen række igennem. `NOT EXISTS` har ikke den fælde.

?> Listen i `NOT IN` indeholder et `NULL`. Hvad får du?
+ Ingen rækker
- Alle rækker
- En fejl
hint: Er `5 <> NULL` sand?
why: Enhver sammenligning med `NULL` er ukendt, så intet er med sikkerhed uden for listen.

## Giv den et navn med WITH

Et **common table expression** navngiver en forespørgsel, så du kan bruge den som en tabel:

```sql
WITH strong AS (
  SELECT guild_id, COUNT(*) AS n FROM heroes
  WHERE level >= 10 GROUP BY guild_id
)
SELECT g.name, s.n FROM guilds AS g
JOIN strong AS s ON s.guild_id = g.id;
```

?> Hvor længe findes `strong`?
+ Kun mens denne ene sætning kører
- Til databasen lukkes
- For altid, som en ny tabel
hint: Det er et navn for en forespørgsel, ikke en tabel.
why: Et CTE lever i én sætning.
