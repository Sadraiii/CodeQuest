namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    private static readonly Dictionary<string, string> SecurityWeb = new()
    {
        ["A logged-in customer changes the order number in this request and sees a stranger's order. What fixes it?"] = "En kunde, der er logget ind, ændrer ordrenummeret i denne request og ser en fremmeds ordre. Hvad retter fejlen?",
        ["Check on the server that the order belongs to the logged-in user"] = "At tjekke på serveren, at ordren tilhører den bruger, der er logget ind",
        ["Use long random order numbers instead of counting upwards"] = "At bruge lange tilfældige ordrenumre i stedet for at tælle opad",
        ["Hide the order number from the page with JavaScript"] = "At skjule ordrenummeret på siden med JavaScript",
        ["Require HTTPS for the orders endpoint"] = "At kræve HTTPS på endpointet for ordrer",
        ["The customer is already logged in and sends the request by hand."] = "Kunden er allerede logget ind og sender requesten i hånden.",
        ["Every request for an object needs a server-side check that this user may have this object. Random numbers and hidden values only make the ID harder to find."] = "Hver request efter et objekt kræver et tjek på serveren af, at netop denne bruger må få netop dette objekt. Tilfældige numre og skjulte værdier gør kun ID'et sværere at finde.",
        ["A new application has to store its users' passwords. Which choice is right?"] = "En ny applikation skal gemme brugernes adgangskoder. Hvilket valg er det rigtige?",
        ["Hash each one with Argon2id and its own random salt"] = "Hash hver af dem med Argon2id og sit eget tilfældige salt",
        ["Hash each one with a single round of SHA-256 and no salt"] = "Hash hver af dem med en enkelt omgang SHA-256 uden salt",
        ["Encrypt them all with AES under one shared key"] = "Krypter dem alle med AES og én fælles nøgle",
        ["Keep them as text in a table only administrators can read"] = "Gem dem som tekst i en tabel, kun administratorer kan læse",
        ["Assume the database is stolen. Which choice still makes every password expensive to find?"] = "Gå ud fra, at databasen bliver stjålet. Hvilket valg gør det stadig dyrt at finde hver adgangskode?",
        ["A slow password hashing function with a unique salt makes guessing costly and has to be attacked one user at a time. Encryption can be reversed by whoever gets the key."] = "En langsom funktion til hashing af adgangskoder med et unikt salt gør det dyrt at gætte, og hver bruger skal angribes for sig. Kryptering kan vendes om af den, der får fat i nøglen.",
        ["Which change removes the SQL injection in this line?"] = "Hvilken ændring fjerner SQL injection i denne linje?",
        ["Use a placeholder in the query and pass the email as a parameter"] = "Brug en pladsholder i forespørgslen, og send e-mailen med som parameter",
        ["Remove the word SELECT from the email before building the query"] = "Fjern ordet SELECT fra e-mailen, før forespørgslen bygges",
        ["Check the email's format with JavaScript before it is sent"] = "Tjek e-mailens format med JavaScript, før den sendes",
        ["Connect to the database over an encrypted connection"] = "Forbind til databasen over en krypteret forbindelse",
        ["The problem is that the value becomes part of the SQL text."] = "Problemet er, at værdien bliver en del af SQL-teksten.",
        ["A parameterized query keeps the SQL fixed and sends the value separately, so nothing in the email can change what the query does."] = "En parameteriseret forespørgsel holder SQL-koden fast og sender værdien for sig, så intet i e-mailen kan ændre, hvad forespørgslen gør.",
    };
}
