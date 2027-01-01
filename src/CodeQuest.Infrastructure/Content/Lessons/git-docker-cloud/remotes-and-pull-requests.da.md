## Remotes

En **remote** er en anden kopi af repositoriet, som regel på en server. `git clone <url>` kopierer den til din maskine og kalder den `origin`.

```text
git push origin login-page
git fetch origin
git pull
```

`push` sender dine commits. `fetch` henter nye commits uden at røre dine filer. `pull` henter dem og fletter dem derefter ind i din branch. Har begge sider nye commits, kan Git spørge hvordan: `git pull --no-rebase` merger dem.

?> Hvilken kommando henter nye commits, men lader dine filer være?
- git pull
+ git fetch
- git push
hint: Pull gør to ting. Du vil kun have den første.
why: `fetch` opdaterer din viden om remote. `pull` merger eller rebaser også.

## En afvist push

Har en anden pushet først, afvises din push, fordi serveren har commits, du ikke har. Hent dem først, løs eventuelle konflikter, og push igen.

En tvungen push ville smide deres commits væk, så gør det ikke på en delt branch.

?> Din push til en delt branch bliver afvist. Hvad skal du gøre?
+ Pulle deres commits og så pushe igen
- Pushe med --force
- Slette branchen på serveren
hint: Deres arbejde skal overleve.
why: Pull henter deres commits ind. En tvungen push ville overskrive dem.

## Pull requests

En **pull request** beder om at få din branch merget. Det er en funktion hos værter som GitHub, ikke i Git selv. Andre læser ændringerne, kommenterer og godkender, og automatiske tjek kører inden merge.

Små pull requests er nemmere at gennemgå.

?> Hvad bruges en pull request mest til?
- At hente commits
+ At få ændringer gennemgået, før de merges
- At oprette et repository
hint: Det er en samtale om en ændring.
why: Den viser ændringerne og samler review og tjek inden merge.
