## Lån bit

Vil du dele et netværk, flytter du nogle værtsbit over på netværkssiden. Hvert lånt bit **fordobler** antallet af subnet og **halverer** deres størrelse. Et `/24` delt i fire giver fire `/26`-blokke.

```python
import ipaddress

net = ipaddress.ip_network("192.168.1.0/24")
for part in net.subnets(new_prefix=26):
    print(part)
```

?> Hvor mange `/27`-subnet er der plads til i et `/24`?
+ 8
- 3
- 27
hint: Du låner 27 − 24 bit.
why: 3 lånte bit giver 2³ = 8 subnet.

## Tilpas størrelsen

En blok på 2ⁿ adresser har 2ⁿ − 2, der kan bruges. Til 50 værter skal du bruge mindst 52 adresser, så tag 64: et `/26`.

```python
hosts = 50
bits = 0
while 2 ** bits < hosts + 2:
    bits += 1
print(32 - bits)   # 26
```

?> Hvilket præfiks er den mindste blok til 30 værter?
+ /27
- /28
- /26
hint: Du skal bruge 32 adresser.
why: Et /27 har 32 adresser, hvoraf 30 kan bruges.

## Den største først

En blok skal starte på et multiplum af sin egen størrelse. Deler du de **største** blokke ud først, starter hver senere blok det rigtige sted, og intet går til spilde imellem dem. Det kaldes ofte **VLSM**, variable-length subnet masking.

?> Kan en `/26`-blok starte ved `192.168.1.32`?
- Ja, den kan starte hvor som helst
+ Nej, den skal starte på et multiplum af 64
- Kun på en router
hint: Et /26 rummer 64 adresser.
why: En bloks første adresse har alle værtsbit sat til 0.
