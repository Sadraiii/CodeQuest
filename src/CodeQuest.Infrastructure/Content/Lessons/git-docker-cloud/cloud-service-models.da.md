## Lej computere

**Cloud computing** betyder at leje regnekraft, lager og tjenester hos en udbyder som Azure, AWS eller Google Cloud og betale for det, man bruger.

- **IaaS**: virtuelle maskiner og netværk. Du passer styresystemet og alt ovenpå.
- **PaaS**: du kommer med koden, platformen kører den og holder styresystemet opdateret.
- **SaaS**: færdig software, du bare bruger, for eksempel webmail.

**Serverless** er en måde at køre kode på, hvor udbyderen starter og skalerer den for dig. Der er stadig servere; du administrerer dem bare ikke.

?> På hvilken model opdaterer du selv styresystemet?
+ IaaS
- PaaS
- SaaS
hint: Det er den, der giver dig en hel maskine.
why: Med en virtuel maskine driver udbyderen hardwaren, og du driver resten.

## Delt ansvar

Udbyderen sikrer bygninger og hardware. Din del afhænger af modellen, men dine **data**, dine **konti** og hvem der har **adgang**, er altid dit ansvar.

?> Hvad er dit ansvar selv med SaaS?
- At udskifte ødelagte diske
+ Hvem der kan logge ind, og hvad de kan se
- At bevogte datacentret
hint: Tænk på dine brugere.
why: Udbyderen kan ikke vide, hvem der skal have adgang til dine data.

## Regioner og zoner

En **region** er et geografisk område med datacentre. Mange regioner har flere **availability zones**, adskilte placeringer med egen strøm og køling. Kører appen i mere end én zone, holder den sig oppe, hvis én går ned.

En region tæt på brugerne giver kortere ventetid, og den kan have betydning for, hvor data lovligt må ligge.

?> Hvad beskytter en app, hvis ét datacenter mister strømmen?
+ At den kører i mere end én availability zone
- En længere adgangskode
- En større virtuel maskine i én zone
hint: Læg ikke det hele samme sted.
why: En anden zone har sin egen strøm, så en kopi dér bliver ved med at svare.
