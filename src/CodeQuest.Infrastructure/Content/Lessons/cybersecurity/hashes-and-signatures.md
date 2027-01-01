## A fingerprint for data

A **hash function** turns any amount of data into a short, fixed-size fingerprint. With SHA-256, changing one character changes the whole result.

```python
import hashlib

print(hashlib.sha256(b"pay 100").hexdigest()[:16])
print(hashlib.sha256(b"pay 900").hexdigest()[:16])
```

A matching hash tells you the data is the same. It does not tell you who made it, because anyone can hash anything.

?> An attacker changes a message and also sends the SHA-256 of the new message. Does comparing the hash catch it?
- Yes, SHA-256 cannot be forged
+ No, the attacker computed a correct hash for their own message
- Yes, if the message is long enough
hint: Who is allowed to run a hash function?
why: A plain hash needs no secret, so whoever changes the message can make a fresh hash to match.

## HMAC: a hash with a key

**HMAC** mixes a secret key into the hash. Only someone who has the key can make a tag that matches.

```python
import hashlib
import hmac

key = b"shared-secret"
tag = hmac.new(key, b"pay 100", hashlib.sha256).hexdigest()
print(len(tag))                                        # 64
```

Webhooks often work like this: the sender puts the tag in a header, and you compute it again over the bytes you received.

?> What must the receiver have to check an HMAC tag?
- Only the message and the tag
- The sender's password
+ The message, the tag and the same secret key
hint: The tag is made from two inputs.
why: The receiver repeats the calculation with the shared key and compares the results.

## Compare without leaking

`==` may stop at the first character that differs. An attacker who measures time carefully can learn a tag piece by piece. Use `hmac.compare_digest`, which is built so the time does not depend on where the difference is.

```python
import hmac

expected = "9f2c"
print(hmac.compare_digest(expected, "9f2c"))   # True
print(hmac.compare_digest(expected, "0000"))   # False
```

?> Which line is the safe check?
- `if received == expected:`
+ `if hmac.compare_digest(received, expected):`
- `if expected.startswith(received):`
hint: One of them is made for secrets.
why: compare_digest avoids stopping early. The last line would even accept an empty string.

## Signatures with two keys

With HMAC, everyone who can check a tag can also make one. A **digital signature** uses a private key to sign and a public key to check, so the checker cannot forge. Software updates and TLS certificates work this way.

?> A company publishes updates that millions of people must verify. What fits?
- HMAC, with the key inside the app
+ A digital signature, with only the public key inside the app
- A plain SHA-256 next to the download
hint: Assume anyone can read what is inside the app.
why: A key shipped in the app can be pulled out and used to sign fake updates. A public key can only check.
