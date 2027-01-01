## Navne til tal

Mennesker husker `library.test`, computere skal bruge en adresse. **DNS** er systemet, der slår den op. Din computer spørger en **resolver**, som spørger de servere, der har ansvaret for hver del af navnet, fra roden og nedad.

?> Hvad gør en resolver for din computer?
+ Finder svaret på et navn og spørger andre servere efter behov
- Sender dine websider
- Giver din computer dens MAC-adresse
hint: Tænk på en, der slår ting op for dig.
why: Resolveren gør fodarbejdet og afleverer svaret.

## Poster

En zone indeholder **poster** (records). `A` giver en IPv4-adresse, `AAAA` en IPv6-adresse, `CNAME` siger "dette navn er et andet navn for det der", og `MX` navngiver mailserveren.

```python
records = {("shop.test", "CNAME"): "web.test",
           ("web.test", "A"): "203.0.113.7"}
name = "shop.test"
while (name, "CNAME") in records:
    name = records[(name, "CNAME")]
print(records[(name, "A")])   # 203.0.113.7
```

?> Hvilken posttype giver en IPv6-adresse?
+ AAAA
- A
- CNAME
hint: IPv6-adresser er fire gange så lange som IPv4.
why: AAAA er posten for en IPv6-adresse.

## Caching

Hver post har en **TTL**, det antal sekunder, den må gemmes. Resolvere genbruger et svar, indtil den løber ud. Derfor kan det tage et stykke tid, før en ændret adresse ses alle steder.

?> En post har en TTL på 3600. Hvor længe må en resolver genbruge den?
+ I op til en time
- Præcis et døgn
- For evigt
hint: TTL er i sekunder.
why: 3600 sekunder er 60 minutter.
