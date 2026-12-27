namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    private static readonly Dictionary<string, string> SecurityFoundations = new()
    {
        ["Which of these can a server safely use to decide who is making a request?"] = "Hvilken af disse kan en server trygt bruge til at afgøre, hvem der sender en request?",
        ["Which of these values did the client never get to write?"] = "Hvilken af værdierne har klienten aldrig haft lov til at skrive?",
        ["The server created the session at login and keeps the user ID itself. Everything in the form or body can be changed by whoever sends the request."] = "Serveren oprettede sessionen ved login og gemmer selv bruger-id'et. Alt i formularen eller body'en kan ændres af den, der sender requesten.",
        ["The user ID stored in the server's own session"] = "Bruger-id'et, der er gemt i serverens egen session",
        ["A userId hidden field in the form"] = "Et skjult felt med userId i formularen",
        ["An isManager value in the request body"] = "En isManager-værdi i requestens body",
        ["A role chosen in a disabled dropdown"] = "En rolle valgt i en deaktiveret rulleliste",
        ["A server on your computer listens on 127.0.0.1:8000. Who can connect to it?"] = "En server på din computer lytter på 127.0.0.1:8000. Hvem kan forbinde til den?",
        ["What kind of address is 127.0.0.1?"] = "Hvilken slags adresse er 127.0.0.1?",
        ["127.0.0.1 is the loopback address. Traffic to it never leaves the machine."] = "127.0.0.1 er loopback-adressen. Trafik til den forlader aldrig maskinen.",
        ["Only programs on the same computer"] = "Kun programmer på den samme computer",
        ["Every device on the same Wi-Fi"] = "Alle enheder på det samme wifi",
        ["Anyone on the internet"] = "Alle på internettet",
        ["Only devices that trust its certificate"] = "Kun enheder, der stoler på dens certifikat",
        ["Apart from root, who can read the file in this listing?"] = "Hvem kan ud over root læse filen i denne listning?",
        ["Split the permissions into owner, group and others."] = "Del rettighederne op i ejer, gruppe og andre.",
        ["The owner webapp has rw-, the group devs has r--, and everyone else has ---."] = "Ejeren webapp har rw-, gruppen devs har r--, og alle andre har ---.",
        ["The user webapp and members of the group devs"] = "Brugeren webapp og medlemmerne af gruppen devs",
        ["Only the user webapp"] = "Kun brugeren webapp",
        ["Every user on the machine"] = "Alle brugere på maskinen",
        ["Members of devs, but not webapp"] = "Medlemmerne af devs, men ikke webapp",
        ["You run a deliberately vulnerable VM for practice. Which network setup is safe for it?"] = "Du kører en bevidst sårbar VM til øvelse. Hvilken netværksopsætning er sikker til den?",
        ["Which setup gives nothing outside your own computer a way in?"] = "Hvilken opsætning giver intet uden for din egen computer en vej ind?",
        ["A host-only network connects only the host and its VMs. Bridged and port forwarding let other machines reach the target, and a password does not remove its flaws."] = "Et host-only-netværk forbinder kun værten og dens VM'er. Bridged og viderestilling af porte lader andre maskiner nå målet, og en adgangskode fjerner ikke dets fejl.",
        ["A single Host-only adapter"] = "En enkelt Host-only-adapter",
        ["A Bridged adapter"] = "En Bridged-adapter",
        ["A Bridged adapter and a strong login password"] = "En Bridged-adapter og en stærk adgangskode til login",
        ["NAT with a port forwarded from your home network"] = "NAT med en port viderestillet fra dit hjemmenetværk",
    };
}
