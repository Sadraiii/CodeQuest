namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> SecurityPro = new()
    {
        ["cybersecurity.hardening-and-privilege"] = new(
            "Hvilke root-scripts kan andre ændre?",
            """
            Et hærdningstjek viser de filer, root kører efter en tidsplan. Hver linje i input er en
            rettighedsværdi i oktal, ejeren og stien, adskilt af mellemrum:

            ```text
            755 root /opt/backup.sh
            775 root /opt/rotate.sh
            700 anna /opt/report.py
            ```

            En fil er risikabel, hvis ejeren ikke er `root`, eller hvis gruppen eller andre må skrive
            til den. Udskriv én linje pr. risikabel fil i samme rækkefølge som input og derefter
            antallet af risikable filer:

            ```text
            RISK /opt/rotate.sh: writable by group or others
            RISK /opt/report.py: owner is anna
            Risky files: 2
            ```

            Har en fil begge problemer, så udskriv linjen om ejeren først og derefter linjen om
            skriveadgang. Den tæller stadig som én fil.
            """,
            [
                "`int(\"775\", 8)` laver oktalteksten om til et tal, som du kan teste bit for bit.",
                "Skrivebitten er `0o020` for gruppen og `0o002` for andre.",
                "Saml en fils problemer i en liste, og tæl filen én gang, hvis listen ikke er tom.",
            ]),

        ["cybersecurity.identity-and-networks"] = new(
            "Find password spraying",
            """
            Du får ti minutters loginhændelser fra dit eget lab-domæne. Hver linje har et event ID, en
            konto og en kildeadresse. `4625` er et mislykket login og `4624` et vellykket.

            ```text
            4625 anna 10.0.0.9
            4625 bo 10.0.0.9
            4625 carl 10.0.0.9
            4625 dina 10.0.0.9
            4625 erik 10.0.0.9
            4624 erik 10.0.0.9
            ```

            En kilde laver spraying, hvis den har mislykkede logins på **5 eller flere forskellige
            konti**. For hver sådan kilde, i den rækkefølge kilderne først optræder, udskriver du
            antallet af forskellige konti, der fejlede. Udskriv derefter på hver sin linje alle konti,
            der på noget tidspunkt i loggen loggede vellykket ind fra kilden, hver kun én gang og i
            samme rækkefølge som input:

            ```text
            SPRAY 10.0.0.9: 5 accounts
            CHECK erik
            ```

            Hvis ingen kilde laver spraying, udskriver du `No spraying found`.
            """,
            [
                "Gem et `set` for hver kilde med de konti, der fejlede. Et set ignorerer gentagelser.",
                "Gem også de vellykkede konti pr. kilde. En `dict` bevarer rækkefølgen og har ingen dubletter.",
                "En `dict` husker også, i hvilken rækkefølge du først tilføjede hver kilde, så tilføj kilden på hver linje.",
            ]),

        ["cybersecurity.authorized-assessment"] = new(
            "Tjek scope, før du tester",
            """
            Før et værktøj rører en adresse, skal du tjekke den mod det skriftlige scope. Input starter
            med `allow`- og `exclude`-linjer med netværk, efterfulgt af `check`-linjer:

            ```text
            allow 192.168.56.0/24
            exclude 192.168.56.1/32
            check 192.168.56.20
            check 192.168.56.1
            check 10.0.0.5
            ```

            Udskriv kun `GO` for en adresse, der ligger i et tilladt netværk og uden for alle
            udelukkede. Alt andet er `STOP`, også tekst, der ikke er en IP-adresse:

            ```text
            GO 192.168.56.20
            STOP 192.168.56.1
            STOP 10.0.0.5
            ```
            """,
            [
                "`ipaddress.ip_network` læser et netværk, og `address in network` tester, om adressen hører til.",
                "En udelukkelse vinder over en tilladelse, så du skal tjekke begge lister.",
                "`ipaddress.ip_address` kaster en `ValueError` for tekst, der ikke er en adresse. Svar så `STOP`.",
            ]),
    };
}
