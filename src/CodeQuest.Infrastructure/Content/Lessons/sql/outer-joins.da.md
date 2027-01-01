## Behold de ensomme rækker

Et `LEFT JOIN` beholder **alle rækker i den venstre tabel**. Hvor intet passer til højre, er den højre sides kolonner `NULL`:

```sql
SELECT h.name, g.name
FROM heroes AS h
LEFT JOIN guilds AS g ON g.id = h.guild_id;
```

?> En helt uden laug optræder i dette resultat som:
+ En række, hvor laugets navn er `NULL`
- Ingenting, helten udelades
- En række for hvert laug
hint: Alle venstre rækker bliver.
why: Den manglende side udfyldes med `NULL`.

## Find det, der mangler

Behold kun de rækker, hvor højre side blev tom, for at finde det, der ikke har en makker:

```sql
SELECT g.name
FROM guilds AS g
LEFT JOIN heroes AS h ON h.guild_id = g.id
WHERE h.id IS NULL;
```

?> Hvad viser den forespørgsel?
+ Laug uden helte
- Helte uden laug
- Alle laug
hint: Den venstre tabel er `guilds`.
why: Et laug uden helte får `NULL` i `h.id`.

## Tæl, også når der er nul

Gruppering efter et left join kan tælle til nul. Tæl en kolonne fra den højre tabel, for `COUNT(*)` ville tælle den tomme række som 1:

```sql
SELECT g.name, COUNT(h.id)
FROM guilds AS g
LEFT JOIN heroes AS h ON h.guild_id = g.id
GROUP BY g.id;
```

Betingelser på den højre tabel hører til i `ON`. I `WHERE` ville de smide `NULL`-rækkerne væk.

?> Hvad giver 0 for et tomt laug?
+ `COUNT(h.id)`
- `COUNT(*)`
- `COUNT(g.id)`
hint: Hvilken kolonne er `NULL` for et tomt laug?
why: `COUNT` springer `NULL` over, og kun `h.id` er `NULL` der.
