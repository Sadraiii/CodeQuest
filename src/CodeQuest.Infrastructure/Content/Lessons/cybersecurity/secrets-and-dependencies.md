## Keys do not belong in code

A password or API key written in a file travels with every copy of it: to the repository, the build and every laptop.

```python
import os

key = os.environ["PAYMENT_KEY"]     # set where the program runs
```

Keep real secrets in environment variables or a secret store, and keep local secret files out of Git with `.gitignore`.

?> Where should a production database password live?
- In `settings.py`, in a private repository
+ In a secret store or the environment of the server
- In a comment, so the team can find it
hint: Who gets a copy of the repository?
why: A private repository is still copied to many machines and services. The password should only be where it is used.

## A leaked key is leaked

Deleting the line in a new commit leaves it in the history. Assume someone has it: **revoke or replace the key first**, then clean up and look in the logs for use.

?> You pushed an API key an hour ago. What do you do first?
- Delete the file and push again
- Make the repository private
+ Revoke the key and make a new one
hint: What still works for someone who already copied it?
why: Only revoking stops the copied key from working. Cleaning history comes after.

## Other people's code

Your program includes packages written by others. Pin the versions, so the same code is installed every time, and update on purpose. pip can also check hashes, so a changed file is refused.

```text
requests==2.32.3 --hash=sha256:...
```

?> What does pinning with a hash protect against?
- Every bug in the package
+ Getting a different file than the one you approved
- Slow installs
hint: A hash is a fingerprint.
why: The installer compares the fingerprint. It says nothing about whether the approved version has bugs.

## Watch and react

Check your dependencies against advisories with a tool such as `pip-audit` or your host's alerts. Look twice at a new package name: attackers publish names that are one letter off.

?> A colleague adds `reqeusts` to the requirements. What is the risk?
+ It may be a look-alike package with harmful code
- None, pip corrects spelling
- Only that it installs slowly
hint: Read the name letter by letter.
why: pip installs exactly the name given. Typosquatting relies on that.
