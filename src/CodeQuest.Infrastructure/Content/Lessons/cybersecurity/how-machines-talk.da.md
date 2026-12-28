## Navne og adresser

Maskiner finder hinanden med en **IP-adresse**. En IPv4-adresse ser sådan ud: `192.168.56.10`. Mennesker bruger navne, og **DNS** er det system, der slår et navn op og returnerer dets adresser.

```text
nslookup example.com
ip addr        (Linux: dine egne adresser)
ipconfig       (Windows: dine egne adresser)
```

Nogle IPv4-intervaller er reserveret til private netværk og routes ikke på det offentlige internet: `10.0.0.0/8`, `172.16.0.0/12` og `192.168.0.0/16`. Tallet efter skråstregen angiver, hvor mange af de første bit der ligger fast, så `192.168.56.0/24` dækker `192.168.56.0` til `192.168.56.255`.

`127.0.0.1` er **loopback**: maskinen, der taler med sig selv. Trafikken forlader aldrig computeren.

?> Hvilken af disse adresser ligger på et privat netværk?
- `8.8.8.8`
- `172.200.1.5`
+ `172.20.1.5`
- `193.168.0.1`
hint: `172.16.0.0/12` dækker ikke alle adresser, der begynder med 172. Regn ud, hvor intervallet slutter.
why: `172.16.0.0/12` går fra `172.16.0.0` til `172.31.255.255`, så `172.20.1.5` ligger inden for det.

## Porte og programmer, der lytter

**TCP** giver to programmer en pålidelig strøm af bytes i den rigtige rækkefølge. Forbindelsen begynder med et handshake i tre trin: SYN, SYN-ACK, ACK. **UDP** sender enkelte datagrammer uden handshake og uden garanti for levering; DNS-opslag bruger det normalt.

Et serverprogram **lytter** på en adresse og en port. Adressen betyder lige så meget som nummeret:

| Lytter på | Hvem kan forbinde |
|---|---|
| `127.0.0.1:8000` | Kun programmer på den samme maskine |
| `192.168.56.10:8000` | Maskiner, der kan nå det netværksinterface |
| `0.0.0.0:8000` | Alle, der kan nå en hvilken som helst af maskinens IPv4-adresser |

Se, hvad der lytter på din egen computer:

```text
ss -tlnp                                  (Linux)
Get-NetTCPConnection -State Listen        (Windows PowerShell)
```

Hver port, der lyttes på, er en vej ind og hører derfor med til angrebsfladen. Ser du et program der, som du ikke havde ventet, bør du finde ud af, hvad det er.

?> En database til en webapp på den samme maskine lytter på `0.0.0.0`. Hvad er den bedste første ændring?
- Flyt den til et højere portnummer
+ Få den til at lytte på `127.0.0.1`
- Slå DNS til for den
- Omdøb databasen
hint: Hvem har faktisk brug for at forbinde til den?
why: Kun webappen på samme maskine har brug for den, så loopback er nok. Et andet portnummer ville stadig være åbent mod netværket.

## Hvad TLS gør

TLS ligger oven på TCP. HTTPS er HTTP sendt inde i TLS. Det giver dig tre ting:

- **Fortrolighed:** andre på vejen kan ikke læse indholdet.
- **Integritet:** ændringer undervejs bliver opdaget.
- **Autentifikation af serveren:** dens certifikat, signeret af en udsteder, som din maskine stoler på, passer til det navn, du bad om.

En, der kigger med, kan stadig se, hvilke IP-adresser der taler sammen, på hvilken port, hvornår og hvor meget. Servernavnet er normalt også synligt i den første TLS-besked.

En certifikatadvarsel betyder, at det tredje punkt slog fejl. Klikker du forbi den, opgiver du det eneste bevis på, at du har fat i den rigtige server.

?> Du ser HTTPS og et gyldigt certifikat for `paypa1.example`. Hvad er dermed bevist?
- At siden drives af en troværdig virksomhed
- At siden ikke har nogen sårbarheder
+ At du har en krypteret forbindelse til den, der råder over det navn
- At din egen computer er fri for malware
hint: Læs navnet bogstav for bogstav, og spørg, hvad certifikatet står inde for.
why: Et certifikat knytter en nøgle til et navn. Det siger ikke, at ejeren af navnet er ærlig, og navne, der ligner andre, kan have gyldige certifikater.

## Firewalls

En **firewall** bestemmer, hvilke forbindelser der er tilladt, ud fra blandt andet retning, afsenderadresse, destinationsport og protokol. En god politik for indgående trafik er at blokere alt og derefter tillade det nødvendige.

På Linux med `ufw` tillader dette kun SSH fra et laboratorienetværk:

```text
sudo ufw default deny incoming
sudo ufw allow from 192.168.56.0/24 to any port 22 proto tcp
sudo ufw enable
```

Gør det på en VM i dit laboratorium. På en ekstern maskine låser du dig selv ude, hvis du slår en firewall til uden en regel for SSH.

På Windows er Windows Defender Firewall slået til som standard og blokerer allerede uopfordrede indgående forbindelser, som ingen regel tillader.

En blokeret port kan opføre sig på to måder. En firewall, der **dropper** pakker, er tavs, og klienten venter, til der kommer timeout. En, der **afviser** (reject), svarer straks med et nej.

?> Et forsøg på at forbinde hænger længe og ender med timeout. Hvilken forklaring passer bedst?
- Et program accepterede forbindelsen og lukkede den
- Maskinen svarede, at intet lytter på porten
+ En firewall dropper pakkerne uden at svare
- DNS-navnet findes ikke
hint: Hvilken af dem ville slet ikke sende noget tilbage?
why: Tavshed indtil timeout er typisk for droppede pakker. En lukket port uden firewall svarer normalt med det samme med en reset.

## Kig på trafikken

**Wireshark** viser de pakker, der passerer et netværksinterface. Optag kun trafik på dine egne maskiner og laboratorienetværk, eller hvor du har skriftlig tilladelse.

Med to VM'er i et laboratorium (lektionen om trusselsmodellering viser, hvordan du bygger det) starter du en testserver på den ene, fra en tom mappe og kun på dens laboratorieadresse:

```text
python3 -m http.server 8000 --bind 192.168.56.10
```

På den anden starter du en optagelse på laboratorieinterfacet og åbner `http://192.168.56.10:8000`. Prøv så disse visningsfiltre:

```text
tcp.port == 8000
tcp.flags.syn == 1
dns
```

Højreklik på en pakke, vælg **Follow** og derefter **TCP Stream**. Du kan læse hele requesten og svaret, fordi det er almindelig HTTP. Gør det samme mod en HTTPS-side, og indholdet er ulæseligt.

?> Hvilket visningsfilter viser kun trafik til eller fra TCP-port 8000?
- `port 8000 only`
+ `tcp.port == 8000`
- `ip.addr == 8000`
- `http.port: 8000`
hint: Et visningsfilter nævner et felt i en protokol og sammenligner det med en værdi.
why: `tcp.port` matcher både afsender- og destinationsport. `ip.addr` sammenligner IP-adresser.
