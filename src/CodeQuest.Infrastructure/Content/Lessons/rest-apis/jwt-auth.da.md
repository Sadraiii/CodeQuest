## Tokens og Authorization-headeren

Mange API'er autentificerer hver request med et **bearer token**. Klienten logger ind én gang, får et token og sender det med i en header i hver request:

```http
GET /heroes/me HTTP/1.1
Host: api.example.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZGEiLCJyb2xlIjoiTWFnZSJ9.c2lnbmF0dXJl
```

Et **JWT** (JSON Web Token) har tre Base64URL-kodede dele adskilt af punktummer: en **header**, en **payload** med *claims* (f.eks. `sub`, brugerens id, og `exp`, udløbstidspunktet) og en **signatur**. Serveren kontrollerer signaturen for at sikre sig, at tokenet er ægte og uændret.

Payloaden er kun kodet, **ikke krypteret**: alle, der har tokenet, kan læse den. Læg aldrig hemmeligheder i et JWT, brug altid HTTPS, og giv dine tokens kort levetid.

?> Kan en klient læse claims i et JWT, den har modtaget?
+ Ja, payloaden er bare Base64URL-kodet JSON
- Nej, payloaden er krypteret med serverens nøgle
- Kun hvis den kender signeringsnøglen
- Kun udløbstidspunktet kan læses
hint: Er signering det samme som kryptering?
why: Et almindeligt JWT er signeret, ikke krypteret. Signaturen forhindrer, at nogen ændrer i det ubemærket, men alle kan afkode og læse payloaden.

## Beskyt endpoints i ASP.NET Core

Tilføj pakken `Microsoft.AspNetCore.Authentication.JwtBearer`, registrér JWT bearer-handleren, og markér de endpoints, der kræver, at brugeren er logget ind:

```csharp
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication().AddJwtBearer();   // indstillinger fra konfigurationen
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapGet("/realm", () => "Alle kan se kortet");

app.MapGet("/heroes/me", (ClaimsPrincipal user) => $"Hej, {user.Identity?.Name}")
    .RequireAuthorization();

app.Run();
```

`AddJwtBearer()` validerer tokenets signatur, udsteder (*issuer*), modtager (*audience*) og udløbstid. `.RequireAuthorization()` afviser requests uden et gyldigt token. Handleren kan tage en `ClaimsPrincipal` som parameter for at læse brugerens claims. Når du tester lokalt, kan `dotnet user-jwts create` udstede et token til udvikling og skrive de tilhørende indstillinger i din konfiguration.

?> Gør koden færdig, så kun brugere, der er logget ind, når `/heroes/me`.
```fill
builder.Services.«AddAuthentication»().AddJwtBearer();
builder.Services.«AddAuthorization»();

app.MapGet("/heroes/me", (ClaimsPrincipal user) => $"Hello, {user.Identity?.Name}")
    .«RequireAuthorization»();
```
decoy: AllowAnonymous
decoy: AddCors
decoy: RequireHost
hint: Én tjeneste finder ud af, hvem der kalder, en anden afgør, hvad de må, og endpointet skal bede om det.
why: Authentication læser tokenet, authorization håndhæver reglerne, og `RequireAuthorization` slår reglen til for dette endpoint.

## 401 eller 403, og policies

De to statuskoder for "nej" betyder ikke det samme:

| Status | Betydning | Eksempel |
|---|---|---|
| **401 Unauthorized** | Vi ved ikke, hvem du er | manglende, udløbet eller forfalsket token |
| **403 Forbidden** | Vi ved, hvem du er, og du har ikke adgang | en spiller, der er logget ind, kalder et admin-endpoint |

Brug **policies**, når et gyldigt token ikke er nok:

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("GameMaster", policy => policy.RequireRole("gm"));

app.MapDelete("/heroes/{id:int}", (int id) => TypedResults.NoContent())
    .RequireAuthorization("GameMaster");
```

Hold signeringsnøgler ude af versionsstyringen (brug user secrets under udvikling og en secret store i produktion), og validér hvert token i hver request.

?> En spiller med et gyldigt token, men uden rollen `gm`, kalder delete-endpointet ovenfor. Hvad er statuskoden?
- `401 Unauthorized`
+ `403 Forbidden`
- `204 No Content`
- `400 Bad Request`
hint: Ved serveren, hvem der kalder?
why: Tokenet er gyldigt, så spilleren er autentificeret. Spilleren mangler bare den krævede rolle, og det giver 403 Forbidden.
