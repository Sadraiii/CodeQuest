## Det lokale hop

På Ethernet og Wi-Fi siger en **MAC-adresse** som `3c:22:fb:10:9a:01`, hvilket netkort en frame er til. Den betyder kun noget på det lokale netværk. En IP-adresse siger, hvor pakken skal ende.

?> Hvilken adresse skifter ved hver router på vejen?
+ MAC-adressen i framen
- Destinationens IP-adresse
- Portnummeret
hint: Hvert hop er et nyt lokalt netværk.
why: En router bygger en ny frame til det næste link. Destinationens IP er den samme, medmindre NAT omskriver den.

## Sådan lærer en switch

En **switch** husker, hvilken port hver MAC-adresse sidst blev set på, ved at læse **afsenderen** i hver frame. For at aflevere en frame slår den **modtageren** op. Kender den den ikke, **oversvømmer** den framen ud på alle andre porte.

```python
table = {}
table["aa"] = 1           # aa sent a frame in on port 1
print(table.get("bb"))    # None, so flood
```

?> Hvad gør en switch med en frame til en adresse, den aldrig har set?
+ Sender den ud på alle porte undtagen den, den kom ind på
- Smider den væk
- Sender den kun til routeren
hint: Den kan ikke vide, hvor målet er endnu.
why: Oversvømmelsen når målet, og målets svar lærer switchen porten.

## ARP

En computer, der kender en IP-adresse på sit eget netværk, men ikke MAC-adressen, spørger alle: "Hvem har `192.168.1.1`?" Ejeren svarer med sin MAC-adresse. Det er **ARP**. Svaret gemmes et stykke tid i **ARP-cachen**.

?> Hvor sendes en ARP-request hen?
+ Til alle enheder på det lokale netværk
- Til DNS-serveren
- Ud over hele internettet
hint: Afsenderen kender ikke MAC-adressen endnu.
why: ARP-requests broadcastes kun på det lokale link.
