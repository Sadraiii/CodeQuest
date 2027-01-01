## Tilføj rækker

`INSERT` tilføjer rækker. Nævn kolonnerne, og giv så værdierne i samme rækkefølge:

```sql
INSERT INTO heroes (name, class, level) VALUES ('Nia', 'Bard', 1);
```

En kolonne, du udelader, får sin standardværdi eller `NULL`, hvis den ingen har. En `INTEGER PRIMARY KEY` som `id` får selv det næste nummer.

?> Hvad sker der med en kolonne, du ikke nævner?
+ Den får sin standardværdi eller `NULL`
- Indsættelsen fejler altid
- Den kopierer rækken ovenfor
hint: Hver kolonne skal have noget.
why: Standardværdien bruges. En `NOT NULL`-kolonne uden standardværdi får indsættelsen til at fejle.

## Ændr og fjern

`UPDATE` ændrer rækker, og `DELETE` fjerner dem. **`WHERE` afgør hvilke.** Udelader du den, rammes alle rækker:

```sql
UPDATE heroes SET gold = gold + 10 WHERE class = 'Bard';
DELETE FROM heroes WHERE level < 2;
```

En god vane er at køre den samme `WHERE` i en `SELECT` først.

?> Hvad gør `DELETE FROM heroes;`?
+ Fjerner alle rækker
- Fjerner tabellen
- Ingenting
hint: Der er ingen `WHERE`.
why: Alle rækker forsvinder. Den tomme tabel bliver.

## Alt eller intet

En **transaktion** samler sætninger. `COMMIT` beholder dem alle, og `ROLLBACK` fortryder dem alle, så en overførsel ikke kan stoppe halvvejs:

```sql
BEGIN;
UPDATE heroes SET gold = gold - 50 WHERE name = 'Ada';
UPDATE heroes SET gold = gold + 50 WHERE name = 'Bo';
COMMIT;
```

?> Du kører `BEGIN`, en `UPDATE` og så `ROLLBACK`. Hvad er ændret?
+ Ingenting
- Opdateringen
- Hele tabellen er tømt
hint: Rollback betyder gå tilbage.
why: Ændringen fortrydes.
