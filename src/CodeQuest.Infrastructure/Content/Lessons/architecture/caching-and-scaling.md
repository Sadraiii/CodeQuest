## Up or out

**Scaling up** means a bigger machine. **Scaling out** means more machines sharing the work. Scaling out works best when servers are **stateless**: any of them can answer any request, because sessions live somewhere shared.

?> Why are stateless servers easy to scale out?
+ Any server can handle any request
- They use no memory
- They never fail
hint: What if the next request lands on another machine?
why: Nothing a user needs is stuck on one particular server.

## Cache-aside

A **cache** keeps copies of answers close by. With **cache-aside**, the program looks in the cache; on a miss it reads the database and stores the result.

```python
db = {"ada": 12}
cache = {}

def get(name):
    if name not in cache:
        cache[name] = db[name]      # miss: read and keep
    return cache[name]

print(get("ada"))   # 12, from the database
print(get("ada"))   # 12, from the cache
```

?> When is the database read in `get`?
- Every call
+ Only when the name is not in the cache
- Never
look: 5
hint: What does the `if` check?
why: A hit returns the stored copy.

## Stale data

If the database changes, the cache still holds the old value. Delete the entry when you write, or let entries expire after a **time to live** (TTL).

?> You update a player's score in the database. What keeps the cache honest?
+ Removing that player's cache entry
- Doing nothing
- Adding a second cache
hint: The next read should miss.
why: The next read fetches the new value.
