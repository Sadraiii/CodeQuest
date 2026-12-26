## Dit første program

Opret en konsolapp med .NET CLI, og kør den:

```bash
dotnet new console -o HelloQuest
cd HelloQuest
dotnet run
```

Skabelonens `Program.cs` indeholder en enkelt linje:

```csharp
Console.WriteLine("Hello, World!");
```

Det er et komplet program. C# understøtter **top-level statements**: compileren pakker koden i `Program.cs` ind i en genereret `Main`-metode, så du behøver ikke selv skrive en klasse og `Main` for at komme i gang. Kun **én** fil i et projekt må have top-level statements.

?> Hvor begynder en .NET-konsolapp at køre, når den bruger top-level statements?
- Ved den første klasse i projektet
+ Ved den første linje kode i filen med top-level statements
- Ved en metode, som du skal kalde `Start`
- I `appsettings.json`
hint: Compileren genererer et startpunkt for dig. Hvad pakker den ind?
why: Compileren laver dine top-level statements om til indholdet af en genereret `Main`-metode, så programmet starter ved den første af dem.

## Skriv til konsollen

`Console.WriteLine` udskriver en værdi efterfulgt af et linjeskift, mens `Console.Write` ikke tilføjer linjeskiftet. Med **strenginterpolation** (et `$` før anførselstegnet) kan du sætte udtryk ind mellem `{}`:

```csharp
var hero = "Ada";
var xp = 1250;
Console.WriteLine($"{hero} har {xp} XP");    // Ada har 1250 XP
Console.WriteLine($"{xp:N0} XP");            // 1.250 XP på en dansk computer, 1,250 XP på en engelsk
Console.Write("Intet linjeskift ");
Console.Write("her");
```

Statements slutter med **semikolon**, og C# skelner mellem store og små bogstaver: `console.writeline` kan ikke kompileres.

?> Hvad udskriver `Console.Write("A"); Console.WriteLine("B"); Console.Write("C");`?
- `A`, `B` og `C` på tre linjer
+ `AB` på én linje og derefter `C` på den næste
- `ABC` på én linje
- `A` på én linje og derefter `BC`
hint: Kun den ene af de to metoder tilføjer et linjeskift, og det kommer efter dens egen tekst.
why: `Write` udskriver `A` uden linjeskift, `WriteLine` udskriver `B` og derefter et linjeskift, så `C` starter på en ny linje.

## Sådan kører et .NET-program

Når du kører `dotnet run`, **bygger** SDK'et først dit projekt. C#-compileren oversætter din kode til **IL** (intermediate language), som gemmes i en `.dll`. Derefter indlæser .NET-runtimen filen, og dens **JIT-compiler** oversætter IL til maskinkode, første gang hver metode bliver kaldt.

```text
Program.cs --(kompilering)--> HelloQuest.dll (IL) --(runtime + JIT)--> maskinkode
```

Kompileringsfejl stopper buildet, så intet bliver kørt. Læs dem i outputtet: de viser filen, linjen og kolonnen samt en kode som `CS0103`, som du kan søge efter på learn.microsoft.com.

?> Du kommer til at skrive `Consle` i stedet for `Console`. Hvad sker der, når du kører `dotnet run`?
- Programmet starter og går ned, når det når til linjen
+ Buildet fejler med en kompileringsfejl, og intet bliver kørt
- .NET retter automatisk stavefejlen
- Linjen bliver sprunget over
hint: Hvad kommer først: at kompilere eller at køre?
why: C# bliver kompileret, før det kører. Et ukendt navn er en kompileringsfejl (CS0103), så buildet fejler, og programmet starter aldrig.
