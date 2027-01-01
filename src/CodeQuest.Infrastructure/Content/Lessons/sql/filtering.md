## Keep only some rows

`WHERE` keeps the rows where a condition is true. Compare with `=`, `<>` (not equal), `<`, `<=`, `>` and `>=`. Text goes in **single quotes**.

```sql
SELECT name FROM heroes WHERE level >= 10;
SELECT name FROM heroes WHERE class = 'Mage';
```

?> Which condition finds heroes who are not rogues?
+ `class <> 'Rogue'`
- `class == not 'Rogue'`
- `class > 'Rogue'`
hint: Look for the "not equal" sign.
why: `<>` means not equal. SQLite also accepts `!=`.

## Combine conditions

`AND` needs both sides to be true, `OR` needs one of them, and `NOT` turns a condition around. `AND` binds more tightly than `OR`, so use brackets when you mix them:

```sql
SELECT name FROM heroes
WHERE (class = 'Mage' OR class = 'Rogue') AND level > 5;
```

?> Without the brackets, what does `a OR b AND c` mean?
+ `a OR (b AND c)`
- `(a OR b) AND c`
- It is an error
hint: `AND` goes first.
why: `AND` is evaluated before `OR`.

## Handy shortcuts

`IN` checks a list, `BETWEEN` a range with both ends included, and `LIKE` a text pattern, where `%` stands for any text and `_` for one character. In SQLite `LIKE` ignores case for the letters A to Z.

```sql
SELECT name FROM heroes WHERE class IN ('Mage', 'Rogue');
SELECT name FROM heroes WHERE level BETWEEN 5 AND 10;
SELECT name FROM heroes WHERE name LIKE 'A%';
```

?> Which names match `LIKE '_o%'`?
+ Names whose second letter is o
- Names that start with o
- Names that contain `_o`
hint: `_` is exactly one character.
why: One character, then an o, then anything.
