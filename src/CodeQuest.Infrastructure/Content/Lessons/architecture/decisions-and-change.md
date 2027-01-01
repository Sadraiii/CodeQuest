## Write the decision down

An **architecture decision record** (ADR), described by Michael Nygard, is a short note: the context, the decision, its status and its consequences. Later readers learn **why**, not only what.

```text
Title: Use SQLite for local storage
Status: Accepted
Context: One learner, one computer, no server.
Decision: Store data in a SQLite file.
Consequences: Easy to back up. Not for many writers at once.
```

?> What does an ADR mainly preserve?
+ The reasons and trade-offs behind a choice
- The full source code
- Who was late to the meeting
hint: Code shows what was done; what is missing?
why: Without the reasons, people cannot tell whether the choice still holds.

## Change in small steps

The **strangler fig** pattern (Martin Fowler) replaces an old system gradually: new features, then old ones, move to the new code while a router sends each request to the right side.

?> What is the advantage over a single big rewrite?
+ The system keeps working, and each step can be checked
- No testing is needed
- It is always cheaper
hint: What if the rewrite goes wrong after a year?
why: Small moves give early feedback and can be undone.

## Tests as a safety net

To change structure without changing behaviour (**refactoring**), first have tests that describe what the system does now. Rules can also be checked automatically, such as "the domain never imports the database".

?> You are about to refactor tangled code with no tests. What first?
- Rewrite everything
+ Write tests that capture its current behaviour
- Delete the oldest files
hint: How will you know nothing changed?
why: Tests show that behaviour stayed the same.
