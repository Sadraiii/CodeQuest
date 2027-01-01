## Scaling

To serve more users, **scale up** (a bigger machine) or **scale out** (more copies behind a load balancer). Scaling out also survives the loss of one copy, if the app keeps its data in a shared store and not inside one copy.

?> What is scaling out?
+ Adding more copies of the app
- Buying a bigger machine
- Moving to another language
hint: Out means sideways, up means bigger.
why: A load balancer shares the requests between the copies.

## Seeing what happens

**Logs** record events, **metrics** are numbers over time such as requests per second, and **alerts** tell someone when a number goes wrong. A **health check** lets the platform replace a copy that no longer answers.

?> What does a health check let the platform do?
+ Notice a broken copy and replace it
- Fix bugs in the code
- Lower the price
hint: It is a regular "are you alive?".
why: When the check fails, traffic can be moved away and a new copy started.

## Access and cost

- **Least privilege**: give every person and program only the access it needs.
- Turn on multi-factor sign-in for accounts.
- Set a **budget** with alerts. A forgotten machine keeps billing. A budget alert warns; it does not stop the spending by itself.

?> You set a budget alert and it fires. What happens to your machines?
+ They keep running until someone acts
- They are all deleted
- The bill is refunded
hint: An alert is a message.
why: Azure budgets notify you when a limit is passed. Resources aren't stopped unless you set that up.
