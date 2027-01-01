## Getting an address

When a device joins a network, **DHCP** usually gives it an address, the mask, the default gateway and the DNS server. The four steps are **Discover, Offer, Request, Acknowledge**. The address is a **lease** that must be renewed.

?> What is a DHCP lease?
+ An address lent for a limited time
- A cable
- A kind of firewall rule
hint: It runs out unless renewed.
why: The server lends the address and can reuse it later.

## Private addresses

Three ranges are kept for private networks: `10.0.0.0/8`, `172.16.0.0/12` and `192.168.0.0/16`. They are not routed on the public internet, so the same ones are used in millions of homes.

```python
import ipaddress

print(ipaddress.ip_address("192.168.1.5").is_private)   # True
print(ipaddress.ip_address("8.8.8.8").is_private)       # False
```

?> Which of these is a private address?
+ 172.20.0.9
- 172.32.0.9
- 8.8.4.4
hint: The second private range is 172.16 to 172.31.
why: 172.20.0.9 is inside 172.16.0.0/12.

## NAT

Your router replaces the private source address with its public one, and often the port too. It notes the pair in a table so replies find their way back. This is **network address translation** with ports, often called **PAT**.

?> Why does the router change the source port as well?
+ Two devices may use the same port, and replies must be told apart
- Ports are secret
- To make the packet smaller
hint: The router has only one public address.
why: A unique public port per connection keeps the replies apart.
