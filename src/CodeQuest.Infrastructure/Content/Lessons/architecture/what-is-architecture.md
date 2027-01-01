## The decisions that are hard to change

**Software architecture** is the set of decisions about a system's parts and how they connect that are expensive to change later. Renaming a variable takes a minute. Moving your data to another database, or splitting one program into five services, can take months.

?> Which choice is the most architectural?
- The name of a local variable
+ Which database the whole system stores its data in
- The colour of a button
hint: Ask which one would hurt most to change next year.
why: Code all over the system depends on the database, so changing it is costly.

## Qualities, not just features

Two programs can have the same features and very different **quality attributes**: how fast they are, how easy to change, how secure, how they cope when something breaks. Architecture is mostly about these.

```text
Feature:  "A learner can see their XP."
Quality:  "The page appears in under one second with 10,000 learners."
```

?> Which of these is a quality attribute?
- The app has a login button
+ The app keeps working when the email server is down
- The app can export a certificate
hint: It describes how well the system behaves, not what it can do.
why: Coping with a failing part is reliability. The others are features.

## Every choice is a trade-off

There is no best architecture. A cache makes reads faster but can show old data. More parts can be scaled on their own but are harder to run. Write down what you gain **and** what you give up.

?> A team adds a cache. What is the likely price?
+ Readers may sometimes see old data
- The database stops working
- The code can no longer be tested
hint: The cache holds a copy.
why: A copy can fall behind the original until it expires or is cleared.
