## Få en adresse

Når en enhed kommer på et netværk, giver **DHCP** den som regel en adresse, masken, standardgatewayen og DNS-serveren. De fire trin er **Discover, Offer, Request, Acknowledge**. Adressen er en **leje** (lease), der skal fornys.

?> Hvad er en DHCP-lease?
+ En adresse udlånt i en begrænset tid
- Et kabel
- En slags firewallregel
hint: Den løber ud, hvis den ikke fornys.
why: Serveren låner adressen ud og kan bruge den igen senere.

## Private adresser

Tre områder er gemt til private netværk: `10.0.0.0/8`, `172.16.0.0/12` og `192.168.0.0/16`. De routes ikke på det offentlige internet, så de samme bruges i millioner af hjem.

```python
import ipaddress

print(ipaddress.ip_address("192.168.1.5").is_private)   # True
print(ipaddress.ip_address("8.8.8.8").is_private)       # False
```

?> Hvilken af disse er en privat adresse?
+ 172.20.0.9
- 172.32.0.9
- 8.8.4.4
hint: Det andet private område går fra 172.16 til 172.31.
why: 172.20.0.9 ligger inden for 172.16.0.0/12.

## NAT

Din router skifter den private afsenderadresse ud med sin offentlige, og ofte også porten. Den noterer parret i en tabel, så svar finder tilbage. Det er **network address translation** med porte, ofte kaldet **PAT**.

?> Hvorfor ændrer routeren også afsenderporten?
+ To enheder kan bruge samme port, og svarene skal kunne skelnes
- Porte er hemmelige
- For at gøre pakken mindre
hint: Routeren har kun én offentlig adresse.
why: En unik offentlig port pr. forbindelse holder svarene adskilt.
