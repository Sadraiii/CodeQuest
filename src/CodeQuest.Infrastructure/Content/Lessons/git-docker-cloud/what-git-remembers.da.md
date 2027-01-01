## Øjebliksbilleder

**Git** gemmer historikken for et projekt. Historikken ligger i et **repository**, en skjult `.git`-mappe ved siden af dine filer. `git init` opretter et.

Hvert **commit** er et øjebliksbillede af hele projektet på ét tidspunkt med en besked, en forfatter og et link til det forrige commit. Git giver hvert commit et ID, en lang hash som `8fbca42…`.

```text
A  <--  B  <--  C
first          newest
```

?> Hvad gemmer ét commit?
+ Et øjebliksbillede af projektet med en besked og et link til forgængeren
- Kun den sidste fil, du gemte
- En kopi af hele din computer
hint: Tænk på et foto af projektet plus en note om det.
why: Et commit er et øjebliksbillede med oplysninger om hvem, hvornår og hvorfor, og det peger på commit'et før.

## Lokalt først

Git er **distribueret**: din kopi har hele historikken. Du kan committe, kigge tilbage og sammenligne uden netværk. En server som GitHub har en anden kopi, som folk deler.

Git og GitHub er ikke det samme. Git er værktøjet. GitHub er en hjemmeside, der hoster Git-repositories og tilføjer pull requests og issues.

?> Du sidder i et tog uden internet. Kan du committe?
+ Ja, repositoriet ligger på din egen maskine
- Nej, commits gemmes på GitHub
- Kun hvis du har committet tidligere på dagen
hint: Hvor ligger `.git`-mappen?
why: Et commit skrives til dit lokale repository. Kun deling kræver netværk.

## Se tilbage

```text
git log --oneline
```

Den viser commits, nyeste først, ét pr. linje. `git show <id>` viser, hvad ét commit ændrede.

?> Hvilken kommando viser historikken med ét commit pr. linje?
- git status
+ git log --oneline
- git init
hint: Historikken kaldes loggen.
why: `git log` viser commits, og `--oneline` forkorter hvert til én linje.
