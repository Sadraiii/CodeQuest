namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> SecurityWeb2 = new()
    {
        ["cybersecurity.xss-and-csrf"] = new(
            "Encode kommentarerne",
            """
            En side viser brugernes kommentarer. Hver inputlinje er `author|comment`. Udskriv et
            listepunkt pr. linje:

            ```text
            <li data-author="Ada">Nice post</li>
            ```

            Begge værdier kommer fra brugere, så encode dem til HTML: `<`, `>`, `&` og begge slags
            anførselstegn skal ankomme på siden som tekst. Skriv dem som `&lt;`, `&gt;`, `&amp;`, `&quot;`
            (dobbelt anførselstegn) og `&#x27;` (enkelt anførselstegn). Selve kommentaren må gerne
            indeholde `|`.
            """,
            [
                "Standardbiblioteket har et modul, der hedder `html`.",
                "`html.escape` encoder som standard også anførselstegn, og det betyder noget inde i en attribut.",
                "Encode begge værdier dér, hvor du udskriver dem, hver præcis én gang.",
            ]),

        ["cybersecurity.misconfiguration-and-review"] = new(
            "Gennemgå indstillingerne",
            """
            Hver inputlinje er en indstilling i produktion, skrevet som `name=value`. Udskriv en
            advarsel for hver usikker indstilling, i den rækkefølge de står:

            | Usikker, når | Udskriv |
            |---|---|
            | `debug` er `true` | `debug: turn it off` |
            | `admin_password` er tom, `admin`, `password` eller `changeme` | `admin_password: change the default` |
            | `cookie_secure` er `false` | `cookie_secure: set it to true` |
            | `cors_origin` er `*` | `cors_origin: list the allowed origins` |

            Se bort fra store og små bogstaver og fra mellemrum omkring navnet og værdien. Hvis intet
            er usikkert, skal du udskrive `OK`.
            """,
            [
                "Del hver linje ved det første `=`, og brug så `strip()` og `lower()` på begge dele.",
                "Saml advarslerne i en liste, mens du læser.",
                "Udskriv kun `OK`, hvis listen stadig er tom til sidst.",
            ]),

        ["cybersecurity.testing-method"] = new(
            "Bliv inden for scope",
            """
            Før et værktøj rører en adresse, skal du tjekke den mod det, du har fået tilladelse til at
            teste.

            Den første inputlinje indeholder de tilladte netværk, adskilt af mellemrum. Den anden linje
            indeholder udelukkede adresser eller `-`, hvis der ingen er. Hver linje derefter er et mål.

            Udskriv `ALLOW target`, når målet er en IP-adresse inden for et tilladt netværk og ikke er
            udelukket. Ellers udskriv `REFUSE target`. Tekst, der ikke er en IP-adresse, afvises.
            """,
            [
                "Modulet `ipaddress` forstår netværk som `192.168.56.0/24`.",
                "`address in network` fortæller, om en adresse hører til et netværk.",
                "`ipaddress.ip_address` rejser `ValueError` for tekst, der ikke er en adresse. Afvis den.",
            ]),
    };
}
