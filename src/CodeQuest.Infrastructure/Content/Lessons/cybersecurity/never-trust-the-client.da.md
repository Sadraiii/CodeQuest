## Hvad der sker, når du åbner en side

To programmer taler sammen. **Klienten** (din browser) beder om noget. **Serveren** (et program på en anden computer) bestemmer, hvad den sender tilbage.

Når du åbner `https://shop.example/`:

1. DNS oversætter navnet `shop.example` til en IP-adresse, som udpeger en maskine på netværket.
2. Klienten åbner en TCP-forbindelse til en **port** på den adresse. Porten udpeger ét program på maskinen. HTTPS bruger normalt port 443.
3. TLS krypterer forbindelsen, og klienten kontrollerer serverens certifikat.
4. Klienten sender en HTTP-**request**, og serveren svarer med et **svar**.

```text
POST /order HTTP/1.1
Host: shop.example
Content-Type: application/x-www-form-urlencoded
Content-Length: 22

item=laptop&quantity=1
```

TLS beskytter data, mens de er undervejs. Det forhindrer, at nogen på vejen læser eller ændrer dem. Det siger intet om, hvorvidt afsenderen har skrevet ærlige værdier i dem.

?> Hvad føjer et portnummer til en IP-adresse?
- Det krypterer de data, der sendes til adressen
- Det navngiver computeren på det lokale netværk
+ Det vælger, hvilket program på maskinen der skal have forbindelsen
- Det beviser, at serveren er den, den udgiver sig for at være
hint: En maskine kan køre en webserver og en mailserver på samme tid på den samme adresse.
why: IP-adressen får trafikken frem til maskinen, og porten får den frem til ét program, der lytter der.

## Klienten kan sende hvad som helst

Din browser er kun én mulig klient. En request er bare tekst, og alle kan skrive den i hånden, ændre den i browserens udviklerværktøjer eller sende den fra et script.

Derfor hjælper skjulte felter, deaktiverede knapper, `max="5"` på et inputfelt og tjek i JavaScript de ærlige brugere og stopper ingen andre. De kører på klientens side, hvor brugeren bestemmer.

Fire begreber, som du vil møde igen og igen:

| Begreb | Betydning |
|---|---|
| Trust boundary (tillidsgrænse) | Stregen, hvor data går fra noget, du ikke styrer, til noget, du styrer, for eksempel fra browser til server |
| Attack surface (angrebsflade) | Alle de steder, hvor nogen kan sende input til systemet |
| Vulnerability (sårbarhed) | En svaghed, der lader nogen gøre noget, de ikke må |
| Exploit | De trin eller den kode, der udnytter en sårbarhed |

Reglen for hele dette forløb: alle sikkerhedsbeslutninger træffes på serveren.

?> En butik bruger HTTPS overalt. Forhindrer det en kunde i at bestille en bærbar til 1200 dollars for 1 dollar?
- Ja, TLS afviser requests, der er blevet redigeret
- Ja, så længe certifikatet er gyldigt
+ Nej, kunden er den ene ende af den krypterede forbindelse og vælger selv, hvad der sendes ind i den
- Nej, for HTTPS krypterer kun serverens svar
hint: Tænk over, hvem der har nøglen til sin egen ende af forbindelsen.
why: TLS beskytter vejen mellem klient og server. Kunden er klienten, så den ændrede pris bliver krypteret og leveret helt korrekt.

## En ferieansøgning, der stoler på browseren

En intern app til ferieansøgninger skjuler knappen Approve for almindelige medarbejdere. Siden sender et felt, der hedder `isManager`, og serveren tror på det:

```javascript
// Sårbar: klienten fortæller selv, hvem den er
app.post("/leave/approve", (req, res) => {
  if (req.body.isManager === "true") {
    approveLeave(req.body.requestId);
    return res.send("Approved");
  }
  res.status(403).send("Not allowed");
});
```

Alle, der kan nå appen, kan føje `isManager=true` til en request. At skjule knappen ændrede ingenting.

```javascript
// Rettet: serveren slår op, hvad den allerede ved
app.post("/leave/approve", requireLogin, (req, res) => {
  const user = findUser(req.session.userId);
  const leave = findLeave(req.body.requestId);
  if (!leave || leave.managerId !== user.id) {
    return res.status(403).send("Not allowed");
  }
  approveLeave(leave.id);
  res.send("Approved");
});
```

Identiteten kommer nu fra sessionen, som serveren oprettede ved login. Rettelsen tjekker også, at brugeren er leder for **netop denne** ansøgning. Det er ikke nok at være leder for et andet team.

Vil du lede efter den slags fejl i et system, du har lov til at teste, så skriv hver værdi ned, som klienten sender, og spørg om hver af dem: hvad nu hvis den er løgn, og ville serveren opdage det?

?> En app til udlæg modtager disse fire værdier fra browseren. Hvilken er farligst at bruge uden at tjekke den på serveren?
- Fritekstbeskrivelsen af udlægget
+ En `approvalLimit`, der bestemmer, hvor meget brugeren må godkende
- Det farvetema, brugeren har valgt
- Sidetallet i listen over udlæg
hint: Spørg, hvad nogen vinder ved at lyve om hver værdi.
why: En grænse, som klienten sender, er en sikkerhedsbeslutning truffet af klienten. Serveren skal læse grænsen i sine egne data.

## Sæt øvebutikken op

Nu skal du angribe en lille butik, der med vilje er lavet med fejl. Den kører på din egen computer og lytter kun på `127.0.0.1`, så ingen anden maskine kan nå den. Lav denne del på en computer med Python. En telefon kan ikke køre butikken.

1. [Hent shop.py](/labs/shop.py), og gem filen i en tom mappe.
2. Åbn en terminal i mappen, og kør `python shop.py` (på Linux eller macOS hedder kommandoen måske `python3 shop.py`).
3. Åbn `http://127.0.0.1:8000` i din browser.
4. Stop den med Ctrl+C, når du er færdig. Gør den aldrig tilgængelig fra et netværk.

Begynd med at købe en bærbar på den normale måde. Tryk F12, åbn fanen **Network** (Netværk), bestil, klik så på requesten `order`, og læs dens payload. Det er præcis, hvad din browser fortalte serveren.

Det er dit eget laboratorium, og derfor må du angribe det. At du arbejder for en virksomhed, giver dig ikke lov til at teste dens systemer. Det kræver en skriftlig tilladelse, der nævner systemerne, datoerne og metoderne.

?> Hvor kan du se de værdier, din browser faktisk sendte med en bestilling?
- I den synlige tekst på siden
- I serverens certifikat
+ I requestens payload på fanen Network
- I browserens bogmærker
hint: Du skal se selve requesten og ikke det, siden valgte at vise dig.
why: Fanen Network viser hver request, browseren har sendt, med headere og den body, der fulgte med.

## Bryd øvebutikken

Dine opgaver:

1. Få butikken til at acceptere en bestilling på en bærbar til 1 dollar uden at redigere `shop.py`.
2. Find endnu en fejl, af en anden slags, i den måde bestillinger håndteres på.
3. Ret begge fejl i `shop.py`, genstart butikken, og gentag dine angreb for at bevise, at de nu slår fejl.

Skriv derefter dit første fund på fem linjer:

```text
Titel:
Hvad der er galt:
Trin til at genskabe:
Konsekvens for forretningen:
Anbefalet rettelse:
```

Arbejd med det i 20 minutter, før du læser hintene herunder. Tag dem ét ad gangen.

**Hint 1.** Sammenlign de felter, din browser sendte, med de felter, du kan se på siden.

**Hint 2.** Du kan sende en formular uden en browser. I PowerShell bruger du `curl.exe`, på Linux eller macOS `curl`. Skift navne, værdier og sti ud med dem, du så:

```text
curl.exe -d "name=value&other=value" http://127.0.0.1:8000/path
```

**Hint 3.** Siden begrænser et af felterne. Gør serveren det?

?> Du har kun gjort feltet skrivebeskyttet på siden. Er hullet lukket?
- Ja, browseren kan ikke længere sende en anden værdi
+ Nej, serveren accepterer stadig, hvad der end står i en request
- Ja, så længe butikken også bruger HTTPS
hint: Tænk på, hvilken side af tillidsgrænsen din ændring ligger på.
why: En request kan skrives i hånden, så kun et tjek på serveren stopper den.
