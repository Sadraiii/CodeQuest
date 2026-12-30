## To spørgsmål til hver request

**Authentication** (godkendelse) spørger, hvem der kalder. **Authorization** (adgangskontrol) spørger, om den bruger må gøre netop det her. En app kan klare det første rigtigt og stadig udlevere alles data til enhver, der er logget ind.

Statuskoderne følger samme opdeling. `401 Unauthorized` betyder trods navnet, at serveren ikke ved, hvem du er. `403 Forbidden` betyder, at den godt ved det, og at svaret er nej. Nogle apps svarer `404 Not Found` i stedet for 403, så en fremmed ikke kan finde ud af, hvilke poster der findes.

Brudt adgangskontrol (broken access control) er nummer et på [OWASP Top 10:2025](https://top10.owasp.org/2025/A01_2025-Broken_Access_Control/), OWASP's liste over de alvorligste risici i webapplikationer.

?> Grace er logget ind og beder om en anden kundes faktura. Serveren sender den. Hvad fejlede?
- Authentication, fordi serveren skulle have afvist Graces adgangskode
+ Authorization, fordi serveren aldrig tjekkede, om fakturaen var Graces
- Kryptering, fordi fakturaen skulle have været sendt over TLS
- Ingenting, fordi Grace havde et gyldigt login
hint: Serveren ved helt korrekt, at den taler med Grace.
why: Et login fastslår kun, hvem man er. Om den person må læse netop den faktura, er et selvstændigt tjek, og det manglede.

## Skift ID'et ud

Din app viser din faktura på `/api/invoices/1042`. Hvad sker der, hvis du beder om 1043?

```python
# Sårbar: enhver bruger, der er logget ind, kan læse alle fakturaer
@app.get("/api/invoices/<int:invoice_id>")
@login_required
def get_invoice(invoice_id):
    return db.find_invoice(invoice_id)
```

```python
# Rettet: opslaget tager ejeren med
@app.get("/api/invoices/<int:invoice_id>")
@login_required
def get_invoice(invoice_id):
    invoice = db.find_invoice(invoice_id, owner_id=current_user.id)
    if invoice is None:
        abort(404)
    return invoice
```

Fejlen kaldes som regel **IDOR** (insecure direct object reference). [OWASP API Security Top 10](https://api-security.owasp.org/editions/2023/en/0xa1-broken-object-level-authorization/) kalder den **broken object level authorization** og sætter den øverst.

Tilfældige ID'er som GUID'er er sværere at gætte, men ID'er slipper ud gennem links, logfiler og skærmbilleder. Behold tjekket af ejerskabet.

?> Et team skifter numrene 1042, 1043 og så videre ud med tilfældige GUID'er og ændrer ikke andet. Hvad gælder?
- Fejlen er rettet, fordi ingen kan gætte en GUID
- Fejlen er rettet, hvis sitet også bruger HTTPS
+ Enhver, der får fat i en anden brugers GUID, kan stadig læse den faktura
- Fejlen flytter fra serveren til browseren
hint: Tænk på et ID, der ikke er gættet, men kopieret et sted fra.
why: Serveren udleverer stadig enhver faktura til enhver, der kan nævne den. Et tilfældigt ID gør kun navnet sværere at finde.

## Handlinger og felter

Det er ikke nok at tjekke selve posten. Hver **handling** skal tjekkes for sig: en bruger, der må læse en ordre, må ikke nødvendigvis slette den. Det hjælper ikke at skjule sletteknappen, for en request kan skrives i hånden.

Det samme gælder **felter**. Hvis serveren kopierer alle egenskaber i requestens body over på brugeren, kan afsenderen tilføje en, som formularen aldrig havde:

```json
{ "displayName": "Ada", "role": "admin" }
```

Det kaldes ofte **mass assignment**. I C# binder du til en lille type, der kun rummer de felter, en bruger må ændre:

```csharp
record ProfileUpdate(string DisplayName);

app.MapPut("/me", (ProfileUpdate update, ClaimsPrincipal user, ProfileStore store) =>
    store.Rename(user.FindFirstValue(ClaimTypes.NameIdentifier)!, update.DisplayName))
    .RequireAuthorization();
```

En `role` i bodyen har ingen steder at ende, og profilens ID kommer fra login, ikke fra requesten.

?> Hvilken ændring forhindrer en bruger i at gøre sig selv til admin via profilformularen?
- At fjerne rollefeltet fra HTML-formularen
- At tjekke i JavaScript, at body ikke har nogen `role`
- At sende opdateringen med POST i stedet for PUT
+ At serveren kun tager imod de felter, en bruger har lov til at ændre
hint: Angriberen behøver ikke bruge din side for at sende requesten.
why: Kun serveren bestemmer, hvad der bliver gemt. Den skal selv udvælge de tilladte felter og ignorere eller afvise resten.

## Nej som udgangspunkt

Hvis adgangskontrollen skrives forfra i hver request-handler, bliver den glemt i en af dem. Indret det, så et nyt endpoint er lukket, indtil nogen åbner det.

I ASP.NET Core kan du kræve en bruger, der er logget ind, alle steder, hvor et endpoint ikke siger andet:

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());
```

Det dækker authentication. Ejerskab og roller skal stadig have deres egne regler, helst samlet ét sted, som alle request-handlere kalder:

```python
def can(user, action, invoice):
    if user.role == "admin":
        return action in {"read", "delete"}
    if user.role == "support":
        return action == "read"
    return action == "read" and invoice.owner_id == user.id
```

Alt, der ikke udtrykkeligt er tilladt, ender i `False`. Log også afslagene: en bruger, der samler hundredvis af dem, er værd at kigge på.

?> En udvikler tilføjer en ny rolle, `auditor`, og glemmer at opdatere `can`. Hvad kan en auditor gøre med andres fakturaer?
+ Ingenting, for funktionen tillader kun det, den nævner
- Læse dem, fordi ukendte roller behandles som support
- Alt, fordi ingen regel forbyder det
- Programmet går ned på den ukendte rolle
hint: Følg de tre grene med en `role`, som ingen af dem nævner.
why: En auditor ender på den sidste linje, som kun tillader at læse sin egen faktura. En glemt regel giver et afslag, og det skal nogen nok melde.

## Prøv med to konti

Den grundlæggende test er enkel. Opret to brugere, A og B. Log ind som A, skriv alle ID'er og URL'er ned, log derefter ind som B, og bed om A's ting. Prøv alle metoder, ikke kun GET.

Øv dig på en bevidst sårbar butik på din egen maskine. OWASP Juice Shop kører i Docker, og denne kommando gør den kun tilgængelig fra din egen computer: Lav det på en computer: en telefon kan ikke køre laboratoriet.

```bash
docker run --rm -p 127.0.0.1:3000:3000 bkimminich/juice-shop
```

**Burp Suite Community** er en gratis proxy, der sidder mellem din browser og appen. Den viser hver request, og med værktøjet Repeater kan du ændre en og sende den igen. PortSwigger, firmaet bag Burp, har gratis [øvelser i adgangskontrol](https://portswigger.net/web-security/access-control) i sit Web Security Academy.

Test kun systemer, du selv ejer, eller som du har skriftlig tilladelse til at teste, med systemer, datoer og metoder angivet. At du arbejder for firmaet bag systemet, er ikke sådan en tilladelse.

?> Du opdager, at din arbejdsgivers HR-system har et medarbejdernummer i URL'en. Hvad gør du først?
- Skifter nummeret en enkelt gang for at bekræfte problemet, før du melder det
- Kører testen hjemmefra, så den ikke forstyrrer nogen
+ Melder det, du har set, til systemets ejer og prøver ikke andre numre uden skriftlig tilladelse
- Ingenting, da interne systemer ikke er udsat for angribere
hint: Hvilken af mulighederne læser data, du aldrig har fået adgang til?
why: At åbne en anden persons post er allerede uautoriseret adgang, også kun én gang. Du kan melde det mønster, du har set, uden at prøve det af.
