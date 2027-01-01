## Nummererede byte

TCP giver hver byte et **sekvensnummer**. Et segment siger, hvor dets første byte hører hjemme, så modtageren kan genskabe strømmen, selv når segmenter kommer i forkert rækkefølge.

```python
segments = {7: "world", 1: "hello "}
print("".join(segments[n] for n in sorted(segments)))   # hello world
```

?> Hvad peger et segments sekvensnummer på?
+ Den første bytes plads i strømmen
- Routerens nummer
- Tidspunktet, det blev sendt
hint: Det handler om dataene, ikke uret.
why: Pladserne lader modtageren ordne stykkerne og opdage huller.

## Kvitteringer

Modtageren svarer med et **ACK-nummer**: den næste byte, den venter på. Det betyder "jeg har alt før denne". Bliver et segment væk, bliver ACK stående ved hullet, og afsenderen **sender igen**, når der ikke kommer en kvittering i tide, eller efter flere gentagelser af den samme.

?> Byte 1–100 og 201–300 er kommet frem. Hvilket ACK-nummer sender modtageren?
+ 101
- 301
- 201
hint: Den næste byte, den stadig mangler.
why: Alt til og med 100 er der, så den beder om 101.

## Ikke for hurtigt

Modtageren fortæller, hvor meget plads den har, **vinduet**, så en hurtig afsender ikke kan drukne en langsom læser. TCP sætter også farten ned, når netværket er fyldt. Det hedder **congestion control**.

?> Hvad beskytter modtagervinduet?
+ En modtager, der læser langsommere, end afsenderen sender
- Adgangskoden
- Routerens routingtabel
hint: Det handler om plads i bufferen.
why: Afsenderen må kun have så mange byte undervejs uden kvittering.
