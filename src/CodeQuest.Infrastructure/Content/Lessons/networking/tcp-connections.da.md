## Håndtrykket

**TCP** giver to programmer en pålidelig strøm af byte. Før der sendes data, aftaler de at tale sammen med et **three-way handshake**: klienten sender `SYN`, serveren svarer `SYN-ACK`, og klienten sender `ACK`.

?> Sæt TCP-håndtrykket i rækkefølge, og slut med de første data.
```order
Klienten sender SYN
Serveren svarer SYN-ACK
Klienten sender ACK
Data løber
```
hint: Nogen skal spørge, før den anden kan sige ja.
why: SYN beder om forbindelse, SYN-ACK siger ja og spørger tilbage, ACK bekræfter, og så kan data løbe.

## Tilstande

Hver side holder en **tilstand**. En server går `LISTEN` → `SYN-RECEIVED` → `ESTABLISHED`. En klient går `CLOSED` → `SYN-SENT` → `ESTABLISHED`. Et program som dette kaldes en **tilstandsmaskine**: den næste tilstand afhænger af den nuværende og af, hvad der kommer ind.

```python
moves = {("CLOSED", "connect"): "SYN-SENT",
         ("SYN-SENT", "SYN-ACK"): "ESTABLISHED"}
state = "CLOSED"
for event in ["connect", "SYN-ACK"]:
    state = moves[(state, event)]
print(state)   # ESTABLISHED
```

?> Hvilken tilstand kan bære data begge veje?
+ ESTABLISHED
- LISTEN
- SYN-SENT
hint: Håndtrykket skal være færdigt.
why: Begge sider er enige, når forbindelsen er etableret.

## Farvel

Hver retning lukkes for sig med et `FIN`, som den anden side kvitterer for. Er noget helt galt, eller lytter intet på en port, svarer TCP med `RST`, en nulstilling, og forbindelsen slutter med det samme.

?> Du forbinder til en port, hvor intet program lytter. Hvad kommer der som regel tilbage?
+ En nulstilling (RST)
- Et FIN
- Et SYN-ACK
hint: Den anden side afviser med det samme.
why: Det er fejlen "connection refused", du ser. En firewall kan i stedet smide SYN væk uden et ord.
