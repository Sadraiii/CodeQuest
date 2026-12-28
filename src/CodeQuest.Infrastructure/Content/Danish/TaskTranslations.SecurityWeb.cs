namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> SecurityWeb = new()
    {
        ["cybersecurity.access-control"] = new(
            "Hvem må hvad",
            """
            En server har en liste med fakturaer og brugere. Afgør statuskoden for hver request.

            De første linjer opretter data:

            ```text
            user grace customer
            user sam support
            user ada admin
            invoice 1042 grace
            ```

            Alle andre linjer er `request <user> <action> <invoice id>`, hvor handlingen er `read` eller `delete`.
            Udskriv en statuskode for hver request:

            - Ejeren må læse sin egen faktura.
            - `support` må læse alle fakturaer.
            - `admin` må læse og slette alle fakturaer.
            - Alt andet afvises.

            Udskriv `401`, når brugeren er ukendt. Udskriv `404`, når fakturaen ikke findes, eller brugeren ikke
            må læse den, så ingen kan finde ud af, hvilke ID'er der er i brug. Udskriv `403`, når brugeren må
            læse fakturaen, men ikke udføre handlingen. Ellers udskriver du `200`.
            """,
            [
                "Skriv én funktion `can(name, action, invoice_id)`, der returnerer `False`, medmindre en regel tillader det.",
                "Tjek i denne rækkefølge: kendt bruger, derefter om der må læses, derefter om handlingen må udføres.",
                "En faktura, der ikke findes, og en, brugeren ikke må læse, får samme svar.",
            ]),

        ["cybersecurity.authentication"] = new(
            "Tjek en hashet adgangskode",
            """
            Databasen gemmer ingen adgangskoder, kun en post på denne form:

            ```text
            pbkdf2_sha256$<iterations>$<salt as hex>$<hash as hex>
            ```

            Den første linje i input er en gemt post. Hver linje derefter er et loginforsøg. Udskriv `ok` for
            hvert forsøg, der passer til posten, og `wrong` for hvert, der ikke gør.

            Hash forsøget med `hashlib.pbkdf2_hmac` med SHA-256 og det salt og antal iterationer, der står i
            posten. Sammenlign med `hmac.compare_digest`. En adgangskode må gerne indeholde mellemrum.

            Antallet af iterationer er meget lille her, så testene kører hurtigt. I virkeligheden anbefaler
            OWASP 600.000 til PBKDF2 med SHA-256.
            """,
            [
                "`bytes.fromhex(salt_hex)` laver saltet om til bytes igen.",
                "`hashlib.pbkdf2_hmac(\"sha256\", attempt.encode(), salt, int(iterations))` returnerer hashen som bytes.",
                "`hmac.compare_digest(a, b)` sammenligner uden at røbe gennem tidsforbruget, hvor meget der passede.",
            ]),

        ["cybersecurity.sql-injection"] = new(
            "Ret varesøgningen",
            """
            Denne varesøgning bygger sin SQL ud fra brugerens input. Ret den.

            Den første linje i input er kolonnen, der skal sorteres efter, `name` eller `price`. Den anden er
            søgeteksten. Udskriv hver udgivet vare, hvis navn indeholder teksten, som `name price` i den valgte
            rækkefølge. Hvis intet passer, udskriver du `no results`.

            Varer, der ikke er udgivet, må aldrig dukke op, uanset hvad input er. Enhver anden sortering end
            `name` eller `price` betyder `name`.

            For eksempel giver dette input

            ```text
            price
            lamp
            ```

            dette output

            ```text
            Desk lamp 25
            Floor lamp 60
            ```
            """,
            [
                "Sæt et `?`, hvor søgeteksten skal stå, og giv værdien i en tuple som andet argument til `execute`.",
                "`%`-tegnene hører til i værdien: `(f\"%{term}%\",)`.",
                "Et kolonnenavn kan ikke være en parameter. Slå `sort` op i en dictionary med en standardværdi.",
            ]),
    };
}
