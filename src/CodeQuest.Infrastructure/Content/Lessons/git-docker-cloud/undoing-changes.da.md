## Ikke committet endnu

```text
git restore --staged notes.txt
git restore notes.txt
```

Den første tager filen ud af staging area og beholder din rettelse. Den anden smider rettelsen væk og henter den staged version tilbage. Den rettelse er væk for altid.

?> Du har staged en fil ved en fejl og vil beholde rettelsen. Hvilken kommando?
+ git restore --staged notes.txt
- git restore notes.txt
- git revert notes.txt
hint: Kun staging area skal ændres.
why: Med `--staged` bliver filen i working tree, som den er.

## Allerede committet

`git revert <id>` laver et **nyt** commit, der ophæver et gammelt. Historikken bliver, så det er sikkert på en delt branch.

`git reset` flytter branchen tilbage til et tidligere commit. Med `--hard` smider den også ændringerne i dine filer væk.

?> Et dårligt commit ligger allerede på den delte `main`. Hvad er den sikre løsning?
+ git revert
- git reset --hard og force push
- At slette .git-mappen
hint: Skriv ikke det om, andre har.
why: En revert tilføjer et commit, så alle andres historik stadig passer.

## Amend

`git commit --amend` erstatter dit nyeste commit, for eksempel for at rette beskeden. Det laver et nyt commit med et nyt ID, så brug det kun, før du har delt det gamle.

?> Hvornår er `--amend` sikkert?
- Altid
+ Før du har pushet commit'et
- Kun efter det er merget
hint: Det bytter commit'et ud med et andet.
why: Har andre allerede det gamle commit, gør udskiftningen, at jeres historik ikke stemmer.
