## Merge

`git merge feature` henter arbejdet fra `feature` ind i den branch, du står på.

Har din branch ingen nye commits selv, rykker Git den bare frem. Det er en **fast-forward**. Har begge brancher nye commits, laver Git et **merge commit** med to forældre.

?> `main` har ikke flyttet sig, siden du lavede `feature`. Hvad gør merge som standard?
+ Fast-forwarder main til det nyeste commit på feature
- Laver altid et merge commit
- Fejler med en konflikt
hint: Der er ikke noget at kombinere.
why: Git kan bare rykke mærket `main` frem.

## Konflikter

En **konflikt** opstår, når begge sider har ændret de samme linjer forskelligt. Git stopper og markerer filen:

```text
<<<<<<< HEAD
hey
=======
hi
>>>>>>> a
```

Den øverste del er din nuværende branch. Den nederste kommer fra den branch, der merges ind.

?> Hvilken tekst i filen ovenfor er på den branch, du står på?
+ hey
- hi
- Begge linjer
hint: Kig under `HEAD`-markøren.
why: HEAD er, hvor du står, så linjerne mellem `<<<<<<< HEAD` og `=======` er dine.

## Løs en

Ret filen, så den siger det, den skal, og slet alle tre markører. Derefter:

```text
git add notes.txt
git commit
```

Vil du give op og gå tilbage til før merge, så kør `git merge --abort`.

?> Du har rettet en fil med konflikt. Hvad fortæller Git, at den er løst?
- git merge --abort
+ git add på filen og derefter commit
- At slette branchen
hint: Du stager den version, du vil have.
why: At stage filen markerer konflikten som løst, og commit'et afslutter merge.
