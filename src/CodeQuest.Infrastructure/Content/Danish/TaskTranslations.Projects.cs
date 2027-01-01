namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Projects = new()
    {
        ["project.guild-ledger.1"] = new(
            "Tæl guldet",
            "Hver linje er `earn N` eller `spend N`. Læs indtil en tom linje, og udskriv så `Gold: <total>`.",
            [
                "`int(amount)` laver teksten om til et tal.",
                "Læg til ved `earn`, træk fra ved `spend`.",
            ]),
        ["project.guild-ledger.2"] = new(
            "Ingen gæld",
            "Lauget kan ikke bruge guld, det ikke har. Når et `spend` er større end beholdningen, udskrives `Refused: spend N`, og intet ændres.",
            [
                "Sammenlign beløbet med guldet, før du trækker fra.",
                "Med `elif` kan du tjekke afvisningen før det almindelige forbrug.",
            ]),
        ["project.guild-ledger.3"] = new(
            "Historikken",
            "Efter totalen udskrives alle gennemførte kommandoer, ældste først, nummereret fra 1, fx `1. earn 10`. Afviste udelades.",
            [
                "Gem kommandoerne i en liste, efterhånden som de lykkes.",
                "`enumerate(history, start=1)` giver dig numrene.",
            ]),

        ["project.quest-log.1"] = new(
            "Tilføj og vis",
            "Læs indtil en tom linje. `add <titel>` husker en quest. `list` udskriver hver quest som `1. titel`, eller `(none)`.",
            [
                "`line[4..]` er alt efter `add `.",
                "Et `for`-loop giver dig både nummeret og questen.",
            ]),
        ["project.quest-log.2"] = new(
            "Afslut quests",
            "`done N` markerer quest nummer N. En færdig quest vises som `1. [x] titel`, en åben som `1. [ ] titel`. Udskriv `No quest N`, når den ikke findes.",
            [
                "En quest har nu to ting: en titel og om den er færdig. Lav en lille klasse til den.",
                "Tjek nummeret mod `quests.Count`, før du bruger det.",
            ]),
        ["project.quest-log.3"] = new(
            "En oversigt",
            "`stats` udskriver `Done 1 of 3`, og `open` viser kun de ufærdige titler adskilt af `, `, eller `(none)`.",
            [
                "LINQ har `Count(q => q.Done)` og `Where(q => !q.Done)`.",
                "`string.Join(\", \", titles)` sætter titlerne på én linje.",
            ]),

        ["project.shop-cart.1"] = new(
            "Tegn efter hvert event",
            "Hver linje er `add <vare>`. Efter hvert event tegnes komponenten som `Cart (2): apple, bread`.",
            [
                "Blazor tegner en komponent igen efter en event-handler. Her er det en metode, du kalder.",
                "`string.Join(\", \", items)` viser varerne.",
            ]),
        ["project.shop-cart.2"] = new(
            "Fjern og tøm",
            "`remove <vare>` tager én ud. En tom kurv tegnes som `Cart is empty`. Et `remove` af noget, der ikke er der, ændrer intet, så intet tegnes.",
            [
                "`List.Remove` returnerer false, når der ikke var noget at fjerne.",
                "Tegn kun, når tilstanden har ændret sig.",
            ]),
        ["project.shop-cart.3"] = new(
            "Fortæl forælderen",
            "En forælder vil vide, når antallet ændrer sig, som med en `EventCallback`. Efter hver ændring udskrives `CountChanged: n`, før komponenten tegnes.",
            [
                "En `Action<int>` er en værdi, du kan kalde, ligesom en parameter, en forælder giver med.",
                "Læg begge kald i én metode, så ingen ændring kan glemme det ene.",
            ]),

        ["project.quest-api.1"] = new(
            "Opret og læs",
            "`POST /quests <titel>` svarer `201 /quests/<id>`. `GET /quests/<id>` svarer `200 <titel>` eller `404`. Id'er starter ved 1.",
            [
                "Id'et er den sidste del af stien: `parts[1].Split('/')[^1]`.",
                "201 betyder, at noget blev oprettet, og siger hvor.",
            ]),
        ["project.quest-api.2"] = new(
            "Slet og validér",
            "`DELETE /quests/<id>` svarer `204` eller `404`. Et `POST` uden titel svarer `400` og opretter intet.",
            [
                "Tjek `parts.Length`, før du læser `parts[2]`.",
                "`Dictionary.Remove` returnerer, om der var noget at fjerne.",
            ]),
        ["project.quest-api.3"] = new(
            "Vis dem alle",
            "`GET /quests` svarer `200` og derefter titlerne i id-rækkefølge adskilt af `, `. Uden quests svares der kun `200`.",
            [
                "Håndtér stien `/quests`, før du prøver at læse et id ud af den.",
                "En `SortedDictionary` holder id'erne i rækkefølge.",
            ]),

        ["project.login-guard.1"] = new(
            "Gem aldrig adgangskoden",
            "`register <navn> <kode>` udskriver `stored <navn> <hash>`, hvor hashen er de første 12 tegn af SHA-256 af `navn:kode`. `login <navn> <kode>` udskriver `welcome` eller `denied`.",
            [
                "`hashlib.sha256(text.encode()).hexdigest()` giver hashen som tekst.",
                "Sammenlign hashen af det indtastede med den gemte. Et rigtigt system ville også bruge en langsom hash med salt.",
            ]),
        ["project.login-guard.2"] = new(
            "Lås efter tre",
            "Efter tre forkerte adgangskoder i træk låses kontoen: alle senere logins udskriver `locked`. En rigtig kode nulstiller tællingen.",
            [
                "Tæl fejl pr. navn i endnu et opslagsværk.",
                "Tjek låsen, før du tjekker adgangskoden.",
            ]),
        ["project.login-guard.3"] = new(
            "Afvis svage koder",
            "`register` udskriver `weak` og gemmer intet, når koden er kortere end 8 tegn, indeholder navnet eller ikke har et ciffer.",
            [
                "Skriv én funktion, der siger, om en kode er svag.",
                "`any(c.isdigit() for c in password)` finder et ciffer.",
            ]),

        ["project.nearest-neighbour.1"] = new(
            "Find den nærmeste",
            "Læs eksempler `x y etiket` indtil en tom linje og derefter et punkt `x y`. Udskriv etiketten på det nærmeste eksempel.",
            [
                "Den kvadrerede afstand er nok til at se, hvad der er tættest.",
                "`min(examples, key=distance)` vælger den nærmeste.",
            ]),
        ["project.nearest-neighbour.2"] = new(
            "Spørg tre",
            "Lad de tre nærmeste eksempler stemme, og udskriv den hyppigste etiket. Der er altid mindst tre og aldrig stemmelighed.",
            [
                "Sortér efter afstand, og tag de tre første.",
                "`Counter(...).most_common(1)` giver vinderen.",
            ]),
        ["project.nearest-neighbour.3"] = new(
            "Hvor god er den?",
            "Efter eksemplerne og en tom linje kommer testlinjer `x y etiket` indtil endnu en tom linje. Udskriv `k=3 accuracy N%`, en hel procent.",
            [
                "Gør forudsigelsen til en funktion, du kan kalde for hvert testpunkt.",
                "Testdata må aldrig være blandt eksemplerne.",
            ]),

        ["project.dungeon-map.1"] = new(
            "Tæl de åbne felter",
            "Læs kortet indtil en tom linje: `#` er en væg, alt andet er åbent. Udskriv `open N`.",
            [
                "Gå gennem hver række og hvert felt i den.",
                "`sum` af sandt og falsk tæller de sande.",
            ]),
        ["project.dungeon-map.2"] = new(
            "Kan du komme ud?",
            "Du går op, ned, til venstre og til højre. Udskriv `yes`, hvis `E` kan nås fra `S`, ellers `no`, efter `open`-linjen.",
            [
                "Hold en kø af felter, der skal besøges, og en mængde af felter, der er set.",
                "Tjek, at en nabo er på kortet, før du kigger på den.",
            ]),
        ["project.dungeon-map.3"] = new(
            "Den korteste vej",
            "I stedet for `yes` udskrives `steps N` med det færreste antal træk fra `S` til `E`. Udskriv stadig `no`, når der ingen vej er.",
            [
                "Gem, hvor mange skridt det tog at nå hvert felt, i stedet for kun at du har set det.",
                "Bredde-først når hvert felt med det færreste antal skridt.",
            ]),

        ["project.order-service.1"] = new(
            "Tag imod ordrer",
            "Læs linjer med `vare pris` indtil en tom linje. Gem dem i en klasse `OrderRepository`, og udskriv `total N`.",
            [
                "Repository'et gemmer og returnerer kun ordrer. Sammenlægningen sker uden for det.",
                "`sum(price for _, price in orders)` lægger priserne sammen.",
            ]),
        ["project.order-service.2"] = new(
            "Skift rabatten",
            "Efter den tomme linje kommer et ord: `none`, `tenth` (10 % rabat, rundet ned) eller `bulk` (5 i rabat ved 3 ordrer eller flere). Udskriv `total N` med den rabat. Giv hver rabat sin egen funktion eller klasse, valgt fra et opslagsværk.",
            [
                "Et opslagsværk fra navn til funktion erstatter en kæde af `if`.",
                "En ny rabat skulle kun betyde en ny indgang.",
            ]),
        ["project.order-service.3"] = new(
            "Giv besked",
            "Lad tjenesten annoncere hver ordre til abonnenter uden at vide, hvem de er. Tilmeld en, der skriver `added <vare>`, efterhånden som ordrer kommer, og en, der tæller dem og udskriver `count N` før totalen.",
            [
                "Tjenesten får en liste af funktioner og kalder hver af dem.",
                "Tjenesten importerer eller nævner aldrig en udskriver.",
            ]),

        ["project.packet-router.1"] = new(
            "Match et netværk",
            "Læs først ruter `netværk port` indtil en tom linje, derefter modtageradresser indtil en tom linje. Udskriv porten på den rute, der indeholder hver adresse, eller `drop`.",
            [
                "`address in network` siger, om adressen hører til netværket.",
                "`next(..., \"drop\")` giver et alternativ, når intet passer.",
            ]),
        ["project.packet-router.2"] = new(
            "Det længste præfiks vinder",
            "Når flere ruter indeholder en adresse, vælges den mest specifikke: den med det længste præfiks.",
            [
                "`network.prefixlen` er tallet efter `/`.",
                "Saml alle træf, og tag det med det største præfiks.",
            ]),
        ["project.packet-router.3"] = new(
            "Pakker der lever for længe",
            "Hver modtagerlinje er nu `adresse ttl`. En pakke med TTL 1 eller mindre udskriver `expired`. De andre udskriver porten og den nye TTL, én lavere, fx `lan 63`.",
            [
                "Tjek TTL, før du leder efter en rute.",
                "Hver router sænker TTL med én, så en vildfaren pakke ikke kører i ring for evigt.",
            ]),

        ["project.hero-report.1"] = new(
            "De rigeste først",
            "Vis hver helts `name` og `gold`, med mest guld først. Helte med lige meget guld kommer i navnerækkefølge.\n\nTabellerne er `heroes (name, gold)` og `quests (hero, title, reward)`.",
            [
                "To kolonner, og `ORDER BY` kan tage flere end én.",
                "`ORDER BY gold DESC, name` sorterer efter guld faldende og derefter efter navn.",
            ]),
        ["project.hero-report.2"] = new(
            "Tæl opgaverne",
            "Tilføj en tredje kolonne: hvor mange opgaver hver helt har. En helt uden opgaver skal stadig vises, med `0`.",
            [
                "Hvilket join beholder de helte, der ikke matcher noget?",
                "Brug `LEFT JOIN`, gruppér efter helt, og tæl en kolonne fra `quests`.",
            ]),
        ["project.hero-report.3"] = new(
            "Samlet formue",
            "Tilføj en fjerde kolonne: heltens guld plus belønningerne fra alle heltens opgaver. Sortér efter summen, den højeste først, og derefter efter navn.",
            [
                "Hvad er `SUM` af slet ingen rækker?",
                "`COALESCE(SUM(q.reward), 0)` gør en manglende sum til 0.",
            ]),

        ["project.potion-shop.1"] = new(
            "Fyld hylderne",
            "Hver linje er `add NAME N`. Læs indtil en tom linje, og udskriv derefter `Potions: <total>`.",
            [
                "Antallet kommer ind som tekst.",
                "`Number(amount)` laver det om til et tal, du kan lægge til.",
            ]),
        ["project.potion-shop.2"] = new(
            "Sælg kun det, du har",
            "Tilføj `sell NAME N`. Husk hver eliksir for sig. Sælger du flere, end du har, sker der intet, og programmet udskriver `Not enough NAME`.",
            [
                "Én samlet sum kan ikke skelne eliksirerne. Hvad kobler et navn til et antal?",
                "Et `Map` holder et antal pr. navn. Læg værdierne sammen til sidst.",
            ]),
        ["project.potion-shop.3"] = new(
            "Lagerlisten",
            "Udskriv efter summen `NAME: N` for hver eliksir, du stadig har, i navnerækkefølge.",
            [
                "Et `Map` husker den rækkefølge, navnene kom i, og det er ikke navnerækkefølge.",
                "Sortér `[...stock.keys()]`, og spring dem med 0 tilbage over.",
            ]),

        ["project.inn-page.1"] = new(
            "Slå dørene op",
            "Lad fanens titel og en `h1` sige `The Lantern Inn`, og tilføj ét afsnit: `A warm bed and hot soup.`",
            [
                "Fanens titel hører til i head, overskriften i body.",
                "`<title>` til fanen, `<h1>` og `<p>` til siden.",
            ]),
        ["project.inn-page.2"] = new(
            "Hæng menuen op",
            "Tilføj under afsnittet en `nav` med et link `See the menu`, der går til `#menu`. Derefter en `section` med id'et `menu`, en `h2` med teksten `Menu` og en liste med `Soup`, `Bread` og `Cider`.",
            [
                "Et link til `#menu` hopper til det element, hvis id er `menu`.",
                "En liste er en `ul` med én `li` for hver ret.",
            ]),
        ["project.inn-page.3"] = new(
            "Tænd lanternerne",
            "Tilføj et `style`-element i head: centrér `h1`, farv listepunkterne `saddlebrown`, og giv `section` 16px padding.",
            [
                "Hver regel er en selektor og derefter erklæringerne i krøllede parenteser.",
                "`text-align`, `color` og `padding` er de tre egenskaber.",
            ]),

        ["project.quest-board.1"] = new(
            "Slå en opgave op",
            "Feltet `#quest` styres af state. Et klik på `#add` tilføjer en `li` med opgavens navn i en `span` og tømmer feltet.",
            [
                "Feltets tekst og listen er to stykker state.",
                "Lav et nyt array med `[...quests, item]` i stedet for at ændre det gamle.",
            ]),
        ["project.quest-board.2"] = new(
            "Kryds den af",
            "Giv hver `li` en knap med klassen `done`. Et klik på den giver den `li` klassen `done`, og et klik mere fjerner den igen.",
            [
                "Om en opgave er klaret, hører til i dens eget element i state.",
                "Kør `map` over opgaverne, og vend kun `done`, hvor indekset passer.",
            ]),
        ["project.quest-board.3"] = new(
            "Ryd tavlen",
            "Tilføj en `p` med id'et `left`, der viser `Left: N`, antallet af opgaver der ikke er klaret, og en knap `#clear`, der fjerner de klarede.",
            [
                "Antallet tilbage kan regnes ud fra listen, mens der renderes.",
                "`filter` giver både antallet og listen, der skal beholdes.",
            ]),
    };

    private static readonly Dictionary<string, (string Title, string About)> ProjectNames = new()
    {
        ["guild-ledger"] = ("Laugets regnskab", "Hold styr på laugets guld, én kommando ad gangen."),
        ["quest-log"] = ("Questloggen", "Byg en lille huskeliste til quests."),
        ["shop-cart"] = ("Butikkens kurvkomponent", "Efterlign tilstanden i en kurvkomponent: der kommer events, og den tegner sig."),
        ["quest-api"] = ("Quest-API'et", "Svar på forespørgsler om quests, som et REST-API ville."),
        ["login-guard"] = ("Loginvagten", "Byg den del af et loginsystem, der holder angribere ude."),
        ["nearest-neighbour"] = ("Den nærmeste nabo", "Byg en klassifikator, der lærer af eksempler, trin for trin."),
        ["dungeon-map"] = ("Fangekælderens kort", "Læs et kort over en fangekælder, og find vej igennem."),
        ["order-service"] = ("Ordretjenesten", "Byg en ordretjeneste ud, uden at den bliver til en rodebunke."),
        ["packet-router"] = ("Pakkeruteren", "Bestem, hvor hver pakke skal hen, som en router gør."),
        ["hero-report"] = ("Skatkammerets rapport", "Skriv én forespørgsel, der vokser til en rapport om laugets helte."),
        ["potion-shop"] = ("Eliksirbutikken", "Hold styr på hylderne i en eliksirbutik, én kommando ad gangen."),
        ["inn-page"] = ("Kroens hjemmeside", "Byg en side til en kro: først ordene, så menuen og til sidst udseendet."),
        ["quest-board"] = ("Opgavetavlen", "Byg en tavle, hvor opgaver slås op, krydses af og ryddes væk."),
    };
}
