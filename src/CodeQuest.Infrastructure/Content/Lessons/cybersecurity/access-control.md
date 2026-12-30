## Two questions for every request

**Authentication** asks who is calling. **Authorization** asks whether that caller may do this particular thing. An app can get the first one right and still hand any logged-in user anyone's data.

The status codes follow the same split. `401 Unauthorized` means the server does not know who you are, despite the name. `403 Forbidden` means it knows and the answer is no. Some apps answer `404 Not Found` instead of 403, so that a stranger cannot learn which records exist.

Broken access control is number one in the [OWASP Top 10:2025](https://top10.owasp.org/2025/A01_2025-Broken_Access_Control/), OWASP's list of the most serious web application risks.

?> Grace is logged in and asks for another customer's invoice. The server returns it. Which part failed?
- Authentication, because the server should have rejected Grace's password
+ Authorization, because the server never checked that the invoice was Grace's
- Encryption, because the invoice should have been sent over TLS
- Nothing, because Grace had a valid login
hint: The server knows correctly that it is talking to Grace.
why: Logging in only establishes identity. Whether this identity may read this invoice is a separate check, and it was missing.

## Changing the ID

Your app shows your invoice at `/api/invoices/1042`. What happens if you ask for 1043?

```python
# Vulnerable: any logged-in user can read any invoice
@app.get("/api/invoices/<int:invoice_id>")
@login_required
def get_invoice(invoice_id):
    return db.find_invoice(invoice_id)
```

```python
# Fixed: the lookup includes the owner
@app.get("/api/invoices/<int:invoice_id>")
@login_required
def get_invoice(invoice_id):
    invoice = db.find_invoice(invoice_id, owner_id=current_user.id)
    if invoice is None:
        abort(404)
    return invoice
```

This flaw is usually called **IDOR** (insecure direct object reference). The [OWASP API Security Top 10](https://api-security.owasp.org/editions/2023/en/0xa1-broken-object-level-authorization/) calls it **broken object level authorization** and ranks it first.

Random IDs such as GUIDs make guessing harder, but IDs leak through links, logs and screenshots. Keep the ownership check.

?> A team replaces the numbers 1042, 1043 and so on with random GUIDs and changes nothing else. What is true?
- The flaw is fixed, because nobody can guess a GUID
- The flaw is fixed if the site also uses HTTPS
+ Anyone who gets hold of another user's GUID can still read that invoice
- The flaw moves from the server to the browser
hint: Think about an ID that was not guessed but copied from somewhere.
why: The server still returns any invoice to anyone who names it. A random ID only makes the name harder to find.

## Actions and fields

Checking the record is only part of it. Each **action** needs its own check: a user who may read an order may not be allowed to delete it. Hiding the delete button changes nothing, because the request can be written by hand.

The same goes for **fields**. If the server copies every property in the request body onto the user record, a caller can add one the form never had:

```json
{ "displayName": "Ada", "role": "admin" }
```

This is often called **mass assignment**. In C#, bind to a small type that holds only the fields a user may change:

```csharp
record ProfileUpdate(string DisplayName);

app.MapPut("/me", (ProfileUpdate update, ClaimsPrincipal user, ProfileStore store) =>
    store.Rename(user.FindFirstValue(ClaimTypes.NameIdentifier)!, update.DisplayName))
    .RequireAuthorization();
```

A `role` in the body has nowhere to go, and the ID of the profile comes from the login, not from the request.

?> Which change stops a user from making themself admin through the profile form?
- Removing the role field from the HTML form
- Checking in JavaScript that the body has no `role`
- Sending the update with POST instead of PUT
+ Having the server accept only the fields a user is allowed to change
hint: The attacker does not have to use your page to send the request.
why: Only the server decides what gets stored. It should pick the allowed fields and ignore or reject the rest.

## Deny by default

Access control written separately in every handler gets forgotten in one of them. Arrange it so that a new endpoint is closed until someone opens it.

In ASP.NET Core you can require a logged-in user wherever an endpoint does not say otherwise:

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());
```

That covers authentication. Ownership and roles still need their own rules, ideally in one place that every handler calls:

```python
def can(user, action, invoice):
    if user.role == "admin":
        return action in {"read", "delete"}
    if user.role == "support":
        return action == "read"
    return action == "read" and invoice.owner_id == user.id
```

Every path that is not explicitly allowed ends in `False`. Log refusals too: one user collecting hundreds of them is worth a look.

?> A developer adds a new role, `auditor`, and forgets to update `can`. What can an auditor do with other people's invoices?
+ Nothing, since the function only allows what it names
- Read them, because unknown roles are treated like support
- Everything, because no rule forbids it
- The program crashes on the unknown role
hint: Follow the three branches with `role` set to a value none of them mentions.
why: The auditor falls through to the last line, which only allows reading your own invoice. Forgetting a rule leads to a refusal, which someone will report.

## Try it with two accounts

The basic test is simple. Create two users, A and B. Log in as A, note every ID and URL you see, then log in as B and ask for A's things. Try each method, not only GET.

Practise on a deliberately vulnerable shop on your own machine. OWASP Juice Shop runs in Docker, and this command makes it reachable from your computer only: Do this on a computer: a phone can't run the lab.

```bash
docker run --rm -p 127.0.0.1:3000:3000 bkimminich/juice-shop
```

**Burp Suite Community** is a free proxy that sits between your browser and the app. It shows every request, and its Repeater tool lets you change one and send it again. PortSwigger, the company behind Burp, has free [access control labs](https://portswigger.net/web-security/access-control) in its Web Security Academy.

Only test systems you own or have written permission to test, naming the systems, dates and methods. Working for the company that runs a system is not that permission.

?> You notice that your employer's HR system puts an employee number in the URL. What do you do first?
- Change the number once, only to confirm there is a problem before reporting it
- Run the test from home so it does not disturb anyone
+ Report what you saw to the system's owner and do not try other numbers without written permission
- Nothing, since internal systems are not open to attackers
hint: Which of these reads data you were never given access to?
why: Opening another person's record is already unauthorized access, even once. You can report the pattern you observed without trying it.
