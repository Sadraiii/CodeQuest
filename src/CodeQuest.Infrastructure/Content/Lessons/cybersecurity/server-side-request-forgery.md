## When the server fetches a URL

Link previews, webhooks and "import from address" features make your server request a URL that a user typed. In **server-side request forgery** (SSRF), the attacker types an address only your server can reach.

```text
http://127.0.0.1:8080/admin
http://192.168.1.1/
http://169.254.169.254/      cloud metadata, which can hand out credentials
```

?> Why can the attacker not just open these themselves?
- The addresses are secret
+ They only work from inside, where your server is
- Browsers block all numbers
hint: Where is `127.0.0.1` for your server?
why: Loopback, private and link-local addresses mean something inside a network. Your server stands there, the attacker does not.

## Allow what you expect

If the feature only needs a few sites, list them. Parse the URL with a real parser and compare the host exactly.

```python
from urllib.parse import urlsplit

url = "https://api.example.com@evil.test/x"
print(urlsplit(url).hostname)       # evil.test
print("api.example.com" in url)     # True, and that proves nothing
```

?> Which check holds up?
- `"api.example.com" in url`
- `url.startswith("https://api.example.com")`
+ `urlsplit(url).hostname == "api.example.com"`
hint: `https://api.example.com.evil.test` is a real address.
why: Only the parsed host name says where the request goes. The two text checks can be satisfied by another host.

## Addresses and redirects

When any public site must be allowed, check the address the name resolves to, and refuse everything that is not public.

```python
import ipaddress

for text in ["93.184.216.34", "10.0.0.5", "127.0.0.1", "169.254.169.254"]:
    print(text, ipaddress.ip_address(text).is_global)
```

It prints `True` only for the first. A name can point to a private address, and can change between your check and the request, so connect to the address you checked. A redirect is a new URL: check it again, or do not follow it.

?> A checked public URL answers with a redirect to `http://127.0.0.1/`. What should the fetcher do?
- Follow it, the first URL was checked
+ Check the new URL the same way, or refuse redirects
- Follow it, but only with GET
hint: Which URL was actually checked?
why: The check covered the first URL only. A redirect sends the request somewhere new.

## Layers

Put the fetcher where it cannot reach internal services: firewall rules for outgoing traffic, and no credentials it does not need. Do not return the raw response to the user.

?> Which is a good second layer?
- A longer timeout
+ A firewall that stops the fetcher from reaching internal addresses
- Logging the page title
hint: It should work even if the URL check is wrong.
why: Network rules hold even when the code has a mistake.
