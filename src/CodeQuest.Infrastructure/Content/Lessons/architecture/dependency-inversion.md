## Depend on what you need, not on who does it

The **dependency inversion principle** says high-level rules should not depend on low-level details; both depend on an **abstraction**. A reminder service needs "something that can send a message", not "the Gmail library".

?> What should the reminder rules depend on?
- A particular email company's library
+ A small contract such as "has a `send` method"
- The database driver
hint: Rules should survive a change of email provider.
why: Anything that fulfils the contract can be used, so the rules never change for a new provider.

## Hand it in

Passing a collaborator in from outside is called **dependency injection**. In Python any object with the right method will do (duck typing); C# declares an `interface`.

```python
class ConsoleSender:
    def send(self, text):
        print(text)

class Reminder:
    def __init__(self, sender):
        self.sender = sender

    def remind(self, name):
        self.sender.send(f"{name}, your streak is waiting")

Reminder(ConsoleSender()).remind("Ada")
```

?> Finish `Reminder` so that any sender can be handed to it.
```fill
class Reminder:
    def __init__(self, «sender»):
        self.sender = «sender»

    def remind(self, name):
        «self.sender».send(f"{name}, your streak is waiting")
```
decoy: ConsoleSender()
decoy: print
decoy: Reminder
hint: The class should never create the sender itself.
why: The sender comes in through `__init__` and is used through `self.sender`, so a test can pass a fake.

## One place that wires it up

Somewhere, usually near the start of the program, is the **composition root**: the place that creates the real objects and connects them. Only it knows which sender is used.

?> Where should `GmailSender()` be created?
- Inside `Reminder.remind`
+ Where the program is set up
- In every function that might need it
hint: Which place should know about the choice?
why: One place to change the provider, and the rules stay unaware.
