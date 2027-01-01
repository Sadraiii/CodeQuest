## Parts will fail

A server can be slow or down. Good systems decide in advance what to do. A **timeout** stops waiting after a limit, so one slow part doesn't freeze everything.

?> Why set a timeout on a call?
+ So a slow service can't make you wait for ever
- To make the service faster
- To hide the error
hint: What happens if no answer ever comes?
why: Waiting without a limit ties up your own resources.

## Retry, carefully

Some failures pass on their own, so a **retry** can help. Wait longer each time (**exponential backoff**) and stop after a few tries. Add a little randomness, so clients don't all retry at once.

```python
delay = 1
for attempt in range(1, 5):
    print(f"attempt {attempt}")
    if attempt < 4:
        print(f"wait {delay}s")
        delay *= 2
```

Only retry what is safe to do twice. Reading is usually safe; "charge the card" is not unless the service recognises a repeat, for example by an **idempotency key**.

?> What makes it safe to retry a payment?
- A longer timeout
+ The service recognises the same key and charges only once
- Retrying faster
hint: The service needs to know it has seen this request.
why: With the key, a repeat returns the first result instead of paying again.

## Circuit breaker

After several failures in a row, a **circuit breaker** "opens": calls fail at once without being sent, which gives the struggling service time to recover. After a pause it lets a trial call through.

?> What does an open circuit breaker do?
+ Rejects calls immediately for a while
- Sends more calls
- Restarts the server
hint: Think of the fuse in your home.
why: It protects both sides while the other one recovers.
