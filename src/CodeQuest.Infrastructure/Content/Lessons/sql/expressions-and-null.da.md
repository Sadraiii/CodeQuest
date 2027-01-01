## Regn i en forespørgsel

En kolonne i `SELECT` kan være et hvilket som helst udtryk. `||` sætter tekst sammen. To heltal divideret giver et heltal, så gang med `1.0`, når du skal bruge decimaler:

```sql
SELECT name || ' the ' || class FROM heroes;
SELECT 7 / 2;          -- 3
SELECT 7 * 1.0 / 2;    -- 3.5
```

?> Hvad giver `SELECT 9 / 4;` i SQLite?
+ 2
- 2.25
- 3
hint: Begge tal er heltal.
why: Heltalsdivision smider resten væk.

## NULL betyder ukendt

`NULL` markerer en manglende værdi. En sammenligning med `NULL` er hverken sand eller falsk, så `WHERE` fjerner rækken. Test med `IS NULL` og `IS NOT NULL`:

```sql
SELECT name FROM heroes WHERE guild IS NULL;
```

`COALESCE` returnerer sin første værdi, der ikke er `NULL`:

```sql
SELECT name, COALESCE(guild, 'none') FROM heroes;
```

?> Hvad finder helte uden et laug?
+ `WHERE guild IS NULL`
- `WHERE guild = NULL`
- `WHERE guild = ''`
hint: `=` matcher aldrig `NULL`.
why: Kun `IS NULL` spørger, om en værdi mangler.

## Vælg med CASE

`CASE` vælger en værdi ved at teste betingelser i rækkefølge. Den første sande vinder:

```sql
SELECT name,
  CASE WHEN level >= 10 THEN 'veteran'
       WHEN level >= 5 THEN 'regular'
       ELSE 'rookie' END AS rank
FROM heroes;
```

?> Hvilken rank får en helt på niveau 12 her?
+ veteran
- regular
- begge
hint: Den første sande betingelse afgør det.
why: `level >= 10` tjekkes først, og resten springes over.
