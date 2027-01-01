## Sort by more than one column

`ORDER BY` can take several columns. The second one decides only where the first is tied, and each can have its own direction:

```sql
SELECT name, class, level FROM heroes
ORDER BY class ASC, level DESC;
```

?> What happens with two mages of different levels here?
+ The higher level comes first
- The lower level comes first
- Their order is random
hint: The second column is sorted `DESC`.
why: Same class, so level decides, highest first.

## Just the top few

`LIMIT` caps how many rows you get. `OFFSET` skips rows first, which is handy for pages:

```sql
SELECT name, gold FROM heroes ORDER BY gold DESC LIMIT 3;
SELECT name, gold FROM heroes ORDER BY gold DESC LIMIT 3 OFFSET 3;
```

Use `LIMIT` together with `ORDER BY`. Without an order, "the first 3" means nothing.

?> Put the query in order: the three richest heroes.
```order
SELECT name, gold
FROM heroes
ORDER BY gold DESC
LIMIT 3;
```
hint: SQL clauses have a fixed order, and you can only cut the list after sorting it.
why: `SELECT`, then `FROM`, then `ORDER BY`, and `LIMIT` last, so it keeps the top of the sorted rows.

## Remove repeats

`DISTINCT` drops rows that are identical to an earlier one:

```sql
SELECT DISTINCT class FROM heroes ORDER BY class;
```

?> Six heroes: four mages and two bards. How many rows does the query above give?
+ 2
- 6
- 4
hint: Each different class once.
why: `DISTINCT` keeps one row for each different value.
