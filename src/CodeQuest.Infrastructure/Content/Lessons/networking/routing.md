## The routing table

A **router** joins networks. Its **routing table** lists networks and where to send packets for each one, the **next hop**. Your own computer has a small table too.

| Network | Next hop |
| --- | --- |
| 192.168.1.0/24 | deliver directly |
| 0.0.0.0/0 | 192.168.1.1 |

?> What is `0.0.0.0/0` used for?
+ Anything no other route matches
- The router itself
- Broken addresses
hint: A prefix of 0 bits matches every address.
why: It is the default route.

## Longest prefix wins

Several routes can match one address. The router takes the **most specific** one, the longest prefix.

```python
import ipaddress

routes = ["10.0.0.0/8", "10.1.0.0/16", "0.0.0.0/0"]
address = ipaddress.ip_address("10.1.2.3")
matching = [ipaddress.ip_network(r) for r in routes
            if address in ipaddress.ip_network(r)]
print(max(matching, key=lambda n: n.prefixlen))   # 10.1.0.0/16
```

?> Two routes match: `10.0.0.0/8` and `10.1.0.0/16`. Which is used?
+ 10.1.0.0/16
- 10.0.0.0/8
- The one listed first
hint: Which one says more about the address?
why: The longer prefix is the more specific route.

## Time to live

Every IPv4 packet carries a **TTL**. Each router takes off 1, and a packet that reaches 0 is thrown away, so a packet cannot circle for ever. The router usually sends back an **ICMP** "time exceeded" message.

?> Why does a packet carry a TTL?
+ So a routing loop cannot keep it alive for ever
- To measure the time of day
- To encrypt it
hint: Think of two routers that send it back and forth.
why: Each hop lowers it until the packet is discarded.
