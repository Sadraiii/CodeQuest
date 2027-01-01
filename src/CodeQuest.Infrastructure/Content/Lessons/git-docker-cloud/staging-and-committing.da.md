## Tre steder

En ændring går gennem tre steder:

- **working tree**: filerne, du redigerer
- **staging area**: det, der kommer med i næste commit
- **repository**: dine commits

```text
git add notes.txt
git commit -m "Add notes"
```

`add` kopierer ændringen til staging area. `commit` gemmer det, der er staged.

?> Du retter to filer og kører `git add` på den ene. Hvad indeholder næste commit?
+ Kun ændringen i den tilføjede fil
- Begge ændringer
- Ingenting, før begge er tilføjet
hint: Et commit tager det, der er staged.
why: Staging area lader dig vælge. Den anden ændring bliver i dit working tree.

## Læs status og diff

```text
git status --short
?? new.txt
 M notes.txt
A  plan.txt
```

`??` betyder, at Git ikke følger filen, `M` betyder ændret, og `A` betyder tilføjet til staging area. `git diff` viser ændringer, der ikke er staged endnu, og `git diff --staged` viser, hvad der bliver committet.

?> Hvilken kommando viser det, der er ved at blive committet?
- git diff
+ git diff --staged
- git log
hint: Du vil se de staged ændringer.
why: Almindelig `git diff` sammenligner working tree med staging area og udelader derfor staged ændringer.

## Ignorer filer

En `.gitignore`-fil lister, hvad Git skal holde sig fra, for eksempel build-output og filer med adgangskoder.

```text
bin/
*.log
.env
```

Den virker ikke på en fil, Git allerede følger. En hemmelighed, der er committet, bliver i historikken, så skift adgangskoden.

?> Du committede en adgangskode og skrev så filen i `.gitignore`. Er adgangskoden sikker?
+ Nej, den er stadig i historikken
- Ja, ignorerede filer fjernes
- Ja, efter næste commit
hint: Gamle commits ændrer sig ikke.
why: `.gitignore` forhindrer kun, at nye filer følges. Regn adgangskoden for lækket og udskift den.
