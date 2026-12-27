namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> SecurityFoundations = new()
    {
        ["cybersecurity.never-trust-the-client"] = new(
            "Prissæt ordren på serveren",
            """
            En butiks server modtager ordrer som linjer med `item,quantity,price`. Prisen er sendt af
            klienten og må derfor ikke bruges.

            Serverens egen prisliste er:

            | item | price |
            |---|---|
            | `laptop` | 1200 |
            | `monitor` | 300 |
            | `mouse` | 25 |

            Udskriv ét resultat for hver linje, og tjek i denne rækkefølge:

            - en vare, der ikke står på listen: `rejected: unknown item`
            - et antal, der ikke er et helt tal fra 1 til 5: `rejected: bad quantity`
            - ellers `laptop x2 = 2400` med serverens pris
            """,
            [
                "Slå prisen op i `PRICES`. Den tredje værdi på hver linje skal slet ikke bruges.",
                "Tjek, at varen findes, før du bruger den, og tjek derefter antallet.",
                "`int()` rejser `ValueError` for tekst som `two` eller `1.5`. Et intervaltjek som `1 <= n <= 5` dækker negative og enorme tal.",
            ]),
        ["cybersecurity.how-machines-talk"] = new(
            "Vurder firewallregler",
            """
            Læs firewallregler, derefter en tom linje og derefter indgående forbindelser.

            En regel er `action network port`, hvor action er `allow` eller `deny`, network er et interval som
            `192.168.56.0/24`, og port er et tal eller `any`. En forbindelse er `source port`.

            For hver forbindelse bestemmer den **første** regel, hvis netværk indeholder afsenderen, og hvis
            port passer. Matcher ingen regel, bliver forbindelsen afvist. Udskriv `allow` eller `deny` for hver
            forbindelse.

            Modulet `ipaddress` kan fortælle dig, om en adresse ligger i et netværk:
            `ip_address("10.0.0.5") in ip_network("10.0.0.0/8")`.
            """,
            [
                "Gå reglerne igennem i rækkefølge, og stop ved den første, der matcher både afsender og port.",
                "Sæt afgørelsen til `deny` før loopet, så intet match betyder afvist.",
                "En regel matcher, når `ip_address(source) in ip_network(network)`, og `rule_port` er porten eller `any`.",
            ]),
        ["cybersecurity.linux-and-windows"] = new(
            "Gennemgå filrettigheder",
            """
            Hver linje er en rettighedskode fra Linux og et filnavn, for eksempel `644 notes.txt`.

            De tre cifre gælder ejeren, gruppen og alle andre. Læse er 4, skrive er 2 og udføre er 1.

            Udskriv én linje for hver fil, og tjek i denne rækkefølge:

            - alle andre kan skrive: `name: world-writable`
            - navnet ender på `.env` eller `.key`, og alle andre kan læse: `name: secret is readable`
            - ellers: `name: ok`
            """,
            [
                "Det sidste ciffer er en sum af 4, 2 og 1, så flere værdier indeholder skriveretten.",
                "`others & 2` er forskellig fra nul, når skrivebitten er sat. `others & 4` tester læsning.",
                "`str.endswith` tager imod en tuple, for eksempel `(\".env\", \".key\")`.",
            ]),
        ["cybersecurity.threat-modelling"] = new(
            "Tjek laboratoriet, før du angriber",
            """
            Før du øver dig, skal du tjekke, hvordan hver VM i laboratoriet er forbundet. Hver linje er et navn,
            en rolle og VM'ens netværksadaptere adskilt med komma:

            ```text
            kali attacker nat,hostonly
            msf target hostonly
            ```

            Adaptertyperne er `hostonly`, `internal`, `nat` og `bridged`.

            - Et `target` må kun have adaptere af typen `hostonly` eller `internal`.
            - En `attacker` må have alt undtagen `bridged`.

            Udskriv for hver VM `name: ok`, eller `name: unsafe (modes)` med de typer, der ikke er tilladt,
            i den givne rækkefølge og adskilt med `, `.
            """,
            [
                "Skriv ned, hvilke typer hver rolle må have, og led derefter efter alt andet.",
                "En dictionary fra rolle til et set af tilladte typer samler reglen ét sted.",
                "Del det tredje ord ved `,`, behold de typer, der ikke er tilladt, og sæt dem sammen med `\", \"`.",
            ]),
    };
}
