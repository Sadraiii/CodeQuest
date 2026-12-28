using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class QuestionBank
{
    private static Dictionary<string, Question> SecurityWeb() => new()
    {
        ["cybersecurity/access-control"] = Q(
            "A logged-in customer changes the order number in this request and sees a stranger's order. What fixes it?",
            "GET /api/orders/89",
            ["Check on the server that the order belongs to the logged-in user", "Use long random order numbers instead of counting upwards", "Hide the order number from the page with JavaScript", "Require HTTPS for the orders endpoint"], 0,
            "The customer is already logged in and sends the request by hand.",
            "Every request for an object needs a server-side check that this user may have this object. Random numbers and hidden values only make the ID harder to find."),
        ["cybersecurity/authentication"] = Q(
            "A new application has to store its users' passwords. Which choice is right?",
            null,
            ["Hash each one with Argon2id and its own random salt", "Hash each one with a single round of SHA-256 and no salt", "Encrypt them all with AES under one shared key", "Keep them as text in a table only administrators can read"], 0,
            "Assume the database is stolen. Which choice still makes every password expensive to find?",
            "A slow password hashing function with a unique salt makes guessing costly and has to be attacked one user at a time. Encryption can be reversed by whoever gets the key."),
        ["cybersecurity/sql-injection"] = Q(
            "Which change removes the SQL injection in this line?",
            "query = \"SELECT * FROM users WHERE email = '\" + email + \"'\"",
            ["Use a placeholder in the query and pass the email as a parameter", "Remove the word SELECT from the email before building the query", "Check the email's format with JavaScript before it is sent", "Connect to the database over an encrypted connection"], 0,
            "The problem is that the value becomes part of the SQL text.",
            "A parameterized query keeps the SQL fixed and sends the value separately, so nothing in the email can change what the query does."),
    };
}
