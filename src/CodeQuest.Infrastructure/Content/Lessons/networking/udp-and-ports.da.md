## Hvilket program?

En IP-adresse får en pakke frem til en computer. En **port**, et tal fra 0 til 65535, får dataene til det rigtige **program** på den. En server lytter på en kendt port, fx 53 til DNS eller 443 til HTTPS. Klienten får som regel en midlertidig port.

?> Hvad bruges et portnummer til?
+ At vælge det program, der skal have dataene
- At vælge netværkskablet
- At finde computeren
hint: Én computer kører mange programmer.
why: Adressen finder maskinen, porten finder programmet.

## En lille header

**UDP** tilføjer kun 8 byte: afsenderport, modtagerport, længde og checksum. Hver er 2 byte med den største byte først, kaldet **network byte order**.

```python
header = bytes.fromhex("d431003500120000")
print(int.from_bytes(header[0:2], "big"))   # 54321
print(int.from_bytes(header[2:4], "big"))   # 53
print(int.from_bytes(header[4:6], "big"))   # 18
```

Længden tæller header og data sammen.

?> Et UDP-datagram har længden 18. Hvor mange byte data bærer det?
+ 10
- 18
- 26
hint: Headeren er 8 byte.
why: 18 − 8 = 10.

## Ingen løfter

UDP sender et **datagram** og glemmer det. Det kan blive væk, komme to gange eller komme i forkert rækkefølge, og UDP siger det ikke. Det gør den hurtig og enkel, hvilket passer til DNS-opslag, tale og spil.

?> Hvad sker der, hvis et UDP-datagram bliver væk?
+ UDP gør ingenting; programmet må klare det
- UDP sender det igen
- Forbindelsen lukkes
hint: UDP gemmer ikke, hvad den har sendt.
why: Det er programmets opgave at sende igen, hvis det betyder noget.
