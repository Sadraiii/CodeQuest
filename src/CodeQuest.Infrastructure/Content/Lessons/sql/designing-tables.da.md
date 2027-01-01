## Opret en tabel

`CREATE TABLE` navngiver tabellen og dens kolonner, hver med en type:

```sql
CREATE TABLE guilds (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL UNIQUE,
  city TEXT
);
```

I SQLite får en `INTEGER PRIMARY KEY` selv et nummer, når du udelader den. SQLite tager let på typer, medmindre tabellen er erklæret `STRICT`; de fleste databaser er strenge.

?> Hvilken kolonne ovenfor må være tom?
+ `city`
- `name`
- Dem alle
hint: Kig efter `NOT NULL`.
why: `name` skal have en værdi, og `id` udfyldes for dig.

## Regler, som databasen håndhæver

**Constraints** afviser dårlige data: `NOT NULL`, `UNIQUE`, `CHECK (...)` og `DEFAULT` til en reserveværdi.

```sql
CREATE TABLE heroes (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  level INTEGER NOT NULL DEFAULT 1 CHECK (level >= 1),
  guild_id INTEGER REFERENCES guilds(id)
);
```

?> At indsætte en helt på niveau 0 giver:
+ En fejl fra `CHECK`
- Niveau 1
- Et `NULL`-niveau
hint: Reglen siger mindst 1.
why: En constraint afviser rækken. Standardværdien bruges kun, når der ingen værdi er.

## Fremmednøgler og ét faktum ét sted

`REFERENCES` laver en fremmednøgle: et `guild_id` skal matche et laug, der findes. SQLite tjekker det kun efter `PRAGMA foreign_keys = ON`. At holde hvert faktum ét sted, kaldet **normalisering**, betyder, at et laugs by gemmes én gang og ikke i hver helterække.

?> Hvorfor gemme laugets by kun i `guilds`?
+ Så den ikke kan være forskellig fra række til række
- Fordi helte ikke kan have tekst
- For at gøre tabellerne bredere
hint: Tænk på at ændre den.
why: Én kopi betyder én opdatering og ingen modsigelser.
