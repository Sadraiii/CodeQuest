## Keep the lonely rows

A `LEFT JOIN` keeps **every row of the left table**. Where nothing matches on the right, the right side's columns are `NULL`:

```sql
SELECT h.name, g.name
FROM heroes AS h
LEFT JOIN guilds AS g ON g.id = h.guild_id;
```

?> A hero with no guild appears in this result as:
+ A row where the guild name is `NULL`
- Nothing, the hero is dropped
- A row for each guild
hint: Every left row stays.
why: The missing side is filled with `NULL`.

## Find what is missing

Keep only the rows where the right side came up empty to find things that have no partner:

```sql
SELECT g.name
FROM guilds AS g
LEFT JOIN heroes AS h ON h.guild_id = g.id
WHERE h.id IS NULL;
```

?> What does that query list?
+ Guilds with no heroes
- Heroes with no guild
- All guilds
hint: The left table is `guilds`.
why: A guild without heroes gets `NULL` in `h.id`.

## Count including zero

Grouping after a left join can count zero. Count a column from the right table, because `COUNT(*)` would count the empty row as 1:

```sql
SELECT g.name, COUNT(h.id)
FROM guilds AS g
LEFT JOIN heroes AS h ON h.guild_id = g.id
GROUP BY g.id;
```

Conditions on the right table belong in `ON`. In `WHERE` they would throw away the `NULL` rows.

?> Which gives 0 for an empty guild?
+ `COUNT(h.id)`
- `COUNT(*)`
- `COUNT(g.id)`
hint: Which column is `NULL` for an empty guild?
why: `COUNT` skips `NULL`, and only `h.id` is `NULL` there.
