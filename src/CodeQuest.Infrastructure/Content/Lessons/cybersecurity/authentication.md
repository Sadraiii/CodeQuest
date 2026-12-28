## Storing passwords

An application should never be able to tell you a user's password. It stores a **hash**: the output of a one-way function, computed again at login and compared.

A fast hash such as SHA-256 is the wrong tool. Someone who steals the database can try guesses at enormous speed. Password hashing functions are deliberately slow and can be tuned: Argon2id, scrypt, bcrypt and PBKDF2. Each password also gets its own random **salt**, stored next to the hash, so two users with the same password get different hashes and each one must be cracked separately.

```python
import hashlib, hmac, os

def hash_password(password: str) -> tuple[bytes, bytes]:
    salt = os.urandom(16)
    digest = hashlib.scrypt(password.encode(), salt=salt,
                            n=2**17, r=8, p=1, maxmem=2**28)
    return salt, digest

def verify(password: str, salt: bytes, expected: bytes) -> bool:
    digest = hashlib.scrypt(password.encode(), salt=salt,
                            n=2**17, r=8, p=1, maxmem=2**28)
    return hmac.compare_digest(digest, expected)
```

These are the scrypt settings in the [OWASP password storage cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html). In a real app, prefer your framework's password hasher, such as `PasswordHasher` in ASP.NET Core Identity.

?> What does a unique salt per password achieve?
- It lets the server recover a forgotten password
- It makes a weak password impossible to guess
- It keeps the hash secret if the database is stolen
+ An attacker cannot crack all users with the same password in one go
hint: The salt is stored in the clear beside the hash. Think about two users who both chose `sommer2024`.
why: With different salts the same password gives different hashes, so work spent on one user does not carry over to the next, and precomputed tables are useless.

## Guessing at the login form

Attackers do not need the database if the login form lets them guess forever. They try common passwords, and **credential stuffing** tries email and password pairs leaked from other sites.

Slow them down with rate limiting: count failures per account and per source, and add delays or temporary blocks. Think about the misuse of the defence too. If five failures lock an account for good, anyone can lock your users out.

[NIST SP 800-63B](https://pages.nist.gov/800-63-4/sp800-63b/authenticators) asks for long passwords (at least 15 characters when the password is the only factor), a check against lists of breached passwords, no rules like "one capital and one symbol", and no forced change on a schedule. A second factor, ideally a passkey or security key, means a stolen password is not enough.

Error messages should not reveal which half was wrong. "Wrong email or password" tells an attacker less than "No such user".

?> Which password policy follows the NIST guidance?
- Change every 90 days, with a capital, a digit and a symbol
+ A long minimum length and rejection of known breached passwords
- At most 12 characters, so users can remember them
- Block pasting into the password field
hint: Rules that make people write `Password1!` do not help much.
why: Length and a blocklist stop the guesses attackers really make. Forced changes and composition rules push people towards predictable patterns.

## Sessions and cookies

HTTP has no memory. After login the server creates a random **session** ID, keeps the session on its side and sends the ID in a cookie. Whoever holds the ID is that user, so protect it:

```
Set-Cookie: __Host-session=Qm9vaJ3kX0c...; Path=/; Secure; HttpOnly; SameSite=Lax
```

| Attribute | Effect |
| --- | --- |
| `Secure` | sent over HTTPS only |
| `HttpOnly` | page JavaScript cannot read it |
| `SameSite=Lax` | left out of most requests that other sites trigger |
| `__Host-` prefix | the browser insists on `Secure`, `Path=/` and no `Domain` |

Give a new session ID at login. Otherwise an attacker who planted an ID in your browser beforehand would share your logged-in session (**session fixation**). Logout must destroy the session on the server, and sessions should expire on their own.

?> A script injected into a page tries to read `document.cookie`. Which attribute keeps the session cookie out of its reach?
- `Secure`
- `SameSite`
+ `HttpOnly`
- `Path`
hint: The question is about JavaScript, not about which connection the cookie travels on.
why: `HttpOnly` hides the cookie from scripts. It does not stop an injected script from sending requests while the page is open, so it limits the damage without fixing the injection.

## Tokens

APIs often use **tokens** in an `Authorization: Bearer` header. A JWT is a common format: header, payload and signature, each base64url encoded.

The payload is encoded, not encrypted. Anyone holding the token can read it:

```python
import base64
base64.urlsafe_b64decode("eyJzdWIiOiI0MiIsInJvbGUiOiJ1c2VyIn0=")
# b'{"sub":"42","role":"user"}'
```

The server must check the signature with an algorithm it chose itself, plus the expiry time, the issuer and the intended audience. Use a maintained library for this, and never accept a token that says its algorithm is `none`.

A signed token stays valid until it expires, even after logout. Keep lifetimes short, or keep a server-side list of revoked tokens.

?> A user decodes their JWT, changes `"role":"user"` to `"role":"admin"` and encodes it again. What should happen?
+ The server rejects it, because the signature no longer matches
- The server accepts it, because the token was issued to that user
- The user cannot do this, because JWTs are encrypted
- The server accepts it if it is sent over HTTPS
hint: What was computed over the original payload, and who has the key?
why: The signature covers header and payload. Without the server's key the user cannot produce a matching one, provided the server really verifies it.
