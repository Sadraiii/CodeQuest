## Create a table

`CREATE TABLE` names the table and its columns, each with a type:

```sql
CREATE TABLE guilds (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL UNIQUE,
  city TEXT
);
```

In SQLite an `INTEGER PRIMARY KEY` gets a number by itself when you leave it out. SQLite is relaxed about types unless a table is declared `STRICT`; most databases are strict.

?> Which column can be left empty above?
+ `city`
- `name`
- All of them
hint: Look for `NOT NULL`.
why: `name` must have a value, and `id` is filled in for you.

## Rules the database enforces

**Constraints** reject bad data: `NOT NULL`, `UNIQUE`, `CHECK (...)` and `DEFAULT` for a fallback value.

```sql
CREATE TABLE heroes (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  level INTEGER NOT NULL DEFAULT 1 CHECK (level >= 1),
  guild_id INTEGER REFERENCES guilds(id)
);
```

?> Inserting a hero with level 0 gives:
+ An error from the `CHECK`
- Level 1
- A `NULL` level
hint: The rule says at least 1.
why: A constraint rejects the row. The default only applies when no value is given.

## Foreign keys and one fact in one place

`REFERENCES` makes a foreign key: a `guild_id` must match an existing guild. SQLite only checks this after `PRAGMA foreign_keys = ON`. Keeping each fact in one place, called **normalisation**, means a guild's city is stored once, not in every hero row.

?> Why store the guild's city only in `guilds`?
+ So it can't disagree between rows
- Because heroes can't have text
- To make tables wider
hint: Think about changing it.
why: One copy means one update, and no contradictions.
