## Indekser gør søgninger hurtige

Uden hjælp læser databasen alle rækker for at finde et match. Et **indeks** er en sorteret opslagsstruktur på en eller flere kolonner:

```sql
CREATE INDEX idx_heroes_name ON heroes (name);
```

Med flere kolonner sætter du den kolonne, du søger på, først, og derefter den, du sorterer efter. Indekser gør søgning og sortering hurtigere, men fylder og gør indsættelser og opdateringer lidt langsommere. Primærnøgler og `UNIQUE`-kolonner har allerede et indeks.

?> Hvorfor ikke indeksere alle kolonner?
+ Hvert indeks koster plads og gør skrivninger langsommere
- Indekser ændrer resultaterne
- SQLite tillader kun ét
hint: Indekset skal holdes ajour.
why: Hver ændring i tabellen ændrer også dens indekser.

## Spørg databasen hvordan

`EXPLAIN QUERY PLAN` viser, hvordan SQLite vil køre en forespørgsel. `SCAN` betyder at læse det hele igennem, og `SEARCH ... USING INDEX` betyder at springe til rækkerne:

```sql
EXPLAIN QUERY PLAN SELECT * FROM heroes WHERE name = 'Ada';
```

Den præcise ordlyd varierer mellem versioner, så læs den, men regn ikke med den.

?> Hvilket ord fortæller, at et indeks blev brugt til at finde rækkerne?
+ `SEARCH`
- `SCAN`
- `SORT`
hint: At læse det hele er det andet ord.
why: `SEARCH ... USING INDEX` går direkte til de matchende rækker.

## Lim aldrig input ind i SQL

Hvis et program bygger en forespørgsel ved at sætte tekst sammen, kan en bruger skrive sin egen SQL. Det er **SQL injection**:

```python
# Farligt
db.execute("SELECT * FROM heroes WHERE name = '" + name + "'")
# Sikkert: værdien sendes for sig
db.execute("SELECT * FROM heroes WHERE name = ?", (name,))
```

En **parameter** behandles altid kun som en værdi.

?> Hvad beskytter mod SQL injection?
+ Parametre
- At skjule tabelnavnene
- Nøgleord med store bogstaver
hint: Hold data adskilt fra kommandoen.
why: Databasen læser aldrig en parameter som SQL.
