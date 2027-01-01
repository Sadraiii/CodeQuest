## Two tables, one answer

Related data is split between tables. Each hero stores a `guild_id` that points to the `id` of a row in `guilds`. A **join** puts the matching rows side by side:

```sql
SELECT heroes.name, guilds.name
FROM heroes
JOIN guilds ON guilds.id = heroes.guild_id;
```

`id` is the **primary key**, which identifies a row. `guild_id` is a **foreign key**, which refers to it.

?> Finish the query that shows each hero beside their guild.
```fill
SELECT heroes.name, guilds.name
FROM heroes
«JOIN» guilds «ON» guilds.id = heroes.«guild_id»;
```
decoy: WHERE
decoy: UNION
decoy: name
hint: Name the second table, then say which rows belong together.
why: `JOIN` brings in the other table and `ON` matches its `id` with the hero's `guild_id`.

## Short names

Give tables short **aliases** to save typing and to make clear which column is which:

```sql
SELECT h.name, g.name
FROM heroes AS h
JOIN guilds AS g ON g.id = h.guild_id
WHERE g.city = 'Aarhus';
```

A plain `JOIN` is an **inner join**: a hero with no matching guild is left out.

?> A hero has `guild_id` `NULL`. Is the hero in an inner join's result?
+ No
- Yes, with an empty guild
- Yes, once for each guild
hint: `NULL` matches nothing.
why: Inner joins keep only matching pairs.

## Forgetting the condition

Without a matching rule you get every hero paired with every guild, the **cartesian product**:

```sql
SELECT * FROM heroes, guilds;   -- or CROSS JOIN
```

Ten heroes and three guilds give 30 rows. Large tables make this enormous, so check that every join has a condition.

?> 100 heroes cross join 100 guilds. How many rows?
+ 10,000
- 200
- 100
hint: Every pair.
why: 100 times 100.
