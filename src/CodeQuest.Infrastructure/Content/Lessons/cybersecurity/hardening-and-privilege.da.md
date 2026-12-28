## Hærdning betyder at fjerne det, du ikke har brug for

Hærdning er at ændre et systems indstillinger, så der er mindre at angribe og mindre at vinde. En nyinstalleret maskine er lavet til at fungere for mange, så den har ofte services, konti og rettigheder, som din maskine ikke har brug for.

En grundlæggende gennemgang ser sådan ud på både Linux og Windows:

- Installér opdateringer, og beslut, hvem der sørger for, at det bliver ved med at ske.
- Stop og deaktivér services, du ikke bruger.
- Fjern eller deaktivér ubrugte konti.
- Lad maskinens firewall blokere indgående forbindelser, medmindre du har en grund til at tillade dem.
- Giv hver konto og service kun de rettigheder, opgaven kræver.

På en Linux-server, du tilgår over SSH, lukker nogle få linjer i `sshd_config` nogle almindelige døre. Den tredje er vigtig, fordi keyboard-interactive-login ellers stadig kan spørge om en adgangskode. Sæt login med nøgle op, og test det først, ellers kan du låse dig selv ude.

```text
PermitRootLogin no
PasswordAuthentication no
KbdInteractiveAuthentication no
```

`sudo sshd -T` udskriver de indstillinger, SSH-serveren ender med, inklusive standardværdier og inkluderede filer.

?> Du har hærdet en lab-server ved at redigere `sshd_config`. Hvad er det bedste bevis på, at login med adgangskode er slået fra?
- Filen indeholder linjen `PasswordAuthentication no`
- Serveren har ikke logget fejl siden ændringen
+ Et login med adgangskode fra en anden lab-maskine bliver afvist
hint: En indstilling i en fil og den kørende services opførsel kan være forskellige.
why: Servicen har måske ikke genindlæst, eller en anden fil kan tilsidesætte linjen. Når du tester opførslen udefra, ser du det, en angriber ville møde.

## Privilege escalation på Linux

Privilege escalation er at få flere rettigheder, end du har fået tildelt, for eksempel at gå fra almindelig bruger til `root`. Den typiske årsag er noget, der kører med høje rettigheder, og som en bruger med lave rettigheder kan påvirke.

På din egen lab-maskine viser disse kommandoer, hvor du skal kigge:

```bash
sudo -l                                  # hvad må jeg køre gennem sudo?
find / -perm -4000 -type f 2>/dev/null   # programmer med SUID-bit
ls -l /opt/scripts                       # hvem kan ændre scripts, som root kører?
```

Et SUID-program kører med filejerens rettigheder, uanset hvem der starter det. Nogle er forventede, for eksempel `passwd`. En SUID-bit på en editor, en fortolker eller et hjemmelavet værktøj ejet af root er et fund.

Løsningen er den samme tanke hver gang: det, `root` kører, må kun kunne ændres af `root`, og det gælder også mappen, det ligger i.

?> Root kører denne fil hver nat. Hvad er der galt?
```text
-rwxrwxrwx 1 root root 214 /opt/scripts/cleanup.sh
```
+ Alle brugere på maskinen kan ændre det, root kommer til at køre
- Filen bør ikke være ejet af root
- Scripts må aldrig kunne eksekveres
hint: Læs de sidste tre rettighedsbogstaver. Hvem gælder de for?
why: Det sidste `rwx` giver alle skriveadgang. En bruger med lave rettigheder kan tilføje en kommando, og den kører som root ved næste planlagte tidspunkt.

## Privilege escalation på Windows

Windows har de samme svage punkter under andre navne. Services kører ofte som `LocalSystem`, der har meget høje rettigheder på maskinen. Hvis en almindelig bruger kan udskifte servicens program eller ændre dens indstillinger, kan brugeren låne de rettigheder.

```powershell
whoami /priv                                   # denne kontos privilegier
Get-LocalGroupMember -Group "Administrators"   # hvem er lokal administrator?
sc.exe qc LabService                           # hvilken fil kører, og som hvilken konto
icacls "C:\LabApp\service.exe"                 # hvem må ændre den fil
```

I output fra `icacls` betyder `F` fuld kontrol og `M` ændring. En af delene for `Users` på et serviceprogram er et alvorligt problem.

Læs også servicens sti. Hvis den indeholder mellemrum og ikke står i anførselstegn, kan Windows prøve kortere stier først, for eksempel `C:\Program.exe`. Det kan kun udnyttes, hvis brugeren kan skrive dér, og løsningen er at sætte stien i anførselstegn.

Dagligt arbejde på en administratorkonto er en risiko i sig selv: alt, du starter ved en fejl, får dine rettigheder. Brug en standardkonto, og hæv kun rettighederne til den enkelte opgave.

?> En service kører som LocalSystem. `icacls` viser, at gruppen `Users` har `M` på dens `.exe`-fil. Hvad skal løsningen være?
- Omdøb servicen, så den er sværere at finde
+ Fjern retten til at ændre, så kun administratorer og systemet kan ændre filen
- Bed brugerne om ikke at åbne mappen
hint: Løsningen skal holde, også når en bruger prøver med vilje.
why: Svagheden er selve rettigheden. Fjern den fra filen og mappen, og tjek derefter igen med en almindelig konto.

## Adgangskoder

Man kan gætte adgangskoder to steder. **Online** gætteri går gennem en loginformular, hvor serveren kan bremse det og opdage det. **Offline** gætteri sker, efter at nogen har kopieret adgangskodernes hashes, og så er det kun adgangskodens styrke og hashens beregningstid, der står i vejen.

[NIST SP 800-63B](https://pages.nist.gov/800-63-4/sp800-63b.html) beskriver, hvad et system, der tjekker adgangskoder, bør gøre:

- Kræv mindst 15 tegn, når adgangskoden er den eneste faktor (8, hvis den indgår i multifaktor-login).
- Afvis adgangskoder, der er almindelige eller kendt fra datalæk.
- Kræv ikke en blanding af tegntyper.
- Tving ikke skift efter en tidsplan. Tving et skift, når der er tegn på, at koden er kompromitteret.

Tilføj multifaktorgodkendelse, hvor du kan, brug en password manager, og genbrug aldrig en adgangskode mellem systemer. Hvis alle maskiner har samme lokale administratorkode, åbner én stjålet kode dem alle.

?> Hvilken ændring får et loginsystem til at følge NIST bedre?
- Tving alle til at vælge en ny adgangskode hver 30. dag
- Kræv ét stort bogstav, ét tal og ét symbol
+ Afvis nye adgangskoder, der står på en liste over lækkede adgangskoder
hint: Tænk over, hvilken regel der rammer de adgangskoder, angribere faktisk prøver.
why: Angribere prøver kendte og almindelige adgangskoder først. Planlagte skift og krav til tegntyper skubber folk mod forudsigelige mønstre.
