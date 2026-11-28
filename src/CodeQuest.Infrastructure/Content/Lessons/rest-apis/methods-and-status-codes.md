## Methods say what to do

A REST API exposes **resources** at URLs, and the HTTP **method** says what to do with them:

| Method | Meaning | Example |
|---|---|---|
| `GET` | Read | `GET /quests/7` |
| `POST` | Create (or run an action) | `POST /quests` |
| `PUT` | Replace entirely | `PUT /quests/7` |
| `PATCH` | Change part of it | `PATCH /quests/7` |
| `DELETE` | Remove | `DELETE /quests/7` |

Use nouns in the URL (`/quests`) and let the method be the verb. Avoid URLs like `/getQuests` or `/deleteQuest?id=7`.

?> You want to change only a quest's title. Which method fits best?
- `PUT`
+ `PATCH`
- `POST`
- `GET`
hint: One method replaces the whole resource, and another applies a partial change.
why: `PATCH` applies a partial update. `PUT` replaces the whole resource, so you'd have to send every field.

## Safe and idempotent

Two properties tell clients what's safe to do with a request:

- **Safe** methods don't change anything on the server: `GET`, `HEAD`, `OPTIONS`.
- **Idempotent** methods have the same effect whether you send them once or ten times: all the safe ones, plus `PUT` and `DELETE`.

`POST` is neither: sending `POST /quests` twice creates two quests. That's why browsers warn before resending a form, and why retry logic is careful with `POST`. `PATCH` isn't guaranteed to be idempotent either.

?> A network error hides whether your request arrived. Which one is safe to simply send again?
- `POST /orders`
+ `DELETE /orders/42`
- `PATCH /counters/1` with "add 1"
- None of them
hint: Which one ends in the same state no matter how many times it runs?
why: `DELETE` is idempotent. After the first success the order is gone, and repeating it changes nothing more (though the second call may return `404`).

## Status codes

The first digit of a status code gives its class:

| Range | Meaning | Common codes |
|---|---|---|
| `2xx` | Success | `200 OK`, `201 Created`, `204 No Content` |
| `3xx` | Redirection | `301 Moved Permanently`, `304 Not Modified` |
| `4xx` | Client error | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` |
| `5xx` | Server error | `500 Internal Server Error`, `503 Service Unavailable` |

`4xx` means "fix your request", and `5xx` means "our fault, not yours". Despite its name, `401` means you're **not authenticated** (no valid credentials), while `403` means you're authenticated but **not allowed**.

?> A signed-in user tries to delete another user's account and isn't allowed to. Which code fits?
- `401 Unauthorized`
+ `403 Forbidden`
- `404 Not Found`
- `500 Internal Server Error`
hint: The server knows who they are. The problem is what they're trying to do.
why: `403` means the server knows who you are but you lack permission. `401` is for missing or invalid credentials.
