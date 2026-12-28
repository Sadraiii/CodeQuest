## Names and addresses

Machines find each other by **IP address**. An IPv4 address looks like `192.168.56.10`. People use names, and **DNS** is the system that looks a name up and returns its addresses.

```text
nslookup example.com
ip addr        (Linux: your own addresses)
ipconfig       (Windows: your own addresses)
```

Some IPv4 ranges are reserved for private networks and are not routed on the public internet: `10.0.0.0/8`, `172.16.0.0/12` and `192.168.0.0/16`. The number after the slash says how many leading bits are fixed, so `192.168.56.0/24` covers `192.168.56.0` to `192.168.56.255`.

`127.0.0.1` is **loopback**: the machine talking to itself. It never leaves the computer.

?> Which of these addresses is on a private network?
- `8.8.8.8`
- `172.200.1.5`
+ `172.20.1.5`
- `193.168.0.1`
hint: `172.16.0.0/12` does not cover every address that starts with 172. Work out where it ends.
why: `172.16.0.0/12` runs from `172.16.0.0` to `172.31.255.255`, so `172.20.1.5` is inside it.

## Ports and listening programs

**TCP** gives two programs a reliable, ordered stream of bytes. It starts with a three-step handshake: SYN, SYN-ACK, ACK. **UDP** sends single datagrams with no handshake and no delivery guarantee; DNS lookups usually use it.

A server program **listens** on an address and a port. The address matters as much as the number:

| Listens on | Who can connect |
|---|---|
| `127.0.0.1:8000` | Only programs on the same machine |
| `192.168.56.10:8000` | Machines that can reach that network interface |
| `0.0.0.0:8000` | Anyone who can reach any IPv4 address of the machine |

See what is listening on your own computer:

```text
ss -tlnp                                  (Linux)
Get-NetTCPConnection -State Listen        (Windows PowerShell)
```

Every listening port is a way in, so it belongs to the attack surface. A program you did not expect to see there is worth understanding.

?> A database for a web app on the same machine listens on `0.0.0.0`. What is the best first change?
- Move it to a higher port number
+ Make it listen on `127.0.0.1`
- Turn on DNS for it
- Rename the database
hint: Who actually needs to connect to it?
why: Only the web app on the same machine needs it, so loopback is enough. Another port number would still be open to the network.

## What TLS does

TLS sits on top of TCP. HTTPS is HTTP sent inside TLS. It gives you three things:

- **Confidentiality:** others on the path cannot read the content.
- **Integrity:** changes on the way are detected.
- **Authentication of the server:** its certificate, signed by an authority your machine trusts, matches the name you asked for.

An observer can still see which IP addresses talk, on which port, when and how much. The server name is usually visible too, in the first TLS message.

A certificate warning means the third point failed. Clicking past it gives up the only proof that you reached the right server.

?> You see HTTPS and a valid certificate for `paypa1.example`. What has that proved?
- The site is run by a trustworthy business
- The site has no vulnerabilities
+ You have an encrypted connection to whoever controls that name
- Your own computer is free of malware
hint: Read the name letter by letter and ask what the certificate vouches for.
why: A certificate ties a key to a name. It does not say the owner of the name is honest, and look-alike names can have valid certificates.

## Firewalls

A **firewall** decides which connections are allowed, based on things such as direction, source address, destination port and protocol. A good inbound policy is to block everything and then allow what is needed.

On Linux with `ufw`, this allows SSH only from a lab network:

```text
sudo ufw default deny incoming
sudo ufw allow from 192.168.56.0/24 to any port 22 proto tcp
sudo ufw enable
```

Do this on a lab VM. On a remote machine, enabling a firewall without an SSH rule locks you out.

On Windows, Windows Defender Firewall is on by default and already blocks unsolicited inbound connections that no rule allows.

A blocked port can behave in two ways. A firewall that **drops** packets stays silent, and the client waits until it times out. One that **rejects** answers at once with a refusal.

?> A connection attempt hangs for a long time and then times out. Which explanation fits best?
- A program accepted the connection and closed it
- The machine answered that nothing listens on the port
+ A firewall is silently dropping the packets
- The DNS name does not exist
hint: Which of these would send nothing back at all?
why: Silence until the timeout is typical of dropped packets. A closed port without a firewall normally answers straight away with a reset.

## Watching the traffic

**Wireshark** shows the packets that pass a network interface. Capture only on your own machines and lab networks, or where you have written permission.

With two lab VMs (the threat modelling lesson shows how to build them), start a test server on one, from an empty folder, on its lab address only:

```text
python3 -m http.server 8000 --bind 192.168.56.10
```

On the other, start a capture on the lab interface and open `http://192.168.56.10:8000`. Then try these display filters:

```text
tcp.port == 8000
tcp.flags.syn == 1
dns
```

Right-click a packet and choose **Follow**, then **TCP Stream**. You can read the whole request and response, because this is plain HTTP. Do the same against an HTTPS site and the content is unreadable.

?> Which display filter shows only traffic to or from TCP port 8000?
- `port 8000 only`
+ `tcp.port == 8000`
- `ip.addr == 8000`
- `http.port: 8000`
hint: A display filter names a protocol field and compares it with a value.
why: `tcp.port` matches both source and destination port. `ip.addr` compares IP addresses.
