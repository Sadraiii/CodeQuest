## Routingtabellen

En **router** forbinder netværk. Dens **routingtabel** viser netværk og hvor pakker til hvert af dem skal sendes hen, **næste hop**. Din egen computer har også en lille tabel.

| Netværk | Næste hop |
| --- | --- |
| 192.168.1.0/24 | aflever direkte |
| 0.0.0.0/0 | 192.168.1.1 |

?> Hvad bruges `0.0.0.0/0` til?
+ Alt, som ingen anden rute passer på
- Routeren selv
- Ødelagte adresser
hint: Et præfiks på 0 bit passer på alle adresser.
why: Det er standardruten.

## Det længste præfiks vinder

Flere ruter kan passe på én adresse. Routeren tager den **mest præcise**, det længste præfiks.

```python
import ipaddress

routes = ["10.0.0.0/8", "10.1.0.0/16", "0.0.0.0/0"]
address = ipaddress.ip_address("10.1.2.3")
matching = [ipaddress.ip_network(r) for r in routes
            if address in ipaddress.ip_network(r)]
print(max(matching, key=lambda n: n.prefixlen))   # 10.1.0.0/16
```

?> To ruter passer: `10.0.0.0/8` og `10.1.0.0/16`. Hvilken bruges?
+ 10.1.0.0/16
- 10.0.0.0/8
- Den, der står først
hint: Hvilken siger mest om adressen?
why: Det længste præfiks er den mest præcise rute.

## Time to live

Hver IPv4-pakke har en **TTL**. Hver router trækker 1 fra, og en pakke, der når 0, smides væk, så en pakke ikke kan køre i ring for evigt. Routeren sender som regel en **ICMP**-besked "time exceeded" tilbage.

?> Hvorfor har en pakke en TTL?
+ Så et routingloop ikke kan holde den i live for evigt
- For at måle, hvad klokken er
- For at kryptere den
hint: Tænk på to routere, der sender den frem og tilbage.
why: Hvert hop sænker den, indtil pakken kasseres.
