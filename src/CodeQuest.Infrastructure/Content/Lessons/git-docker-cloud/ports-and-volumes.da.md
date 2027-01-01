## Porte

Et program i en container lytter på en port inde i containeren. For at nå den fra din computer skal porten **publiceres**:

```text
docker run -p 8080:80 nginx
```

Rækkefølgen er `vært:container`. Åbn `localhost:8080`, og du rammer port 80 indenfor.

?> Hvilken port åbner du i browseren med `-p 3000:5000`?
+ 3000
- 5000
- 80
hint: Værten står først.
why: Værtens 3000 sendes videre til 5000 i containeren.

## Volumes

Et **volume** er lagerplads, som Docker holder uden for containeren, så data overlever, når containeren udskiftes.

```text
docker run -e POSTGRES_PASSWORD=change-me -v data:/var/lib/postgresql postgres:18
```

Et `postgres`-image skal også have en adgangskode for at oprette sin første database, her givet som en indstilling med `-e`.

Et **bind mount** lægger i stedet en mappe fra din computer ind i containeren, hvilket er praktisk under udvikling.

?> Hvorfor give en database et volume?
- For at den starter hurtigere
+ Så data overlever, når containeren fjernes
- For at publicere porten
hint: Containere er lavet til at blive skiftet ud.
why: Uden et volume bliver data hos den container. Et volume lever længere.

## Indstillinger

Giv indstillinger, der varierer fra sted til sted, som **miljøvariabler**:

```text
docker run -e GREETING=hej my-app
```

Så virker det samme image på din bærbare og i produktion. Adgangskoder bør komme fra et hemmelighedslager, ikke fra imaget.

?> Hvorfor sætte en adresse med en miljøvariabel i stedet for at skrive den i imaget?
+ Så kan ét image køre forskellige steder
- Images kan ikke indeholde tekst
- Det gør imaget privat
hint: Test og produktion bruger forskellige adresser.
why: Buildet er det samme, og hvert sted leverer sine egne indstillinger.
