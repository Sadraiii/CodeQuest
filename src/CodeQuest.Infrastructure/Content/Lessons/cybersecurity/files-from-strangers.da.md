## Et filnavn er input

En downloadside sætter en mappe sammen med et navn fra forespørgslen. Navnet er valgt af klienten.

```python
import posixpath

base = "/srv/files"
name = "../../etc/passwd"
print(posixpath.normpath(posixpath.join(base, name)))   # /etc/passwd
```

Hvert `..` går én mappe op. Det hedder **path traversal**.

?> Hvad giver `posixpath.join("/srv/files", "/etc/passwd")`?
- `/srv/files/etc/passwd`
+ `/etc/passwd`
- En fejl
hint: Den anden del starter med en skråstreg.
why: En absolut del smider alt det før den væk. Et tjek, der kun leder efter `..`, ville overse det.

## Regn stien ud først, og tjek bagefter

Byg hele stien, ryd op i den, og tjek så, at den stadig ligger inde i din mappe.

```python
import posixpath

def inside(base, name):
    path = posixpath.normpath(posixpath.join(base, name))
    return path.startswith(base + "/")

print(inside("/srv/files", "a/b.txt"))      # True
print(inside("/srv/files", "../files2"))    # False
```

På en rigtig disk kan links også pege et andet sted hen, så følg dem med `os.path.realpath`, før du tjekker. Endnu bedre er det at gemme filer under navne, du selv laver.

?> Hvorfor sammenligne med `base + "/"` og ikke bare `base`?
- Det er hurtigere
- `startswith` kræver en skråstreg
+ Så en nabo som `/srv/files2` ikke slipper igennem
hint: Tænk på en anden mappe, hvis navn starter på samme måde.
why: `/srv/files2/x` starter med `/srv/files`, men er en anden mappe.

## Uploads

Klienten vælger også filnavnet, den oplyste type og indholdet. Bestem selv på serveren:

- Tillad kun de filtyper, du har brug for, og tjek, at indholdet ligner dem.
- Begræns størrelsen.
- Giv filen et nyt navn, som du selv laver.
- Gem den uden for den mappe, din webserver kan køre kode fra.

?> En upload hedder `photo.jpg` og siger, at den er `image/jpeg`. Hvad ved du?
+ Kun hvad klienten påstår
- At det er et harmløst billede
- At den ikke kan indeholde kode
hint: Hvem har skrevet navnet og typen?
why: Begge dele sendes af klienten. Serveren må selv tjekke indholdet og bestemme, hvordan filen gemmes og vises.

## Mindst mulige rettigheder hjælper igen

Hvis programmet, der udleverer filer, kun kan læse sin egen mappe, afslører en fejl i stitjekket langt mindre. Forsvar er lag: Tjek stien, og kør med få rettigheder.

?> Hvilken ændring begrænser skaden, hvis stitjekket har en fejl?
- En længere URL
+ At køre tjenesten som en bruger, der kun kan læse filmappen
- At skjule downloadknappen
hint: Styresystemet har sine egne tjek.
why: Styresystemet nægter læsningen, selv når programmet beder om den forkerte fil.
