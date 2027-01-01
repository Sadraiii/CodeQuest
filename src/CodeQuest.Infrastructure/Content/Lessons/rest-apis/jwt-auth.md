## Tokens and the Authorization header

Many APIs authenticate each request with a **bearer token**. The client signs in once, receives a token, and sends it in a header on every request:

```http
GET /heroes/me HTTP/1.1
Host: api.example.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZGEiLCJyb2xlIjoiTWFnZSJ9.c2lnbmF0dXJl
```

A **JWT** (JSON Web Token) has three Base64URL-encoded parts separated by dots: a **header**, a **payload** of *claims* (like `sub`, the user id, and `exp`, the expiry time) and a **signature**. The server checks the signature to know the token is genuine and unchanged.

The payload is only encoded, **not encrypted**: anyone holding the token can read it. Never put secrets in a JWT, always use HTTPS, and keep lifetimes short.

?> Can a client read the claims inside a JWT it received?
+ Yes, the payload is just Base64URL-encoded JSON
- No, the payload is encrypted with the server's key
- Only if it knows the signing key
- Only the expiry time is readable
hint: Is signing the same as encrypting?
why: A standard JWT is signed, not encrypted. The signature stops tampering, but anyone can decode and read the payload.

## Protecting endpoints in ASP.NET Core

Add the `Microsoft.AspNetCore.Authentication.JwtBearer` package, register the JWT bearer handler, and mark endpoints that need a signed-in user:

```csharp
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication().AddJwtBearer();   // settings from configuration
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapGet("/realm", () => "Anyone can see the map");

app.MapGet("/heroes/me", (ClaimsPrincipal user) => $"Hello, {user.Identity?.Name}")
    .RequireAuthorization();

app.Run();
```

`AddJwtBearer()` validates the token's signature, issuer, audience and expiry. `.RequireAuthorization()` rejects requests without a valid token. The handler can take a `ClaimsPrincipal` to read the user's claims. For local testing, `dotnet user-jwts create` issues a development token and writes the matching settings to your configuration.

?> Finish the code so that only signed-in users reach `/heroes/me`.
```fill
builder.Services.«AddAuthentication»().AddJwtBearer();
builder.Services.«AddAuthorization»();

app.MapGet("/heroes/me", (ClaimsPrincipal user) => $"Hello, {user.Identity?.Name}")
    .«RequireAuthorization»();
```
decoy: AllowAnonymous
decoy: AddCors
decoy: RequireHost
hint: One service finds out who the caller is, another decides what they may do, and the endpoint has to ask for it.
why: Authentication reads the token, authorization applies the rules, and `RequireAuthorization` turns the rule on for this endpoint.

## 401 versus 403, and policies

The two "no" status codes mean different things:

| Status | Meaning | Example |
|---|---|---|
| **401 Unauthorized** | We don't know who you are | missing, expired or forged token |
| **403 Forbidden** | We know who you are, and you're not allowed | a signed-in player calling an admin endpoint |

Use **policies** to require more than a valid token:

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("GameMaster", policy => policy.RequireRole("gm"));

app.MapDelete("/heroes/{id:int}", (int id) => TypedResults.NoContent())
    .RequireAuthorization("GameMaster");
```

Keep signing keys out of source control (use user secrets in development and a secret store in production), and validate every token on every request.

?> A player with a valid token but no `gm` role calls the delete endpoint above. What's the status?
- `401 Unauthorized`
+ `403 Forbidden`
- `204 No Content`
- `400 Bad Request`
hint: Does the server know who the caller is?
why: The token is valid, so the caller is authenticated. They just lack the required role, which is 403 Forbidden.
