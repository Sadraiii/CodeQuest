## Brugere og grupper

Begge systemer afgør, hvad du må, ud fra **hvem du er**: din brugerkonto og de grupper, den er medlem af.

Linux har én konto med fuld kontrol, `root` (bruger-id 0). Almindelige brugere låner den magt til enkelte kommandoer med `sudo`.

```text
id                  dit bruger-id og dine grupper
sudo -l             hvad du må køre med sudo
```

Windows har lokale brugere, domænebrugere og grupper som `Administrators`. En administrator kører normalt med begrænsede rettigheder, indtil en prompt fra User Account Control hæver dem. Services kan køre som `SYSTEM`, der har meget brede rettigheder på maskinen.

```text
whoami /groups      dine grupper
net localgroup Administrators
```

Princippet om **least privilege** (mindst mulige rettigheder): giv hver person og hvert program kun de rettigheder, opgaven kræver. Så kan en fejl eller et indbrud kun nå så langt.

?> En angriber overtager en webapp. Hvilken opsætning begrænser skaden mest?
- Den kører som `root`, så intet fejler på grund af rettigheder
- Den kører som din egen administratorkonto
+ Den kører som sin egen konto, der kun kan læse appens filer og skrive dens data
- Den kører som `SYSTEM` bag en firewall
hint: Efter et indbrud har angriberen de rettigheder, som det overtagne program havde.
why: En særskilt konto med få rettigheder betyder, at angriberen kun kan gøre det, appen selv kunne.

## Filrettigheder

`ls -l` på Linux viser, hvem der må hvad med en fil:

```text
-rw-r-----  1 webapp devs  512  config.env
```

Efter det første tegn (filtypen) kommer tre grupper med `r` (læse), `w` (skrive) og `x` (udføre): for **ejeren** (`webapp`), **gruppen** (`devs`) og **alle andre**. Her kan ejeren læse og skrive, gruppen kan læse, og andre kan ingenting.

Det samme med tal, hvor læse er 4, skrive 2 og udføre 1:

```text
chmod 640 config.env
```

Windows bruger **access control lists** (ACL'er): en liste af poster, der tillader eller nægter brugere og grupper rettigheder, som regel nedarvet fra mappen ovenover.

```text
icacls config.env
```

I outputtet betyder `(F)` fuld adgang, `(M)` ændre, `(R)` læse, og `(I)` markerer en nedarvet post.

?> Hvad tillader `chmod 604 report.txt` en bruger, der hverken er ejer eller med i filens gruppe?
- Ingenting
+ At læse filen
- At læse og skrive filen
- At udføre filen
hint: Hvert ciffer gælder en af de tre grupper i en fast rækkefølge. Del det sidste ciffer op i 4, 2 og 1.
why: Det sidste ciffer gælder alle andre, og 4 er kun læsning.

## Processer

En **proces** er et kørende program. Den har et proces-id, og den kører som en bestemt bruger med den brugers rettigheder.

```text
ps aux                                   (Linux)
Get-Process                              (Windows PowerShell)
Get-Process -IncludeUserName             (Windows, i en prompt med administratorrettigheder)
```

I `ps aux` er første kolonne brugeren og anden kolonne proces-id'et. Når du ser på en ukendt maskine, er to spørgsmål givtige: hvilke processer kører med høje rettigheder, og hvilke af dem tager imod input fra andre, for eksempel over netværket.

Sådan knytter du en port, der lyttes på, til en proces:

```text
sudo ss -tlnp
Get-NetTCPConnection -State Listen | Select-Object LocalPort, OwningProcess
```

?> Hvorfor er en netværksservice, der kører som `root`, en større risiko end den samme service, der kører som sin egen bruger?
- Den lytter på flere porte
- Dens trafik kan ikke krypteres
+ En fejl i den giver angriberen kontrol over hele maskinen
- Den bruger mere hukommelse
hint: Tænk over, hvad en angriber arver fra processen.
why: Kode, der køres gennem en fejl, kører som processens bruger. Som `root` betyder det alt.

## Services

En **service** er et program, som systemet starter og holder kørende i baggrunden, uden at nogen er logget ind. På Linux styrer de fleste distributioner dem med `systemd`, hvor de også kaldes units.

```text
systemctl status ssh
systemctl list-units --type=service --state=running
sudo systemctl disable --now ssh       (stop den, og start den ikke ved boot)
```

På Windows:

```text
Get-Service
Get-CimInstance Win32_Service | Select-Object Name, State, StartName
```

`StartName` er den konto, servicen kører som.

Prøv kun disable-kommandoen i en VM i dit laboratorium. En service, du ikke har brug for, er angrebsflade, du kan fjerne, og en service, som en almindelig bruger kan ændre på grund af skrivbare filer eller svage rettigheder, er en vej til servicens rettigheder.

?> En service kører som `SYSTEM`, og alle brugere kan udskifte dens programfil. Hvad er problemet?
- Servicen kommer til at bruge for meget diskplads
- Windows kan ikke starte programmer, som brugere må skrive til
+ En almindelig bruger kan lægge sit eget program der og få det kørt som `SYSTEM`
- Servicen bliver ikke længere vist af `Get-Service`
hint: Følg, hvad der sker, næste gang servicen starter.
why: Systemet kører det, der ligger i filen, med servicens konto, så skriveadgang til filen svarer til den kontos rettigheder.
