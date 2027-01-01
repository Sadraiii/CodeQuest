## Tabeller og spørgsmål

En **database** gemmer data i **tabeller**. En tabel har navngivne **kolonner** og et vilkårligt antal **rækker**. **SQL** er sproget, du bruger til at stille en database spørgsmål og ændre dens data. Denne region bruger **SQLites** dialekt, som i det grundlæggende ligger tæt på SQL-standarden.

```sql
SELECT name, level FROM heroes;
```

`SELECT` angiver de kolonner, du vil have, `FROM` navngiver tabellen, og `;` afslutter sætningen. Nøgleord skelner ikke mellem store og små bogstaver, men med store bogstaver er en forespørgsel lettere at læse.

?> Hvad giver `SELECT name FROM heroes;` tilbage?
+ Kolonnen name, én linje pr. række
- Kun den første helts navn
- Hele tabellen
hint: Du nævnte én kolonne og ingen betingelse.
why: Uden en betingelse kommer alle rækker med, men kun de kolonner, du bad om.

## Alle kolonner eller nye navne

`*` betyder alle kolonner. `AS` giver en kolonne et nyt navn i resultatet:

```sql
SELECT * FROM heroes;
SELECT name AS hero, gold * 2 AS double_gold FROM heroes;
```

En forespørgsel ændrer aldrig tabellen. Den bygger kun et resultat, du kan se.

?> Hvilken forespørgsel viser alle kolonner i `guilds`?
+ `SELECT * FROM guilds;`
- `SELECT ALL guilds;`
- `SELECT guilds FROM *;`
hint: Ét tegn står for alle kolonner.
why: `*` er en forkortelse for alle kolonner.

## Bed om en rækkefølge

En tabel har **ingen indbygget rækkefølge**. Hvis rækkefølgen betyder noget, så sig det med `ORDER BY`. Tilføj `DESC` for at få de største først:

```sql
SELECT name, level FROM heroes ORDER BY level DESC;
```

?> Du vil have navnene fra A til Z. Hvad tilføjer du?
+ `ORDER BY name`
- `SORT name`
- Ingenting, SQL sorterer selv
hint: Rækkefølgen er aldrig garanteret, medmindre du beder om den.
why: `ORDER BY name` sorterer efter navn, stigende som standard.
