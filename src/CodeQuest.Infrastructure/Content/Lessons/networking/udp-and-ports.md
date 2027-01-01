## Which program?

An IP address gets a packet to a computer. A **port**, a number from 0 to 65535, gets the data to the right **program** on it. A server listens on a known port, such as 53 for DNS or 443 for HTTPS. The client usually gets a temporary port.

?> What is a port number for?
+ To pick the program that should get the data
- To pick the network cable
- To find the computer
hint: One computer runs many programs.
why: The address finds the machine, the port finds the program.

## A tiny header

**UDP** adds only 8 bytes: source port, destination port, length and checksum. Each is 2 bytes, biggest byte first, called **network byte order**.

```python
header = bytes.fromhex("d431003500120000")
print(int.from_bytes(header[0:2], "big"))   # 54321
print(int.from_bytes(header[2:4], "big"))   # 53
print(int.from_bytes(header[4:6], "big"))   # 18
```

The length counts the header and the data together.

?> A UDP datagram has a length of 18. How many bytes of data does it carry?
+ 10
- 18
- 26
hint: The header is 8 bytes.
why: 18 − 8 = 10.

## No promises

UDP sends a **datagram** and forgets it. It may be lost, arrive twice or arrive out of order, and UDP will not tell you. That makes it quick and simple, which suits DNS questions, voice and games.

?> What happens if a UDP datagram is lost?
+ UDP does nothing; the program must cope
- UDP sends it again
- The connection closes
hint: UDP keeps no record of what it sent.
why: Resending is the program's job if it matters.
