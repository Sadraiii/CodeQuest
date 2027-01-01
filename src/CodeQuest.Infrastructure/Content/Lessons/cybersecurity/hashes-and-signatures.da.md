## Et fingeraftryk af data

En **hashfunktion** laver en vilkårlig mængde data om til et kort fingeraftryk med fast længde. Med SHA-256 ændrer ét tegn hele resultatet.

```python
import hashlib

print(hashlib.sha256(b"pay 100").hexdigest()[:16])
print(hashlib.sha256(b"pay 900").hexdigest()[:16])
```

Når to hashes er ens, er dataene ens. Det siger ikke, hvem der har lavet dem, for alle kan hashe hvad som helst.

?> En angriber ændrer en besked og sender også SHA-256 af den nye besked. Opdager man det ved at sammenligne hashen?
- Ja, SHA-256 kan ikke forfalskes
+ Nej, angriberen har beregnet en korrekt hash af sin egen besked
- Ja, hvis beskeden er lang nok
hint: Hvem har lov til at køre en hashfunktion?
why: En almindelig hash kræver ingen hemmelighed, så den, der ændrer beskeden, kan bare lave en ny hash, der passer.

## HMAC: en hash med en nøgle

**HMAC** blander en hemmelig nøgle ind i hashen. Kun den, der har nøglen, kan lave et tag, der passer.

```python
import hashlib
import hmac

key = b"shared-secret"
tag = hmac.new(key, b"pay 100", hashlib.sha256).hexdigest()
print(len(tag))                                        # 64
```

Webhooks virker ofte sådan: Afsenderen lægger tagget i en header, og du beregner det igen ud fra de bytes, du har modtaget.

?> Hvad skal modtageren have for at tjekke et HMAC-tag?
- Kun beskeden og tagget
- Afsenderens adgangskode
+ Beskeden, tagget og den samme hemmelige nøgle
hint: Tagget laves ud fra to ting.
why: Modtageren gentager beregningen med den fælles nøgle og sammenligner resultaterne.

## Sammenlign uden at afsløre noget

`==` kan stoppe ved det første tegn, der er forskelligt. En angriber, der måler tiden omhyggeligt, kan lære et tag at kende stykke for stykke. Brug `hmac.compare_digest`, som er bygget, så tiden ikke afhænger af, hvor forskellen er.

```python
import hmac

expected = "9f2c"
print(hmac.compare_digest(expected, "9f2c"))   # True
print(hmac.compare_digest(expected, "0000"))   # False
```

?> Hvilken linje er det sikre tjek?
- `if received == expected:`
+ `if hmac.compare_digest(received, expected):`
- `if expected.startswith(received):`
hint: En af dem er lavet til hemmeligheder.
why: compare_digest stopper ikke tidligt. Den sidste linje ville endda godkende en tom streng.

## Signaturer med to nøgler

Med HMAC kan alle, der kan tjekke et tag, også lave et. En **digital signatur** bruger en privat nøgle til at signere og en offentlig nøgle til at tjekke, så den, der tjekker, ikke kan forfalske. Softwareopdateringer og TLS-certifikater virker sådan.

?> Et firma udgiver opdateringer, som millioner af mennesker skal kunne tjekke. Hvad passer?
- HMAC med nøglen inde i appen
+ En digital signatur, hvor kun den offentlige nøgle ligger i appen
- En almindelig SHA-256 ved siden af downloaden
hint: Gå ud fra, at alle kan læse, hvad der ligger i appen.
why: En nøgle, der sendes med appen, kan trækkes ud og bruges til at signere falske opdateringer. En offentlig nøgle kan kun tjekke.
