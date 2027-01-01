## Names to numbers

People remember `library.test`, computers need an address. **DNS** is the system that looks it up. Your computer asks a **resolver**, which asks the servers responsible for each part of the name, from the root down.

?> What does a resolver do for your computer?
+ Finds the answer for a name, asking other servers as needed
- Sends your web pages
- Gives your computer its MAC address
hint: Think of someone who looks things up for you.
why: The resolver does the legwork and hands back the answer.

## Records

A zone holds **records**. `A` gives an IPv4 address, `AAAA` an IPv6 address, `CNAME` says "this name is another name for that one", and `MX` names the mail server.

```python
records = {("shop.test", "CNAME"): "web.test",
           ("web.test", "A"): "203.0.113.7"}
name = "shop.test"
while (name, "CNAME") in records:
    name = records[(name, "CNAME")]
print(records[(name, "A")])   # 203.0.113.7
```

?> Which record type gives an IPv6 address?
+ AAAA
- A
- CNAME
hint: IPv6 addresses are four times as long as IPv4.
why: AAAA is the IPv6 address record.

## Caching

Every record has a **TTL**, the number of seconds it may be kept. Resolvers reuse an answer until it runs out. That is why a changed address can take a while to be seen everywhere.

?> A record has a TTL of 3600. How long may a resolver reuse it?
+ Up to one hour
- Exactly one day
- For ever
hint: The TTL is in seconds.
why: 3600 seconds is 60 minutes.
