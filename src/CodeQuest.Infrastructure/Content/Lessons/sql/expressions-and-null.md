## Calculate in a query

A column in `SELECT` can be any expression. `||` joins text. Dividing two whole numbers gives a whole number, so multiply by `1.0` when you need decimals:

```sql
SELECT name || ' the ' || class FROM heroes;
SELECT 7 / 2;          -- 3
SELECT 7 * 1.0 / 2;    -- 3.5
```

?> What does `SELECT 9 / 4;` give in SQLite?
+ 2
- 2.25
- 3
hint: Both numbers are whole.
why: Whole-number division drops the remainder.

## NULL means unknown

`NULL` marks a missing value. Comparing anything with `NULL` is neither true nor false, so `WHERE` drops the row. Test with `IS NULL` and `IS NOT NULL`:

```sql
SELECT name FROM heroes WHERE guild IS NULL;
```

`COALESCE` returns its first value that is not `NULL`:

```sql
SELECT name, COALESCE(guild, 'none') FROM heroes;
```

?> Which finds heroes without a guild?
+ `WHERE guild IS NULL`
- `WHERE guild = NULL`
- `WHERE guild = ''`
hint: `=` never matches `NULL`.
why: Only `IS NULL` asks whether a value is missing.

## Choose with CASE

`CASE` picks a value by testing conditions in order. The first true one wins:

```sql
SELECT name,
  CASE WHEN level >= 10 THEN 'veteran'
       WHEN level >= 5 THEN 'regular'
       ELSE 'rookie' END AS rank
FROM heroes;
```

?> What is the rank of a level 12 hero here?
+ veteran
- regular
- both
hint: The first true condition decides.
why: `level >= 10` is checked first, and the rest is skipped.
