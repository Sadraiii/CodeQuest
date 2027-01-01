## Et flytbart mærke

En **branch** er et navn, der peger på et commit. Når du committer, flytter branchen til det nye commit. Git kalder det commit, du står på, for **HEAD**.

```text
main
 |
 A <- B <- C
           |
        feature (HEAD)
```

At lave en branch er billigt: Git skriver kun et nyt navn.

?> Hvad er en branch i Git?
- En fuld kopi af mappen
+ Et navn, der peger på et commit
- En liste over ændrede filer
hint: Det er meget billigt at lave en.
why: En branch er en pegepind. Den rykker frem, når du committer på den.

## Skift branch

```text
git switch -c login-page
git switch main
```

`git switch -c` opretter en branch og skifter til den. Uden `-c` skifter den til en eksisterende, og dine filer ændrer sig, så de passer. Ældre guider bruger `git checkout` til det samme.

?> Hvad gør `git switch -c login-page`?
+ Opretter branchen og skifter til den
- Sletter branchen
- Merger den ind i main
hint: `-c` står for create.
why: `-c` laver en ny branch ved det nuværende commit og flytter HEAD til den.

## Hvorfor brancher

Arbejde på en branch holdes væk fra `main`, indtil du merger. `main` virker, mens du prøver ting af, og en dårlig idé kan bare slettes med `git branch -d navn` (eller `-D`, hvis den aldrig blev merget).

?> Du committer på `feature`. Hvad sker der med `main`?
- Den får også commit'et
+ Ingenting, før du merger
- Den bliver slettet
hint: Kun den branch, du står på, flytter sig.
why: Commit'et flytter `feature` frem. `main` peger stadig samme sted.
