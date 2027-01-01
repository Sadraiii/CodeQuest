## 128 bit

IPv4 har cirka 4,3 milliarder adresser, og de er sluppet op. **IPv6** bruger **128 bit**, skrevet som otte grupper på fire hexadecimale cifre:

`2001:0db8:0000:0000:0000:ff00:0042:8329`

Blokken `2001:db8::/32` er reserveret til eksempler som dette.

?> Hvor mange bit er der i én gruppe af en IPv6-adresse?
+ 16
- 8
- 32
hint: 128 bit i 8 grupper.
why: Hver gruppe er 4 hexcifre, og hvert ciffer er 4 bit.

## Skriv den kortere

To regler gør adresser kortere. Fjern **foranstillede nuller** i hver gruppe. Erstat derefter én række af grupper med lutter nuller med `::`. Der må kun være ét `::`, ellers kunne ingen se, hvor mange nuller hvert af dem står for. Den anbefalede form vælger den længste række, den første hvis to er lige lange, og forkorter aldrig en enkelt nulgruppe.

```python
import ipaddress

full = "2001:0db8:0000:0000:0000:ff00:0042:8329"
print(ipaddress.ip_address(full))   # 2001:db8::ff00:42:8329
```

?> Hvordan skrives `fe80:0000:0000:0000:0000:0000:0000:0001` kort?
+ fe80::1
- fe80:0:1
- fe8::1
hint: Alle nulgrupperne i midten bliver til `::`.
why: Seks nulgrupper klappes sammen til `::`, og `0001` bliver til `1`.

## Slags adresser

`::1` er din egen computer. Adresser, der starter med `fe80:`, er **link-local** og virker kun på det lokale netværk. Adresser, der starter med `2` eller `3`, er i dag de **globale**. IPv6 har ingen broadcast; den bruger **multicast** (`ff00::/8`) i stedet.

?> Hvilken adresse betyder "denne computer" i IPv6?
+ ::1
- 127.0.0.1
- fe80::
hint: Den er lutter nuller bortset fra det sidste bit.
why: `::1` er IPv6's loopback-adresse.
