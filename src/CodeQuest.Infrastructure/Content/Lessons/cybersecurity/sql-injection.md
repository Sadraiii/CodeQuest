## When input becomes code

A database reads a query as text in the SQL language. If you build that text by gluing user input into it, the user gets to write part of your program.

```python
# Vulnerable
query = f"SELECT id FROM users WHERE name = '{name}' AND pw_hash = '{pw_hash}'"
```

With the name `admin' --` the database receives:

```sql
SELECT id FROM users WHERE name = 'admin' --' AND pw_hash = '...'
```

The quote ends the string early and `--` turns the rest of the line into a comment. The password check is gone. This is **SQL injection**, one kind of injection, which is number five in the [OWASP Top 10:2025](https://owasp.org/Top10/2025/A05_2025-Injection/).

?> What does a name of `x' OR '1'='1` do to `WHERE name = '{name}'`?
- Looks for a user literally called `x' OR '1'='1`
+ Makes the condition true for every row
- Causes a syntax error and returns nothing
- Deletes the `users` table
hint: Write out the finished line and read it as SQL.
why: The result is `WHERE name = 'x' OR '1'='1'`. The second half is always true, so every row matches.

## Parameterized queries

Send the SQL and the values separately. The database parses the query first and then treats each value as data, whatever characters it contains.

```python
row = con.execute(
    "SELECT id, pw_hash FROM users WHERE name = ?", (name,)
).fetchone()
```

```csharp
var command = new SqlCommand("SELECT Id FROM Users WHERE Name = @name", connection);
command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
```

Now `admin' --` is only a strange name that no user has. It also means O'Brien can log in.

An ORM such as Entity Framework parameterizes its LINQ queries. `FromSql` with an interpolated string does too, but `FromSqlRaw` with a string you concatenated yourself does not. Stored procedures are only safe if they do not build SQL from strings inside.

?> Why is a parameterized query safe against quotes in the input?
- It removes all quotes from the input
- It encrypts the values before sending them
+ The value is never read as part of the SQL statement
- It only accepts letters and digits
hint: O'Brien's name arrives in the database unchanged.
why: The structure of the query is fixed before the value is applied. Nothing in the value can add a condition or a comment.

## What parameters cannot do

A placeholder stands for a **value**. It cannot stand for a table name, a column name or `ASC`/`DESC`. When the user picks a sort order, map the choice to text you wrote yourself:

```python
COLUMNS = {"name": "name", "price": "price"}
order_by = COLUMNS.get(sort, "name")
query = f"SELECT name, price FROM products ORDER BY {order_by}"
```

Only your own strings reach the query. An unknown choice gets the default.

Filtering out words such as `OR` or `DROP`, or escaping quotes by hand, is not a fix. There are too many ways to write the same thing, and ordinary text contains those words.

?> A user may sort a report by one of three columns. What is the safe way?
- Pass the column name as a `?` parameter to `ORDER BY`
- Remove semicolons from the column name and insert it
- Check in the browser that only those three can be chosen
+ Look the choice up in a fixed list on the server and insert your own string
hint: A placeholder would sort by a constant piece of text, not by a column.
why: An allow-list means no character from the user ends up in the SQL. `ORDER BY ?` compares rows by the same value and does not sort by the column.

## Least privilege

Assume that one query somewhere is still wrong. What can it reach? That depends on the database account the application logs in as.

```sql
-- SQL Server: the web shop reads products and adds orders, nothing else
CREATE USER shop_app FOR LOGIN shop_app;
GRANT SELECT ON dbo.Products TO shop_app;
GRANT INSERT ON dbo.Orders TO shop_app;
```

The application should never connect as `sa` or another administrator. Give separate parts separate accounts, keep schema changes out of the runtime account, and hash passwords so that a leaked table is worth less. Do not show database error messages to users; log them.

?> An injection is found in the product search, and the app's account may only `SELECT` from `Products`. What has least privilege bought?
+ The damage is limited to what that account can reach
- The injection no longer works at all
- The code does not need to be fixed
- The attacker is logged out automatically
hint: The flaw is still in the code. What changes is what the flaw can touch.
why: The query is still injectable and must be parameterized. The restricted account means it cannot drop tables or read customer data it was never granted.

## Practise in a lab

DVWA (Damn Vulnerable Web Application) has an SQL injection page with adjustable difficulty. It is made to be broken into, so keep it on your own machine. The [project's Docker setup](https://github.com/digininja/DVWA) listens on localhost only: Do this on a computer: a phone can't run the lab.

```bash
git clone https://github.com/digininja/DVWA.git
cd DVWA
docker compose up -d
```

Open `http://localhost:4280`, log in as `admin` with the password `password`, choose **Setup DVWA** and **Create / Reset Database**, then log in again. Under **DVWA Security**, pick the low level. Find the injection, then read the source of the highest level and see what was changed. PortSwigger's [SQL injection labs](https://portswigger.net/web-security/learning-paths/sql-injection) are a good next step.

The same input sent to a site you have no written permission to test is an attack, however harmless your intention.

?> Why should DVWA never be put on a public server?
- It is too slow for more than one user
- Its licence forbids hosting it
+ Anyone could use its holes to take over the machine
- It stops working without a localhost address
hint: What is it built to contain?
why: It is full of real vulnerabilities. Exposed to the internet, it is a way into the server and whatever that server can reach.
