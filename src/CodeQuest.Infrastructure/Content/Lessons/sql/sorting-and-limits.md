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

?> What does `LIMIT 2 OFFSET 2` return?
+ The third and fourth rows
- The first two rows
- The second and third rows
hint: Skip first, then take.
why: Two rows are skipped and the next two are returned.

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
