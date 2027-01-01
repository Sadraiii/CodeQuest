## Say what happened

An **event** is a message that something already happened: `LessonCompleted`. The sender doesn't say what should happen next. Interested parts **subscribe** and react.

?> Which is a good event name?
- `SendEmailNow`
+ `LessonCompleted`
- `DoStuff`
hint: An event reports the past.
why: It states a fact; receivers decide what to do about it.

## A tiny event bus

```python
handlers = {}

def subscribe(event, handler):
    handlers.setdefault(event, []).append(handler)

def publish(event, data):
    for handler in handlers.get(event, []):
        handler(data)

subscribe("lesson_completed", lambda name: print(f"{name}: +10 XP"))
subscribe("lesson_completed", lambda name: print(f"{name}: check badges"))
publish("lesson_completed", "Ada")
```

A third reaction means one more `subscribe`. The code that publishes does not change.

?> What does `publish` need to know about the subscribers?
+ Nothing except that they can be called
- Their names
- What each one does
look: 7
hint: It just loops over whatever was registered.
why: The publisher and subscribers are decoupled.

## The price

The flow is harder to follow: reading `publish` doesn't show what happens next. Between services, a message may also arrive **more than once**, so handlers should cope with repeats.

?> A message queue delivers the same payment event twice. What should the handler do?
- Charge twice
+ Notice it was handled and ignore the repeat
- Crash
hint: The event has an id.
why: A handler that is safe to repeat is called idempotent.
