## One answer from many rows

**Aggregate functions** read many rows and give one value: `COUNT`, `SUM`, `AVG`, `MIN` and `MAX`.

```sql
SELECT COUNT(*), MAX(level), SUM(gold) FROM heroes;
```

?> How many rows does `SELECT COUNT(*) FROM heroes;` return?
+ One
- One per hero
- None
hint: An aggregate squeezes the rows together.
why: All the rows become a single result row.

## Counting and NULL

`COUNT(*)` counts rows. `COUNT(column)` counts only rows where that column is not `NULL`, and `COUNT(DISTINCT column)` counts different values.

```sql
SELECT COUNT(*), COUNT(guild), COUNT(DISTINCT guild) FROM heroes;
```

The other aggregates skip `NULL` too.

?> Five heroes, two without a guild. What is `COUNT(guild)`?
+ 3
- 5
- 2
hint: Missing values are not counted.
why: Only the three rows with a guild count.

## Filter first, then total

`WHERE` runs before the aggregate, so you can total just some rows. `ROUND(x, 1)` keeps one decimal. With no rows at all, `SUM` gives `NULL` and `COUNT` gives 0:

```sql
SELECT ROUND(AVG(level), 1) FROM heroes WHERE class = 'Mage';
```

?> What is `SUM(gold)` when no row matches?
+ `NULL`
- 0
- An error
hint: There is nothing to add.
why: `SUM` of no values is `NULL`. `COALESCE(SUM(gold), 0)` turns it into 0.
