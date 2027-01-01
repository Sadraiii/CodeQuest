## Nedefra og op

Når "internettet er nede", så test ét trin ad gangen: er der et link, har du en adresse, kan du nå gatewayen, kan du nå en server på adressen, kan navnet slås op, svarer tjenesten? Det første trin, der fejler, viser, hvor du skal kigge.

?> Du kan nå en server på dens IP-adresse, men ikke på dens navn. Hvor kigger du?
+ DNS
- Kablet
- Gatewayen
hint: Kun navnet fejler.
why: Vejen gennem netværket virker, så det er opslaget, der er problemet.

## Ping og traceroute

`ping` sender en ICMP echo request og tager tid på svaret. `traceroute` (`tracert` på Windows) sender pakker med TTL 1, 2, 3 og så videre, så hver router på vejen melder sig. Et `*` betyder, at der ikke kom svar for det trin.

Nogle værter og firewalls ignorerer dem, så intet svar betyder ikke altid, at værten er nede.

?> Hvordan finder traceroute routerne på vejen?
+ Ved at sende pakker, hvis TTL løber ud ét hop længere hver gang
- Ved at spørge DNS om dem
- Ved at læse din routingtabel
hint: En router melder, når den må smide en pakke væk.
why: Hver udløbet TTL giver et "time exceeded"-svar fra den næste router.

## Læs symptomet

**Connection refused** betyder, at en maskine svarede, at intet lytter på den port. En **timeout** betyder slet intet svar: en firewall, en forkert adresse eller en brudt vej. En adresse, der starter med `169.254.`, betyder som regel, at enheden selv har valgt den, fordi ingen DHCP-server svarede.

?> Din bærbare har adressen `169.254.10.7`. Hvad er mest sandsynligt gået galt?
+ Den fik intet svar fra en DHCP-server
- DNS-serveren er langsom
- Websitet er nede
hint: Det er en link-local-adresse.
why: Enheden valgte selv en adresse, da DHCP fejlede.
