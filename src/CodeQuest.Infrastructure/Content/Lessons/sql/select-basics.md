## Tables and questions

A **database** keeps data in **tables**. A table has named **columns** and any number of **rows**. **SQL** is the language for asking a database questions and changing its data. This region uses **SQLite's** dialect, which follows the SQL standard closely for the basics.

```sql
SELECT name, level FROM heroes;
```

`SELECT` lists the columns you want, `FROM` names the table, and `;` ends the statement. Keywords are not case-sensitive, but writing them in capitals makes a query easier to read.

?> What does `SELECT name FROM heroes;` give back?
+ The name column, one line per row
- Only the first hero's name
- The whole table
hint: You named one column and no condition.
why: Without a condition every row comes back, with just the columns you asked for.

## All columns, or new names

`*` means every column. `AS` gives a column a new name in the result:

```sql
SELECT * FROM heroes;
SELECT name AS hero, gold * 2 AS double_gold FROM heroes;
```

A query never changes the table. It only builds a result to show you.

?> Which query shows every column of `guilds`?
+ `SELECT * FROM guilds;`
- `SELECT ALL guilds;`
- `SELECT guilds FROM *;`
hint: One symbol stands for all columns.
why: `*` is short for all columns.

## Ask for an order

A table has **no built-in order**. If the order matters, say so with `ORDER BY`. Add `DESC` for largest first:

```sql
SELECT name, level FROM heroes ORDER BY level DESC;
```

?> You want names from A to Z. What do you add?
+ `ORDER BY name`
- `SORT name`
- Nothing, SQL sorts by itself
hint: The order is never guaranteed unless you ask.
why: `ORDER BY name` sorts by name, ascending by default.
