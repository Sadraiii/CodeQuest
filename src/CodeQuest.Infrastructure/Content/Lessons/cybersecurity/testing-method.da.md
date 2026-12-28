## Tilladelse og scope først

En test starter på papir. Før du sender en eneste pakke, skal du have skriftlig tilladelse fra en, der kan give den, og den skal nævne systemerne, datoerne og de tilladte metoder. At du arbejder for en virksomhed, giver dig ikke det. Når du øver dig, så brug kun dine egne maskiner og lab-VM'er.

Følg derefter den samme rækkefølge hver gang, og skriv hver kommando ned med klokkeslæt:

1. Reconnaissance: hvad findes der?
2. Scanning: hvad lytter?
3. Se nærmere: hvordan opfører det sig?
4. Bevis: er svagheden reel?
5. Rapportering: hvad skal rettes?

Reconnaissance betyder at samle fakta: navne, adresser, teknologier, loginsider, dokumentation. Noget af det er **passivt** (at læse offentlige DNS-poster eller organisationens egne sider), og noget er **aktivt** (at kontakte målet). På et host-only lab-netværk kan du finde dine maskiner sådan:

```bash
nmap -sn 192.168.56.0/24    # hvilke hosts svarer? ingen port-scanning
```

?> Under en test finder du en server mere, som ikke står i din tilladelse. Hvad gør du?
- Scanner den, da den tilhører den samme virksomhed
- Scanner den forsigtigt og udelader den af rapporten
+ Lader den være og spørger den ansvarlige for opgaven
- Tester den om natten, når ingen bruger den
hint: Sammenlign det, du har lyst til, med det, du faktisk har fået lov til.
why: Scope er listen på skrift. Alt andet kræver en ny skriftlig aftale, før du rører det, også selvom det tilhører den samme organisation.

## Scanning med Nmap

Nmap spørger en host, hvilke porte der svarer. Som standard tjekker den de 1.000 mest almindelige TCP-porte.

```bash
nmap -sV -p- -oN scan.txt 192.168.56.101
```

`-p-` scanner alle TCP-porte, `-sV` spørger hver åben port, hvilken service og version den kører, og `-oN` gemmer output i en fil.

- **open**: et program tager imod forbindelser.
- **closed**: hosten svarer, men intet lytter der.
- **filtered**: noget, for eksempel en firewall, blokerer proben, så Nmap kan ikke afgøre det.

Et versionsnummer er et spor. Banneret kan være forkert, eller rettelsen kan være lagt ind, uden at nummeret er ændret. Scanninger laver også trafik og kan forstyrre skrøbelige systemer, og det er en af grundene til, at datoer og metoder aftales på forhånd.

?> Nmap siger, at port 8080 er `filtered`. Hvad fortæller det dig?
- Der kører en webserver
- Intet lytter der
+ Noget stopper proberne, så tilstanden er ukendt
- Porten er sårbar
hint: Ordet beskriver, hvad der skete med Nmaps probe.
why: Der kom intet brugbart svar tilbage, så Nmap kan ikke sige, om et program lytter bag filteret.

## Se nærmere i hånden

Scannere finder kendte problemer. Fejl i din applikations egne regler findes ved at bruge den og ændre det, den sender.

Med **Burp Suite Community Edition** som proxy går din browsers requests gennem Burp, hvor du kan læse dem. Send en til **Repeater**, ændr én ting, send den igen, og sammenlign svarene:

```text
GET /api/orders/1041 HTTP/1.1
Host: 192.168.56.101
Cookie: session=<din egen testbruger>
```

Prøv en anden brugers ordrenummer (med to testkonti, du selv ejer), et negativt antal, et manglende felt, en admin-sti som almindelig bruger. **Wireshark** viser trafikken nedenunder, for eksempel om et login går ukrypteret over netværket. Filteret `ip.addr == 192.168.56.101` viser kun dit lab-mål.

PortSwigger Web Security Academy har gratis labs, der er bygget til netop den slags øvelse.

?> Hvorfor er manuel test nødvendig efter en automatisk scanning?
- Scannere kan ikke sende HTTP-requests
+ En scanner kender ikke din applikations regler, for eksempel hvem der ejer hvilken ordre
- Manuel test er hurtigere
- Burp Community scanner selv det hele
hint: Tænk på, hvad et værktøj skulle vide for at kalde et `200 OK`-svar forkert.
why: Et svar kan være helt normal HTTP og alligevel give en bruger en anden brugers data. Det ser kun den, der kender den tiltænkte regel.

## Metasploit mod et lab-mål

Metasploit er et framework med færdige moduler til at tjekke og udnytte kendte fejl. Øv dig på **Metasploitable 2**, en Linux-VM, der er sårbar med vilje. Giv den og din Kali-VM et **host-only**-netværk og intet andet. Slut den aldrig til dit netværk derhjemme eller på arbejdet eller til internettet.

```text
msfconsole
search vsftpd
use exploit/unix/ftp/vsftpd_234_backdoor
show options
set RHOSTS 192.168.56.101
run
```

`search` finder et modul, `use` vælger det, `show options` viser, hvad det skal bruge, og `run` starter det. Sæt det, som `show options` markerer som påkrævet. `RHOSTS` er målet. Står `LHOST` der også, er det din Kali-VM's egen adresse på host-only-netværket, som målet forbinder tilbage til.

Læs et moduls beskrivelse med `info`, før du kører det. Et exploit ændrer målet og kan få det til at gå ned, så i en rigtig opgave kræver det udtrykkelig tilladelse. Ofte er et versionsnummer og et ufarligt tjek nok til at rapportere.

?> Hvilken netværksopsætning er den rigtige til en Metasploitable-VM?
- Bridged, så den får en adresse fra din router
- Port forwarding fra internettet, så du kan øve dig hvor som helst
+ Host-only, delt med din angribende VM
- Gæstenetværket på arbejdet
hint: Den maskine er let at bryde ind i. Hvem skal kunne nå den?
why: Et host-only-netværk kan nås fra din computer og dens VM'er og ikke udefra.

## Skriv et fund

En fejl, som ingen kan genskabe, bliver sjældent rettet. Skriv hvert fund, så en udvikler, der ikke var med, kan følge det:

```text
Titel:      Enhver bruger, der er logget ind, kan læse andres ordrer
Hvor:       GET /api/orders/{id}
Trin:       1. Log ind som testbruger A
            2. Hent ordre 1041, som tilhører testbruger B
            3. Svaret er 200 med B's navn og adresse
Konsekvens: Kunders navne og adresser kan indsamles
Alvor:      Høj
Rettelse:   Tjek på serveren, at ordren tilhører den, der spørger
```

Skriv, hvad du har set, og hold gæt adskilt fra det. Brug testkonti, tag så få data, som det kræver at bevise pointen, og slør dem på skærmbilleder. Gentag de samme trin efter rettelsen for at bekræfte, at den virker.

?> Hvilken sætning hører hjemme i et fund?
- "Udviklerne er tydeligvis ligeglade med sikkerhed."
- "Serveren er nok hacket."
+ "Da jeg var logget ind som bruger A, gav en request efter ordre 1041 bruger B's adresse."
- "Alt ved API'et er usikkert."
hint: Hvilken af dem kan en anden person efterprøve?
why: Den siger hvem, hvad og resultatet, så det kan genskabes og testes igen.
