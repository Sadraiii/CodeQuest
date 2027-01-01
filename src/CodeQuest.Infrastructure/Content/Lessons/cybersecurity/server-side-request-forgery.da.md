## Når serveren henter en URL

Linkforhåndsvisninger, webhooks og "importér fra adresse" får din server til at hente en URL, som en bruger har skrevet. Ved **server-side request forgery** (SSRF) skriver angriberen en adresse, som kun din server kan nå.

```text
http://127.0.0.1:8080/admin
http://192.168.1.1/
http://169.254.169.254/      cloud metadata, which can hand out credentials
```

Den sidste er cloud-udbyderens metadatatjeneste, som kan udlevere adgangsoplysninger.

?> Hvorfor kan angriberen ikke bare åbne adresserne selv?
- Adresserne er hemmelige
+ De virker kun indefra, hvor din server står
- Browsere blokerer alle tal
hint: Hvor er `127.0.0.1` for din server?
why: Loopback, private og link-local adresser betyder kun noget inde i et netværk. Din server står derinde, angriberen gør ikke.

## Tillad det, du forventer

Har funktionen kun brug for få sider, så lav en liste over dem. Læs URL'en med en rigtig parser, og sammenlign værtsnavnet præcist.

```python
from urllib.parse import urlsplit

url = "https://api.example.com@evil.test/x"
print(urlsplit(url).hostname)       # evil.test
print("api.example.com" in url)     # True, and that proves nothing
```

?> Hvilket tjek holder?
- `"api.example.com" in url`
- `url.startswith("https://api.example.com")`
+ `urlsplit(url).hostname == "api.example.com"`
hint: `https://api.example.com.evil.test` er en rigtig adresse.
why: Kun det udlæste værtsnavn siger, hvor forespørgslen går hen. De to teksttjek kan opfyldes af en anden vært.

## Adresser og omdirigeringer

Skal alle offentlige sider være tilladt, så tjek den adresse, navnet peger på, og afvis alt, der ikke er offentligt.

```python
import ipaddress

for text in ["93.184.216.34", "10.0.0.5", "127.0.0.1", "169.254.169.254"]:
    print(text, ipaddress.ip_address(text).is_global)
```

Det skriver kun `True` for den første. Et navn kan pege på en privat adresse og kan skifte mellem dit tjek og forespørgslen, så forbind til den adresse, du har tjekket. En omdirigering er en ny URL: Tjek den igen, eller følg den ikke.

?> En tjekket offentlig URL svarer med en omdirigering til `http://127.0.0.1/`. Hvad skal hente-programmet gøre?
- Følge den, den første URL var jo tjekket
+ Tjekke den nye URL på samme måde eller afvise omdirigeringer
- Følge den, men kun med GET
hint: Hvilken URL blev faktisk tjekket?
why: Tjekket gjaldt kun den første URL. En omdirigering sender forespørgslen et nyt sted hen.

## Lag

Placér hente-programmet, så den ikke kan nå interne tjenester: firewallregler for udgående trafik og ingen adgangsoplysninger, den ikke har brug for. Send ikke det rå svar tilbage til brugeren.

?> Hvad er et godt ekstra lag?
- En længere timeout
+ En firewall, der forhindrer hente-programmet i at nå interne adresser
- At logge sidens titel
hint: Det skal virke, selv hvis URL-tjekket er forkert.
why: Netværksregler holder, selv når koden har en fejl.
