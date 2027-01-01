## One program or many

A **monolith** is deployed as one unit. **Microservices** are small services deployed separately, each with its own data, talking over the network. A **modular monolith** is one unit with strict borders inside.

?> What is a modular monolith?
+ One deployable program split into clearly separated modules
- Many services on one server
- A program without any functions
hint: One unit outside, borders inside.
why: You get clear boundaries without the network between them.

## The network is not a function call

A call between services can be slow, fail, or succeed without you hearing about it. The famous **fallacies of distributed computing** start with "the network is reliable" and "latency is zero".

?> What can happen to a call over the network that a normal function call doesn't suffer?
- It can return a number
+ It can time out, so you don't know if it happened
- It can have parameters
hint: Think of a lost reply.
why: The work may have been done even though the answer never came back.

## Boundaries first

A **bounded context** (from domain-driven design) is a part of the system where words have one meaning: "order" means one thing to the shop and another to the warehouse. Good boundaries make a monolith clean, and make splitting possible later.

Many teams start with one program and split only when a part truly needs to scale or be released on its own.

?> A new team of three builds a new product. What is a sensible start?
+ A modular monolith
- Twenty microservices
- No structure at all
hint: Start simple, keep borders.
why: It is quick to build and run, and the borders leave the option to split.
