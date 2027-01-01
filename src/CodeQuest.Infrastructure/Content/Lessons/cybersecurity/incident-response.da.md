## Klar, før det sker

En **hændelse** er noget, der skader, eller er ved at skade, dine systemer eller data. NIST SP 800-61 ser håndteringen som en del af den daglige risikostyring: forbered, opdag, reagér, genopret og lær.

At være forberedt vil sige at vide, hvem der bestemmer, hvordan man får fat i dem, hvor loggene er, og at en backup faktisk kan gendannes.

?> Hvornår bør du første gang prøve at gendanne en backup?
- Under hændelsen
+ Før du får brug for den, som en test
- Når rapporten er skrevet
hint: Hvad nu, hvis backuppen viser sig at være tom?
why: En backup, du aldrig har gendannet, er et gæt.

## Byg en tidslinje

Start med fakta og tidspunkter, gerne fra mere end én log. Brug én tidszone, som regel UTC.

```text
09:02 login_failed anna 203.0.113.7
09:03 login_ok     anna 203.0.113.7
09:05 export       anna 203.0.113.7
```

?> Hvorfor skrive alle tidspunkter i UTC?
+ Så hændelser fra forskellige maskiner kan sættes i den rigtige rækkefølge
- UTC-logge kan ikke ændres
- Det gør filerne mindre
hint: To servere i to lande.
why: Blandede lokale tider får en senere hændelse til at se tidligere ud.

## Begræns, gem beviser, genopret

**Inddæmning** stopper skaden i at vokse: Deaktivér kontoen, afslut dens sessioner, og kobl maskinen fra netværket. Gem loggene og, når du kan, en kopi af maskinen, før du bygger den op igen. Fjern derefter årsagen, gendan, og hold nøje øje.

?> En indtrænger bruger en konto. Sæt reaktionen i rækkefølge.
```order
Inddæm: spær kontoen og afslut dens sessioner
Gem beviser: gem logfiler og kopier af det, der blev rørt
Luk vejen ind
Genopret, og hold tæt øje
```
hint: Stop først skaden, og ødelæg ikke det, der forklarer den.
why: Inddæmning stopper skaden, beviser gemmes, før der ryddes op, hullet lukkes, og først derefter er det sikkert at genoprette.

## Lær uden at placere skyld

Skriv bagefter, hvad der skete, hvad der hjalp, og hvad der gjorde jer langsomme, og giv hver rettelse en ejer. Spørg, hvordan systemet tillod det, ikke hvem der skal have skylden. Folk, der frygter skyld, melder tingene sent. Nogle hændelser skal også anmeldes til myndigheder eller til de berørte, så kend jeres regler.

?> Hvilken konklusion giver et bedre system?
- "Anna skal passe bedre på"
+ "Én adgangskode var nok til at eksportere alle data, så vi tilføjer en faktor mere"
- "Der var ikke noget at gøre"
hint: Hvilken af dem nævner en ændring?
why: En rettelse af systemet beskytter alle brugere, også den næste uforsigtige.
