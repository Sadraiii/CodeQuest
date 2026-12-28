namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>The Deep Woods: lesson titles, summaries, trial questions and answer options.</summary>
    private static Dictionary<string, string> PythonDeep => new()
    {
        ["The Deep Woods"] = "Den Dybe Skov",
        ["Older trees, longer roots. Python's deeper machinery lives here."] = "Ældre træer og længere rødder. Her bor Pythons dybere maskineri.",
        ["Iterators & Generators"] = "Iteratorer og generatorer",
        ["Produce values one at a time and build pipelines that barely use memory."] = "Lav værdier én ad gangen, og byg kæder, der næsten ikke bruger hukommelse.",
        ["Can a generator start over once it has been used up?"] = "Kan en generator starte forfra, når den er brugt op?",
        ["The first sum() consumes the generator. The second finds nothing left, and the sum of nothing is 0."] = "Den første sum() bruger generatoren op. Den anden finder ikke noget tilbage, og summen af ingenting er 0.",
        ["Decorators"] = "Decorators",
        ["Wrap functions to add logging, retries and caching without touching their code."] = "Pak funktioner ind, så de får logning, nye forsøg og caching, uden at du rører deres kode.",
        ["What is @log written above def f(): shorthand for?"] = "Hvad er @log skrevet over def f(): en genvej til?",
        ["What goes into a decorator, and where does its result end up?"] = "Hvad går ind i en decorator, og hvor havner dens resultat?",
        ["Python defines f, passes it to log and binds the name f to whatever log returns."] = "Python definerer f, giver den til log og binder navnet f til det, log returnerer.",
        ["Context Managers & Files"] = "Context managers og filer",
        ["Read and write files safely, and write your own with blocks."] = "Læs og skriv filer sikkert, og lav dine egne with-blokke.",
        ["What happens on the last line?"] = "Hvad sker der på den sidste linje?",
        ["It adds ! to the file"] = "Den føjer ! til filen",
        ["It raises a ValueError"] = "Den udløser en ValueError",
        ["It opens the file again"] = "Den åbner filen igen",
        ["It is silently ignored"] = "Den bliver stiltiende ignoreret",
        ["What did with do when its block ended?"] = "Hvad gjorde with, da blokken sluttede?",
        ["The file was closed at the end of the block, and writing to a closed file raises a ValueError."] = "Filen blev lukket, da blokken sluttede, og at skrive til en lukket fil udløser en ValueError.",
        ["Type Hints"] = "Type hints",
        ["Describe your code so tools can catch mistakes before it runs."] = "Beskriv din kode, så værktøjer kan fange fejl, før den kører.",
        ["A TypeError"] = "En TypeError",
        ["Who checks the hints while the program runs?"] = "Hvem tjekker dine hints, mens programmet kører?",
        ["Nobody does. Python ignores the hints when calling, so + joins the two strings."] = "Det gør ingen. Python ignorerer hints ved kaldet, så + sætter de to strenge sammen.",
        ["Protocols & Dunder Methods"] = "Protocols og dunder-metoder",
        ["Make your objects work with len(), ==, loops and operators."] = "Få dine objekter til at virke med len(), ==, loops og operatorer.",
        ["NotImplemented asks Python to try the other side. What can an int say about a Money?"] = "NotImplemented beder Python om at prøve den anden side. Hvad kan en int sige om en Money?",
        ["Neither side knows how to compare them, so == falls back to identity, which is False here."] = "Ingen af siderne ved, hvordan de skal sammenlignes, så == sammenligner på identitet i stedet, og det giver False her.",
        ["asyncio"] = "asyncio",
        ["Wait for many things at once with async, await and task groups."] = "Vent på mange ting på én gang med async, await og task groups.",
        ["Which names get printed?"] = "Hvilke navne bliver udskrevet?",
        ["What does calling a coroutine function do on its own?"] = "Hvad gør et kald af en coroutine-funktion helt alene?",
        ["job(\"a\") only creates a coroutine object that nobody runs, and Python warns about it. Only job(\"b\") is awaited."] = "job(\"a\") laver kun et coroutine-objekt, som ingen kører, og Python advarer om det. Kun job(\"b\") bliver awaited.",
    };
}
