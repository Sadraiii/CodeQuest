## The handshake

**TCP** gives two programs a reliable stream of bytes. Before any data, they agree to talk with a **three-way handshake**: the client sends `SYN`, the server answers `SYN-ACK`, and the client sends `ACK`.

?> Put the TCP handshake in order, ending with the first data.
```order
Client sends SYN
Server answers SYN-ACK
Client sends ACK
Data flows
```
hint: Someone has to ask before the other can agree.
why: SYN asks to connect, SYN-ACK agrees and asks back, ACK confirms, and then data can flow.

## States

Each side keeps a **state**. A server goes `LISTEN` → `SYN-RECEIVED` → `ESTABLISHED`. A client goes `CLOSED` → `SYN-SENT` → `ESTABLISHED`. A program like this is called a **state machine**: the next state depends on the current one and on what arrives.

```python
moves = {("CLOSED", "connect"): "SYN-SENT",
         ("SYN-SENT", "SYN-ACK"): "ESTABLISHED"}
state = "CLOSED"
for event in ["connect", "SYN-ACK"]:
    state = moves[(state, event)]
print(state)   # ESTABLISHED
```

?> Which state can carry data both ways?
+ ESTABLISHED
- LISTEN
- SYN-SENT
hint: The handshake must be finished.
why: Both sides have agreed once the connection is established.

## Saying goodbye

Each direction is closed on its own with a `FIN`, which the other side acknowledges. If something is badly wrong, or nothing is listening on a port, TCP answers with `RST`, a reset, and the connection ends at once.

?> You connect to a port where no program listens. What usually comes back?
+ A reset (RST)
- A FIN
- A SYN-ACK
hint: The other side refuses straight away.
why: That is the "connection refused" error you see. A firewall may instead drop the SYN silently.
