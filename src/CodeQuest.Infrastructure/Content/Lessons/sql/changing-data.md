## Add rows

`INSERT` adds rows. Name the columns, then give the values in the same order:

```sql
INSERT INTO heroes (name, class, level) VALUES ('Nia', 'Bard', 1);
```

A column you leave out gets its default, or `NULL` when it has none. An `INTEGER PRIMARY KEY` such as `id` gets the next number by itself.

?> What happens to a column you don't list?
+ It gets its default, or `NULL`
- The insert always fails
- It copies the row above
hint: Every column needs something.
why: The default applies. A `NOT NULL` column without a default makes the insert fail.

## Change and remove

`UPDATE` changes rows and `DELETE` removes them. **`WHERE` decides which ones.** Leave it out and every row is affected:

```sql
UPDATE heroes SET gold = gold + 10 WHERE class = 'Bard';
DELETE FROM heroes WHERE level < 2;
```

A good habit is to run the same `WHERE` in a `SELECT` first.

?> What does `DELETE FROM heroes;` do?
+ Removes every row
- Removes the table
- Nothing
hint: There is no `WHERE`.
why: All rows go. The empty table stays.

## All or nothing

A **transaction** groups statements. `COMMIT` keeps all of them and `ROLLBACK` undoes all of them, so a transfer can't stop halfway:

```sql
BEGIN;
UPDATE heroes SET gold = gold - 50 WHERE name = 'Ada';
UPDATE heroes SET gold = gold + 50 WHERE name = 'Bo';
COMMIT;
```

?> You run `BEGIN`, an `UPDATE`, then `ROLLBACK`. What is changed?
+ Nothing
- The update
- The whole table is emptied
hint: Rollback means go back.
why: The change is undone.
