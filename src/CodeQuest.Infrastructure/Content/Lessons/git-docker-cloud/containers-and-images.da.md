## Ens overalt

"Det virker på min maskine" betyder ofte, at den anden maskine har anden software. En **container** er en kørende proces med sine egne filer og indstillinger, holdt adskilt fra resten af computeren. Den har det med, programmet skal bruge.

En virtuel maskine kører et helt styresystem for sig selv. Containere deler værtens kerne, så de starter hurtigt og bruger mindre.

På Windows og macOS kører Docker Linux-containere inde i en lille virtuel maskine.

?> Hvad deler Linux-containere på samme vært?
+ Værtens kerne
- Ét filsystem til alle deres filer
- Ingenting, hver booter sin egen kerne
hint: Det er derfor, de starter så hurtigt.
why: Containere isolerer processer, men bruger samme kerne. En virtuel maskine booter sin egen.

## Images

Et **image** er den skrivebeskyttede pakke, en container laves af: filer, biblioteker og kommandoen, der skal køres. Ét image kan starte mange containere.

Images gemmes i et **registry** som Docker Hub og navngives med et tag: `python:3.14-slim`.

?> Hvordan hænger images og containere sammen?
- En container bruges til at bygge hver image-fil
+ En container er en kørende udgave af et image
- Det er to navne for det samme
hint: Tænk på en klasse og dens objekter.
why: Imaget er skabelonen. Hver container, der startes fra det, kører for sig.

## Kør en

```text
docker run --rm python:3.14-slim python -c "print(6 * 7)"
```

Docker henter imaget, hvis det mangler, starter en container, kører kommandoen og fjerner containeren bagefter på grund af `--rm`. Filer, en container skriver, forsvinder, når den fjernes, medmindre du gemmer dem i et volume.

?> En container skriver en fil i sit eget filsystem og fjernes så. Hvor er filen?
+ Væk sammen med containeren
- Gemt i imaget
- Kopieret til dit skrivebord
hint: Imaget er skrivebeskyttet.
why: En containers ændringer ligger i dens eget skrivbare lag, som slettes med den.
