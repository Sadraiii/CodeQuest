## De beslutninger, der er svære at ændre

**Softwarearkitektur** er de beslutninger om et systems dele, og hvordan de hænger sammen, som er dyre at ændre senere. At omdøbe en variabel tager et minut. At flytte dine data til en anden database, eller dele ét program op i fem services, kan tage måneder.

?> Hvilket valg er mest arkitektonisk?
- Navnet på en lokal variabel
+ Hvilken database hele systemet gemmer sine data i
- Farven på en knap
hint: Ask which one would hurt most to change next year.
why: Kode overalt i systemet afhænger af databasen, så det er dyrt at skifte den.

## Kvaliteter, ikke kun funktioner

To programmer kan have de samme funktioner og meget forskellige **kvalitetsattributter**: hvor hurtige de er, hvor nemme at ændre, hvor sikre, og hvordan de klarer, at noget går i stykker. Arkitektur handler mest om dem.

```text
Feature:  "A learner can see their XP."
Quality:  "The page appears in under one second with 10,000 learners."
```

?> Hvilken af disse er en kvalitetsattribut?
- Appen har en login-knap
+ Appen bliver ved med at virke, når mailserveren er nede
- Appen kan eksportere et certifikat
hint: It describes how well the system behaves, not what it can do.
why: At klare, at en del fejler, er pålidelighed. De andre er funktioner.

## Hvert valg er en afvejning

Der findes ingen bedste arkitektur. En cache gør læsning hurtigere, men kan vise gamle data. Flere dele kan skaleres hver for sig, men er sværere at drive. Skriv ned, hvad du vinder, **og** hvad du giver afkald på.

?> Et team tilføjer en cache. Hvad er den sandsynlige pris?
+ Læsere kan nogle gange se gamle data
- Databasen holder op med at virke
- Koden kan ikke længere testes
hint: The cache holds a copy.
why: En kopi kan halte bagefter originalen, indtil den udløber eller ryddes.
