## Requests and responses

HTTP is a **request/response** protocol. A client (a browser, an app, `curl`) sends a request to a server, and the server sends back exactly one response. Each exchange stands on its own: HTTP is **stateless**, so the server doesn't remember earlier requests unless you give it something to go on, such as a cookie or a token.

A request names a **method** (what to do) and a **target** (which resource):

```http
GET /api/quests?kind=daily HTTP/1.1
Host: localhost:5275
Accept: application/json
```

This asks the server at `localhost:5275` to *get* the `/api/quests` resource, filtered by the query string `kind=daily`, and says the client would like JSON back.

?> In the URL `http://localhost:5275/api/quests?kind=daily`, which part is the query string?
- `localhost:5275`
- `/api/quests`
+ `kind=daily`
- `http`
hint: It comes after a particular character.
why: Everything after the `?` is the query string, a set of `name=value` pairs. `/api/quests` is the path and `localhost:5275` is the host and port.

## Inside a response

The response starts with a **status line** holding a three-digit status code, then headers, a blank line and an optional **body**:

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Content-Length: 46

[{"title":"Warm-up","target":1,"progress":0}]
```

The status code is the first thing to check: `200 OK` means it worked. The body here is JSON, and `Content-Type` tells the client so. A browser's developer tools (the **Network** tab) show every request and response, which is the best way to see this for yourself.

?> Which header tells the client how to read the response body?
- `Accept`
+ `Content-Type`
- `Host`
- `Content-Length`
hint: One header describes what the client wants; another describes what the body actually is.
why: `Content-Type` describes the format of the body that was sent. `Accept` is a request header saying what the client would like.

## Headers

**Headers** are `Name: value` lines that carry metadata about the message. Header names are case-insensitive. Some you'll see constantly:

| Header | Sent in | Purpose |
|---|---|---|
| `Content-Type` | both | Format of the body, e.g. `application/json` |
| `Accept` | request | Formats the client can handle |
| `Authorization` | request | Credentials, e.g. `Bearer <token>` |
| `Location` | response | URL of a newly created resource, or a redirect target |
| `Cache-Control` | both | Caching rules |

The body is for the data itself. Headers say how to treat it.

?> A client sends `Authorization: Bearer abc123`. What is it doing?
- Asking for a JSON response
+ Sending credentials so the server can identify it
- Telling the server the body is a token
- Requesting a redirect
hint: Read the header's name.
why: `Authorization` carries credentials. `Bearer` means "whoever holds this token", the scheme used with JWTs and OAuth access tokens.
