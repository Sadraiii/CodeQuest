## Når input bliver til kode

En database læser en forespørgsel som tekst i sproget SQL. Hvis du bygger teksten ved at klistre brugerens input ind i den, får brugeren lov at skrive en del af dit program.

```python
# Sårbar
query = f"SELECT id FROM users WHERE name = '{name}' AND pw_hash = '{pw_hash}'"
```

Med navnet `admin' --` modtager databasen:

```sql
SELECT id FROM users WHERE name = 'admin' --' AND pw_hash = '...'
```

Anførselstegnet afslutter strengen for tidligt, og `--` gør resten af linjen til en kommentar. Tjekket af adgangskoden er væk. Det er **SQL injection**, én slags injection, som er nummer fem på [OWASP Top 10:2025](https://owasp.org/Top10/2025/A05_2025-Injection/).

?> Hvad gør navnet `x' OR '1'='1` ved `WHERE name = '{name}'`?
- Leder efter en bruger, der bogstaveligt hedder `x' OR '1'='1`
+ Gør betingelsen sand for alle rækker
- Giver en syntaksfejl og returnerer ingenting
- Sletter tabellen `users`
hint: Skriv den færdige linje ud, og læs den som SQL.
why: Resultatet er `WHERE name = 'x' OR '1'='1'`. Den anden halvdel er altid sand, så alle rækker matcher.

## Parameteriserede forespørgsler

Send SQL og værdier hver for sig. Databasen fortolker først forespørgslen og behandler derefter hver værdi som data, uanset hvilke tegn den indeholder.

```python
row = con.execute(
    "SELECT id, pw_hash FROM users WHERE name = ?", (name,)
).fetchone()
```

```csharp
var command = new SqlCommand("SELECT Id FROM Users WHERE Name = @name", connection);
command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
```

Nu er `admin' --` bare et mærkeligt navn, som ingen bruger har. Det betyder også, at O'Brien kan logge ind.

En ORM som Entity Framework parameteriserer sine LINQ-forespørgsler. Det gør `FromSql` med en interpoleret streng også, men det gør `FromSqlRaw` med en streng, du selv har sat sammen, ikke. Stored procedures er kun sikre, hvis de ikke selv bygger SQL af strenge.

?> Hvorfor kan anførselstegn i input ikke skade en parameteriseret forespørgsel?
- Den fjerner alle anførselstegn fra input
- Den krypterer værdierne, før de sendes
+ Værdien bliver aldrig læst som en del af SQL-sætningen
- Den tager kun imod bogstaver og tal
hint: O'Briens navn når uændret frem til databasen.
why: Forespørgslens struktur ligger fast, før værdien bliver sat på. Intet i værdien kan tilføje en betingelse eller en kommentar.

## Det, parametre ikke kan

En pladsholder står for en **værdi**. Den kan ikke stå for et tabelnavn, et kolonnenavn eller `ASC`/`DESC`. Når brugeren vælger en sortering, oversætter du valget til tekst, du selv har skrevet:

```python
COLUMNS = {"name": "name", "price": "price"}
order_by = COLUMNS.get(sort, "name")
query = f"SELECT name, price FROM products ORDER BY {order_by}"
```

Kun dine egne strenge når ind i forespørgslen. Et ukendt valg får standardværdien.

Det løser ikke problemet at filtrere ord som `OR` eller `DROP` fra eller at escape anførselstegn i hånden. Det samme kan skrives på alt for mange måder, og almindelig tekst indeholder de ord.

?> En bruger må sortere en rapport efter en af tre kolonner. Hvad er den sikre måde?
- Send kolonnenavnet som en `?`-parameter til `ORDER BY`
- Fjern semikoloner fra kolonnenavnet, og sæt det ind
- Tjek i browseren, at man kun kan vælge de tre
+ Slå valget op i en fast liste på serveren, og indsæt din egen streng
hint: En pladsholder ville sortere efter en fast tekst, ikke efter en kolonne.
why: Med en allow-list ender ikke et eneste tegn fra brugeren i SQL-koden. `ORDER BY ?` sammenligner rækkerne på den samme værdi og sorterer ikke efter kolonnen.

## Mindst mulige rettigheder

Gå ud fra, at en forespørgsel et eller andet sted stadig er forkert. Hvad kan den nå? Det afhænger af den databasekonto, applikationen logger ind med.

```sql
-- SQL Server: webshoppen læser varer og opretter ordrer, ikke andet
CREATE USER shop_app FOR LOGIN shop_app;
GRANT SELECT ON dbo.Products TO shop_app;
GRANT INSERT ON dbo.Orders TO shop_app;
```

Applikationen må aldrig forbinde som `sa` eller en anden administrator. Giv adskilte dele hver deres konto, hold ændringer af skemaet ude af den konto, der bruges i drift, og hash adgangskoder, så en lækket tabel er mindre værd. Vis ikke databasens fejlbeskeder til brugerne. Skriv dem i loggen.

?> Der findes en injection i varesøgningen, og appens konto må kun lave `SELECT` på `Products`. Hvad har de begrænsede rettigheder givet?
+ Skaden er begrænset til det, kontoen kan nå
- Injection virker slet ikke længere
- Koden behøver ikke blive rettet
- Angriberen bliver automatisk logget ud
hint: Fejlen ligger stadig i koden. Det, der ændrer sig, er, hvad den kan røre ved.
why: Forespørgslen kan stadig injiceres og skal parameteriseres. Den begrænsede konto betyder, at den ikke kan slette tabeller eller læse kundedata, den aldrig har fået adgang til.

## Øv dig i et lab

DVWA (Damn Vulnerable Web Application) har en side med SQL injection og justerbar sværhedsgrad. Den er lavet til at blive brudt ind i, så hold den på din egen maskine. [Projektets Docker-opsætning](https://github.com/digininja/DVWA) lytter kun på localhost: Lav det på en computer: en telefon kan ikke køre laboratoriet.

```bash
git clone https://github.com/digininja/DVWA.git
cd DVWA
docker compose up -d
```

Åbn `http://localhost:4280`, log ind som `admin` med adgangskoden `password`, vælg **Setup DVWA** og **Create / Reset Database**, og log ind igen. Vælg det laveste niveau (low) under **DVWA Security**. Find injection, læs derefter kildekoden til det højeste, og se, hvad der er ændret. PortSwiggers [øvelser i SQL injection](https://portswigger.net/web-security/learning-paths/sql-injection) er et godt næste skridt.

Det samme input sendt til et site, du ikke har skriftlig tilladelse til at teste, er et angreb, uanset hvor harmløst du mener det.

?> Hvorfor må DVWA aldrig lægges på en offentlig server?
- Den er for langsom til mere end én bruger
- Licensen forbyder at hoste den
+ Enhver kunne bruge dens huller til at overtage maskinen
- Den holder op med at virke uden en localhost-adresse
hint: Hvad er den bygget til at indeholde?
why: Den er fuld af ægte sårbarheder. Står den på internettet, er den en vej ind på serveren og videre til alt, serveren kan nå.
