using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> SecurityWeb =>
    [
        Task("cybersecurity", "access-control", "Who may do what", Difficulty.Intermediate,
            """
            A server has a list of invoices and users. Decide the status code for each request.

            The first lines set up the data:

            ```text
            user grace customer
            user sam support
            user ada admin
            invoice 1042 grace
            ```

            Every other line is `request <user> <action> <invoice id>`, where the action is `read` or `delete`.
            Print one status code per request:

            - The owner may read their invoice.
            - `support` may read any invoice.
            - `admin` may read and delete any invoice.
            - Everything else is refused.

            Print `401` when the user is unknown. Print `404` when the invoice does not exist or the user may
            not read it, so that nobody can find out which IDs are in use. Print `403` when the user may read
            the invoice but not do this action. Otherwise print `200`.
            """,
            """
            import sys

            users = {}     # name -> role
            invoices = {}  # invoice id -> owner

            for line in sys.stdin:
                parts = line.split()
                if not parts:
                    continue
                if parts[0] == "user":
                    users[parts[1]] = parts[2]
                elif parts[0] == "invoice":
                    invoices[parts[1]] = parts[2]
                else:
                    _, name, action, invoice_id = parts
                    # Vulnerable: anyone may do anything to an invoice that exists
                    print(200 if invoice_id in invoices else 404)
            """,
            """
            import sys

            users = {}     # name -> role
            invoices = {}  # invoice id -> owner


            def can(name, action, invoice_id):
                role = users[name]
                if role == "admin":
                    return action in {"read", "delete"}
                if role == "support":
                    return action == "read"
                return action == "read" and invoices[invoice_id] == name


            for line in sys.stdin:
                parts = line.split()
                if not parts:
                    continue
                if parts[0] == "user":
                    users[parts[1]] = parts[2]
                elif parts[0] == "invoice":
                    invoices[parts[1]] = parts[2]
                else:
                    _, name, action, invoice_id = parts
                    if name not in users:
                        print(401)
                    elif invoice_id not in invoices or not can(name, "read", invoice_id):
                        print(404)
                    elif not can(name, action, invoice_id):
                        print(403)
                    else:
                        print(200)
            """,
            [
                "Write one function `can(name, action, invoice_id)` that returns `False` unless a rule allows it.",
                "Check in this order: known user, then may read, then may do the action.",
                "An invoice that does not exist and one the user may not read get the same answer.",
            ],
            [
                Show("user grace customer\nuser alan customer\ninvoice 1042 grace\nrequest grace read 1042\nrequest alan read 1042\nrequest grace delete 1042\n", "200\n404\n403"),
                Hide("user sam support\nuser ada admin\nuser bo customer\ninvoice 7 bo\nrequest sam read 7\nrequest sam delete 7\nrequest ada delete 7\nrequest eve read 7\nrequest bo read 8\n", "200\n403\n200\n401\n404"),
                Hide("user kim auditor\nuser lee customer\ninvoice 1 lee\ninvoice 2 kim\nrequest kim read 1\nrequest kim read 2\nrequest lee delete 2\n", "404\n200\n404"),
            ]),

        Task("cybersecurity", "authentication", "Check a password hash", Difficulty.Intermediate,
            """
            The database stores no passwords, only a record in this form:

            ```text
            pbkdf2_sha256$<iterations>$<salt as hex>$<hash as hex>
            ```

            The first input line is one stored record. Every line after it is a login attempt. For each attempt
            print `ok` if it matches the record and `wrong` if it does not.

            Hash the attempt with `hashlib.pbkdf2_hmac`, using SHA-256 and the salt and iteration count from
            the record. Compare with `hmac.compare_digest`. A password may contain spaces.

            The iteration counts here are tiny so that the tests run quickly. For real use OWASP recommends
            600,000 for PBKDF2 with SHA-256.
            """,
            """
            import hashlib
            import hmac
            import sys

            lines = sys.stdin.read().splitlines()
            algorithm, iterations, salt_hex, hash_hex = lines[0].split("$")

            for attempt in lines[1:]:
                # Hash the attempt and compare it with the stored hash
                print("wrong")
            """,
            """
            import hashlib
            import hmac
            import sys

            lines = sys.stdin.read().splitlines()
            algorithm, iterations, salt_hex, hash_hex = lines[0].split("$")
            salt = bytes.fromhex(salt_hex)
            expected = bytes.fromhex(hash_hex)

            for attempt in lines[1:]:
                digest = hashlib.pbkdf2_hmac("sha256", attempt.encode(), salt, int(iterations))
                print("ok" if hmac.compare_digest(digest, expected) else "wrong")
            """,
            [
                "`bytes.fromhex(salt_hex)` turns the salt back into bytes.",
                "`hashlib.pbkdf2_hmac(\"sha256\", attempt.encode(), salt, int(iterations))` returns the hash as bytes.",
                "`hmac.compare_digest(a, b)` compares without revealing through timing how much matched.",
            ],
            [
                Show("pbkdf2_sha256$1000$a1b2c3d4e5f60718293a4b5c6d7e8f90$175f17b0683d233cb3bf8c07fdb73f4edaf9e8e87d05e9f086465e9631d2497b\npassword123\ncorrect horse battery staple\n", "wrong\nok"),
                Hide("pbkdf2_sha256$2000$0f1e2d3c4b5a69788796a5b4c3d2e1f0$ebeff177bf330024e677334cb10f7d696f44722aefa71484b8ff911b7913334c\nsommer i Skagen 1987\nSommer i Skagen 1987\nsommer i Skagen 1988\n", "ok\nwrong\nwrong"),
            ]),

        Task("cybersecurity", "sql-injection", "Fix the product search", Difficulty.Intermediate,
            """
            This product search builds its SQL from user input. Fix it.

            The first input line is the column to sort by, `name` or `price`. The second is the search text.
            Print each released product whose name contains the text, as `name price`, in the chosen order.
            If nothing matches, print `no results`.

            Unreleased products must never appear, whatever the input is. Any sort value other than `name` or
            `price` means `name`.

            For example, this input

            ```text
            price
            lamp
            ```

            prints

            ```text
            Desk lamp 25
            Floor lamp 60
            ```
            """,
            """
            import sqlite3

            con = sqlite3.connect(":memory:")
            con.execute("CREATE TABLE products (name TEXT, price INTEGER, released INTEGER)")
            con.executemany("INSERT INTO products VALUES (?, ?, ?)", [
                ("Floor lamp", 60, 1),
                ("Desk lamp", 25, 1),
                ("Secret lamp", 99, 0),
                ("O'Brien mug", 12, 1),
                ("Chair", 45, 1),
            ])

            sort = input()
            term = input()

            # Vulnerable: both values are pasted into the SQL
            query = f"SELECT name, price FROM products WHERE released = 1 AND name LIKE '%{term}%' ORDER BY {sort}"
            rows = con.execute(query).fetchall()

            for name, price in rows:
                print(name, price)
            if not rows:
                print("no results")
            """,
            """
            import sqlite3

            con = sqlite3.connect(":memory:")
            con.execute("CREATE TABLE products (name TEXT, price INTEGER, released INTEGER)")
            con.executemany("INSERT INTO products VALUES (?, ?, ?)", [
                ("Floor lamp", 60, 1),
                ("Desk lamp", 25, 1),
                ("Secret lamp", 99, 0),
                ("O'Brien mug", 12, 1),
                ("Chair", 45, 1),
            ])

            sort = input()
            term = input()

            order_by = {"name": "name", "price": "price"}.get(sort, "name")
            query = f"SELECT name, price FROM products WHERE released = 1 AND name LIKE ? ORDER BY {order_by}"
            rows = con.execute(query, (f"%{term}%",)).fetchall()

            for name, price in rows:
                print(name, price)
            if not rows:
                print("no results")
            """,
            [
                "Put a `?` where the search text goes and pass the value in a tuple as the second argument to `execute`.",
                "The `%` signs belong in the value: `(f\"%{term}%\",)`.",
                "A column name cannot be a parameter. Look `sort` up in a dictionary with a default.",
            ],
            [
                Show("price\nlamp\n", "Desk lamp 25\nFloor lamp 60"),
                Show("name\nO'Brien\n", "O'Brien mug 12"),
                Hide("name\n' OR 1=1 --\n", "no results"),
                Hide("price DESC\nlamp\n", "Desk lamp 25\nFloor lamp 60"),
                Hide("released\n\n", "Chair 45\nDesk lamp 25\nFloor lamp 60\nO'Brien mug 12"),
            ]),
    ];
}
