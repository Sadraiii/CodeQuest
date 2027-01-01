## A query inside a query

A **subquery** in brackets can supply a value to the outer query:

```sql
SELECT name FROM heroes
WHERE level > (SELECT AVG(level) FROM heroes);
```

The inner query runs to one number, and the outer query compares with it.

?> Why not write `WHERE level > AVG(level)`?
+ `WHERE` can't use an aggregate directly
- `AVG` doesn't exist
- It would sort the rows
hint: `WHERE` looks at one row at a time.
why: The average needs all the rows, so it has its own query.

## IN and EXISTS

A subquery can give a list for `IN`, and `EXISTS` asks whether it finds any row at all:

```sql
SELECT name FROM guilds
WHERE id IN (SELECT guild_id FROM heroes WHERE level >= 10);

SELECT name FROM guilds AS g
WHERE NOT EXISTS (SELECT 1 FROM heroes AS h WHERE h.guild_id = g.id);
```

Take care with `NOT IN`: if the list contains a `NULL`, no row passes. `NOT EXISTS` does not have that trap.

?> The list inside `NOT IN` contains a `NULL`. What do you get?
+ No rows
- All rows
- An error
hint: Is `5 <> NULL` true?
why: Every comparison with `NULL` is unknown, so nothing is certainly not in the list.

## Name it with WITH

A **common table expression** names a query so that you can use it like a table:

```sql
WITH strong AS (
  SELECT guild_id, COUNT(*) AS n FROM heroes
  WHERE level >= 10 GROUP BY guild_id
)
SELECT g.name, s.n FROM guilds AS g
JOIN strong AS s ON s.guild_id = g.id;
```

?> How long does `strong` exist?
+ Only during this one statement
- Until the database closes
- Forever, as a new table
hint: It is a name for a query, not a table.
why: A CTE lives for one statement.
