## Totals without losing rows

A **window function** calculates across related rows but keeps every row. `OVER ()` means over all of them:

```sql
SELECT name, gold, SUM(gold) OVER () AS total FROM heroes;
```

Compare that with `SUM(gold)` alone, which collapses the table to one row.

?> Five heroes. How many rows does the query above give?
+ 5
- 1
- 25
hint: The window keeps the rows.
why: Each row also shows the total.

## Rank within groups

`PARTITION BY` restarts the calculation for each group, and `ORDER BY` inside `OVER` sets the order:

```sql
SELECT name, class,
  RANK() OVER (PARTITION BY class ORDER BY level DESC) AS place
FROM heroes;
```

`ROW_NUMBER` numbers 1, 2, 3 even for ties. `RANK` gives ties the same place and then skips (1, 1, 3). `DENSE_RANK` does not skip (1, 1, 2).

?> Levels 9, 9 and 7. What does `RANK` give?
+ 1, 1, 3
- 1, 2, 3
- 1, 1, 2
hint: `RANK` leaves a gap after a tie.
why: Two share first place, so the next is third.

## Running totals

With `ORDER BY` in `OVER`, `SUM` adds up from the first row to the current one:

```sql
SELECT day, coins,
  SUM(coins) OVER (ORDER BY day) AS running
FROM takings;
```

Rows that tie on the ordering column are added together, so order by something unique.

?> Takings are 5, 10 and 2 on days 1, 2 and 3. What is the running total on day 3?
+ 17
- 2
- 15
hint: Add everything up to that day.
why: 5 + 10 + 2.
