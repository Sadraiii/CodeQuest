namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    private static readonly Dictionary<string, string> SecurityPro = new()
    {
        ["A user on a Linux lab machine belongs to the group staff and may run one script as root through sudo. Why can this user get full root access?"] =
            "En bruger på en Linux-maskine i laboratoriet er med i gruppen staff og må køre ét script som root gennem sudo. Hvorfor kan brugeren få fuld root-adgang?",
        ["The group staff can change the script, and root runs whatever is in it"] = "Gruppen staff kan ændre scriptet, og root kører det, der står i det",
        ["NOPASSWD gives every sudo command root's password"] = "NOPASSWD giver alle sudo-kommandoer roots adgangskode",
        ["Shell scripts ignore file permissions when started with sudo"] = "Shellscripts ignorerer filrettigheder, når de startes med sudo",
        ["Root owns the script, so anyone who runs it becomes its owner"] = "Root ejer scriptet, så alle, der kører det, bliver ejer af det",
        ["Read the middle three permission letters and ask who they apply to."] = "Læs de midterste tre rettighedsbogstaver, og spørg, hvem de gælder for.",
        ["The group has write access. The user can put any command in the script and run it with sudo. Only root should be able to change it."] =
            "Gruppen har skriveadgang. Brugeren kan skrive en vilkårlig kommando i scriptet og køre det med sudo. Kun root bør kunne ændre det.",
        ["A Windows domain log shows one address with one failed sign-in each for 40 different accounts within two minutes. What does this pattern most likely show?"] =
            "En log i et Windows-domæne viser én adresse med ét mislykket login for hver af 40 forskellige konti inden for to minutter. Hvad viser det mønster mest sandsynligt?",
        ["Password spraying: a common password tried against many accounts"] = "Password spraying: en almindelig adgangskode prøvet mod mange konti",
        ["Brute force aimed at a single account"] = "Brute force mod en enkelt konto",
        ["Kerberoasting of a service account"] = "Kerberoasting af en servicekonto",
        ["One user who has forgotten a password"] = "En enkelt bruger, der har glemt sin adgangskode",
        ["Compare the number of accounts with the number of attempts on each."] = "Sammenlign antallet af konti med antallet af forsøg på hver.",
        ["Spraying tries few passwords on many accounts, so no single account reaches the lockout limit. Look for a successful sign-in from the same address."] =
            "Spraying prøver få adgangskoder på mange konti, så ingen enkelt konto rammer grænsen for låsning. Se efter et vellykket login fra samme adresse.",
        ["Your written scope lists 10.20.30.0/28. During testing you find that a server in scope also talks to 10.20.30.40. What do you do?"] =
            "Dit skriftlige scope omfatter 10.20.30.0/28. Under testen opdager du, at en server i scope også taler med 10.20.30.40. Hvad gør du?",
        ["Leave that address untouched, note it, and ask for the scope to be extended in writing if needed"] = "Lader adressen være, noterer den og beder om en skriftlig udvidelse af scope, hvis der er brug for det",
        ["Scan it gently, since it is connected to a server in scope"] = "Scanner den forsigtigt, da den er forbundet med en server i scope",
        ["Test it and state in the report that it was outside the scope"] = "Tester den og skriver i rapporten, at den lå uden for scope",
        ["Ask a developer in chat and test it if they say yes"] = "Spørger en udvikler i chatten og tester den, hvis svaret er ja",
        ["Work out which addresses a /28 starting at .0 contains."] = "Regn ud, hvilke adresser et /28, der starter ved .0, indeholder.",
        ["A /28 at .0 covers .0 to .15, so .40 is out of scope. Only a written change from someone with authority adds it."] =
            "Et /28 ved .0 dækker .0 til .15, så .40 er uden for scope. Kun en skriftlig ændring fra en med bemyndigelse kan tilføje den.",
    };
}
