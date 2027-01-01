## Totals per group

`GROUP BY` splits the rows into groups with the same value, and the aggregates run once for each group:

```sql
SELECT class, COUNT(*), MAX(level)
FROM heroes
GROUP BY class
ORDER BY class;
```

Select the grouped columns and aggregates. SQLite also lets you select other columns, but their value comes from a row you usually can't rely on (SQLite makes an exception for a single `MIN` or `MAX`), and most databases refuse it.

?> Heroes of three classes. How many rows does a `GROUP BY class` query give?
+ Three
- One
- One per hero
hint: One row for each group.
why: Each class becomes one row.

## Filter groups with HAVING

`WHERE` filters rows **before** grouping. `HAVING` filters groups **after**, so it can use aggregates:

```sql
SELECT class, COUNT(*) FROM heroes
WHERE level > 2
GROUP BY class
HAVING COUNT(*) >= 2;
```

?> Where do you put `SUM(gold) > 100`?
+ In `HAVING`
- In `WHERE`
- In `FROM`
hint: The sum only exists once the groups are made.
why: `WHERE` can't use aggregates.

## The order of the clauses

Write them as `SELECT`, `FROM`, `WHERE`, `GROUP BY`, `HAVING`, `ORDER BY`, `LIMIT`. The database works through them roughly as `FROM`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `ORDER BY`, `LIMIT`.

?> Which clause runs first?
+ `WHERE`, before `GROUP BY`
- `ORDER BY`, before `WHERE`
- `HAVING`, before `GROUP BY`
hint: Rows are filtered, then grouped.
why: Only the rows that survive `WHERE` are grouped.
