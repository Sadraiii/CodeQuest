## Unsafe settings

The code can be correct and the system still open, because of how it was set up. Security Misconfiguration is number two in the OWASP Top 10:2025.

Typical findings:

- A default or sample account that still has its original password.
- Debug pages in production. Stack traces reveal paths and versions, and Flask's interactive debugger can let a visitor run Python.
- Services, ports and sample apps that nobody uses.
- Cloud storage or a database that anyone on the internet can read.
- CORS that accepts every origin and also allows credentials.

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
```

Keep settings in files or scripts that are reviewed like code, so test and production don't drift apart by hand.

?> A production error page shows a stack trace with file paths and library versions. What is the best fix?
- Hide the text with CSS
+ Show a generic error page and write the details to the server log
- Return status `200` so it looks normal
- Remove all exception handling
hint: The developers still need the details. The visitor doesn't.
why: The information stays available to you in the log and stops helping someone who is mapping your system.

## Other people's code

Most of an application is packages you didn't write, plus the packages those depend on. Software Supply Chain Failures is number three in the Top 10:2025.

Ask what you actually ship:

```bash
dotnet package list --vulnerable --include-transitive
pip-audit -r requirements.txt
```

`--include-transitive` adds the indirect dependencies. `pip-audit` is a separate tool from the Python Packaging Authority. Both compare versions with published advisories, so a clean result only means nothing known was found.

Also: commit lock files so builds use the versions you tested, remove packages you don't use, and check the exact name before you install. Attackers publish packages with names one typo away from popular ones. A build server holds secrets and can publish releases, so protect it as you protect production.

?> An audit of your direct dependencies is clean. Why is that not enough?
- Direct dependencies can't have vulnerabilities
+ A package you use may pull in a vulnerable package
- Audit tools only work on your own code
- Lock files fix vulnerabilities automatically
hint: Think about what your dependencies need in order to work.
why: Indirect dependencies run in your application with the same access as the ones you chose.

## Logs that can answer questions

If nobody records what happened, an attack can run for months. A useful log says who did what, to which object, when, from where, and whether it was allowed. Log failed logins, refused access, changes to roles and passwords, and server errors. Then make sure someone is **alerted**. A log that nobody reads detects nothing.

```python
log.warning("access denied user=%s action=delete invoice=%s ip=%s",
            user_id, invoice_id, ip)
```

Leave out passwords, session ids, tokens and card numbers. Whoever can read the log would get them. Remove line breaks from user input before logging it, or someone can write fake lines into your log.

?> Which of these should not be written to the log?
- The user id that was refused access
- The time of a failed login
+ The password that was tried
- The path that was requested
hint: Imagine the log file is copied by someone who shouldn't have it.
why: A mistyped password is often almost the real one, or the password to another account. The event is enough.

## Reviewing code for security

A security review follows untrusted data. Start where input enters (request body, query string, headers, cookies, uploaded files, another system's API) and follow it until something is done with it.

At each stop, ask:

- Who is allowed to do this, and where is that checked?
- Is this value placed inside SQL, HTML, a shell command or a file path?
- What happens when it is missing, huge or the wrong type?
- What does an error reveal, and does it fail closed?
- Are there secrets in the code or its history?

Search tools and scanners find patterns. They don't know that only the owner of an invoice may download it, so read the authorization checks yourself. A secret that has been committed must be replaced, because deleting the line leaves it in the history.

?> What is wrong here?
```python
def may_open(user, doc):
    try:
        return permissions.check(user, doc)
    except Exception:
        return True
```
- It catches the error too early to be fast
+ If the permission check breaks, access is granted
- `user` should be checked after `doc`
- Nothing, because errors are handled
look: 5
hint: Follow the path where the check never produces an answer.
why: This is failing open. When a security check can't decide, the answer has to be no.
