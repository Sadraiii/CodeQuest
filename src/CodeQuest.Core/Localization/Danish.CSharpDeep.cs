namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>The High Keep: lesson titles, summaries, trial questions and answer options.</summary>
    private static Dictionary<string, string> CSharpDeep => new()
    {
        ["The High Keep"] = "Det Høje Tårn",
        ["The Citadel's upper floors, where types bend without breaking."] = "Citadellets øverste etager, hvor typer bøjer uden at knække.",
        ["Interfaces & Polymorphism"] = "Interfaces og polymorfi",
        ["Dispatch through contracts, and know when override, hiding or no interface at all is right."] = "Kald gennem kontrakter, og vid, hvornår override, skjuling eller slet intet interface er det rigtige.",
        ["One member is overridden, the other only hidden. The variable is a Shape."] = "Det ene medlem er overskrevet, det andet kun skjult. Variablen er en Shape.",
        ["Name is virtual and overridden, so the Circle version runs. Kind is hidden with new, so the variable's type, Shape, picks the version."] = "Name er virtual og overskrevet, så Circles version kører. Kind er skjult med new, så variablens type, Shape, vælger versionen.",
        ["Delegates & Events"] = "Delegates og events",
        ["Pass methods around, capture variables safely and publish events that don't leak."] = "Send metoder rundt, fang variabler sikkert, og udgiv events, der ikke lækker.",
        ["How many variables named i does the for loop have, and what is its value afterwards?"] = "Hvor mange variabler med navnet i har for-loopet, og hvad er værdien bagefter?",
        ["Both lambdas capture the same i. The loop has ended with i equal to 3, so each call writes 3."] = "Begge lambdaer fanger det samme i. Loopet er slut med i lig 3, så hvert kald skriver 3.",
        ["Exceptions & Disposal"] = "Exceptions og oprydning",
        ["Throw and catch with intent, keep stack traces and release resources on every path."] = "Kast og fang med omtanke, bevar stack traces, og frigiv ressourcer på alle veje.",
        ["Where does the using variable's scope end, compared with the catch block?"] = "Hvor slutter using-variablens scope i forhold til catch-blokken?",
        ["The exception leaves the try block, which disposes door on the way out, and only then does the catch body run."] = "Exceptionen forlader try-blokken, som rydder door op på vej ud, og først derefter kører catch-blokken.",
        ["Testing with xUnit"] = "Test med xUnit",
        ["Write facts and theories that fail for one clear reason, and control time and dependencies."] = "Skriv facts og theories, der fejler af én tydelig grund, og styr tid og afhængigheder.",
        ["An async method is expected to throw. Which line tests that correctly?"] = "En async-metode forventes at kaste. Hvilken linje tester det korrekt?",
        ["The exception arrives with the task, later. Something has to wait for it."] = "Exceptionen kommer med tasken, senere. Noget skal vente på den.",
        ["ThrowsAsync returns a task that must be awaited. Without await the test can finish before the assertion has checked anything."] = "ThrowsAsync returnerer en task, der skal awaites. Uden await kan testen blive færdig, før tjekket har kontrolleret noget.",
        ["Query and save with EF Core without N+1 queries, stale entities or shared contexts."] = "Hent og gem med EF Core uden N+1-forespørgsler, forældede entiteter eller delte contexts.",
        ["A list page only displays data from EF Core. Which query loads each guild's name and member count in one round trip, tracking nothing?"] = "En listeside viser kun data fra EF Core. Hvilken forespørgsel henter hvert guilds navn og medlemstal i én tur til databasen uden at tracke noget?",
        ["Look for a query that asks the database for exactly those two values."] = "Find en forespørgsel, der beder databasen om netop de to værdier.",
        ["A projection to values that aren't entities runs as one query and leaves the change tracker empty. ToList first loads the guilds without their heroes, so the counts are wrong, and Include tracks every entity."] = "En projektion til værdier, der ikke er entiteter, køres som én forespørgsel og efterlader change trackeren tom. Med ToList først hentes guildsene uden deres helte, så tallene bliver forkerte, og Include tracker alle entiteter.",
        ["SOLID & Patterns"] = "SOLID og mønstre",
        ["Use SOLID and a few patterns to make change cheap, and spot when they only add indirection."] = "Brug SOLID og få mønstre til at gøre ændringer billige, og opdag, hvornår de kun tilføjer ekstra lag.",
        ["ReadOnlyBag inherits Bag and throws NotSupportedException from Add. Which principle does that break?"] = "ReadOnlyBag arver fra Bag og kaster NotSupportedException fra Add. Hvilket princip bryder det?",
        ["Think of code that holds a Bag and calls Add on it."] = "Tænk på kode, der har en Bag og kalder Add på den.",
        ["Liskov substitution says a subtype must work wherever the base type does. Code that calls Add on a Bag breaks when handed a ReadOnlyBag."] = "Liskov substitution siger, at en undertype skal virke alle steder, hvor basistypen gør. Kode, der kalder Add på en Bag, går i stykker, når den får en ReadOnlyBag.",
        ["Interface naming"] = "Navngivning af interfaces",
        ["Open/closed only"] = "Kun open/closed",
        ["Entity Framework Core"] = "Entity Framework Core",
    };
}
