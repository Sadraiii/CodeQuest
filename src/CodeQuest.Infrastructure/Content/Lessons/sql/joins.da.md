## To tabeller, ét svar

Data, der hører sammen, er delt mellem tabeller. Hver helt gemmer et `guild_id`, der peger på `id` for en række i `guilds`. Et **join** sætter de rækker, der passer sammen, side om side:

```sql
SELECT heroes.name, guilds.name
FROM heroes
JOIN guilds ON guilds.id = heroes.guild_id;
```

`id` er **primærnøglen**, som identificerer en række. `guild_id` er en **fremmednøgle**, som henviser til den.

?> Gør forespørgslen færdig, der viser hver helt ved siden af sit laug.
```fill
SELECT heroes.name, guilds.name
FROM heroes
«JOIN» guilds «ON» guilds.id = heroes.«guild_id»;
```
decoy: WHERE
decoy: UNION
decoy: name
hint: Nævn den anden tabel, og sig så, hvilke rækker der hører sammen.
why: `JOIN` henter den anden tabel, og `ON` matcher dens `id` med heltens `guild_id`.

## Korte navne

Giv tabeller korte **aliasser**, så du skriver mindre, og det er tydeligt, hvilken kolonne der er hvilken:

```sql
SELECT h.name, g.name
FROM heroes AS h
JOIN guilds AS g ON g.id = h.guild_id
WHERE g.city = 'Aarhus';
```

Et almindeligt `JOIN` er et **inner join**: en helt uden et matchende laug udelades.

?> En helt har `guild_id` lig `NULL`. Er helten med i resultatet af et inner join?
+ Nej
- Ja, med et tomt laug
- Ja, én gang for hvert laug
hint: `NULL` matcher ingenting.
why: Et inner join beholder kun par, der matcher.

## Glemmer du betingelsen

Uden en regel får du hver helt parret med hvert laug, **det kartesiske produkt**:

```sql
SELECT * FROM heroes, guilds;   -- eller CROSS JOIN
```

Ti helte og tre laug giver 30 rækker. Med store tabeller bliver det enormt, så tjek, at hvert join har en betingelse.

?> 100 helte i et cross join med 100 laug. Hvor mange rækker?
+ 10.000
- 200
- 100
hint: Alle par.
why: 100 gange 100.
