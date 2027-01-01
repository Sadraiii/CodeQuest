## Indexes make searches fast

Without help, the database reads every row to find a match. An **index** is a sorted lookup structure on one or more columns:

```sql
CREATE INDEX idx_heroes_name ON heroes (name);
```

With several columns, put the column you search on first, then the one you sort by. Indexes speed up searching and sorting, but take space and make inserts and updates a little slower. Primary keys and `UNIQUE` columns are indexed already.

?> Why not index every column?
+ Each index costs space and slows writes
- Indexes change the results
- SQLite allows only one
hint: The index must be kept up to date.
why: Every change to the table also changes its indexes.

## Ask the database how

`EXPLAIN QUERY PLAN` shows how SQLite will run a query. `SCAN` means reading through, and `SEARCH ... USING INDEX` means jumping to the rows:

```sql
EXPLAIN QUERY PLAN SELECT * FROM heroes WHERE name = 'Ada';
```

The exact wording differs between versions, so read it, don't depend on it.

?> Which word tells you that an index was used to find the rows?
+ `SEARCH`
- `SCAN`
- `SORT`
hint: Reading everything is the other word.
why: `SEARCH ... USING INDEX` goes straight to the matching rows.

## Never glue input into SQL

If a program builds a query by joining text, a user can type SQL of their own. This is **SQL injection**:

```python
# Dangerous
db.execute("SELECT * FROM heroes WHERE name = '" + name + "'")
# Safe: the value travels separately
db.execute("SELECT * FROM heroes WHERE name = ?", (name,))
```

A **parameter** is only ever treated as a value.

?> What protects against SQL injection?
+ Parameters
- Hiding the table names
- Using capital keywords
hint: Keep the data apart from the command.
why: The database never reads a parameter as SQL.
