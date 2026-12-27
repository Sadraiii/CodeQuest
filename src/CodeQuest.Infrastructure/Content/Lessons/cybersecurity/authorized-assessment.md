## Permission comes first

The same scan is a job when the owner has agreed to it and an offence when they have not. Working at a company, having an account there or meaning well does not authorize you to test its systems.

Before any testing you need **written permission** from someone who has the authority to give it. It names:

- the systems that may be tested,
- the dates and times,
- the methods that are allowed.

A system that someone else runs, such as a cloud service or a supplier's product, may need that provider's permission too, or follow its published testing rules. Until you have all this, practise only on your own machines and lab VMs.

?> A manager says in the corridor: "Sure, have a go at our intranet." What do you do next?
- Start with gentle tests, since you now have a yes
+ Get it in writing from someone who has authority over the system, with scope, dates and methods, before testing
- Test from home so it does not disturb anyone
hint: Think about what you could show if something broke and someone asked who approved it.
why: A spoken remark sets no boundaries and may come from someone who cannot approve it. Written authorization protects the owner and you.

## Scope and rules of engagement

**Scope** says what is in and what is out. **Rules of engagement** say how the test is run. [NIST](https://csrc.nist.gov/glossary/term/rules_of_engagement) calls them the guidelines and constraints for carrying out security testing.

```text
In scope:      192.168.56.0/24 (lab), https://shop.lab.test
Out of scope:  192.168.56.1 (the host machine)
When:          weekdays 18:00-22:00
Allowed:       scanning, manual testing with two test accounts
Not allowed:   denial of service, social engineering, real customer data
Stop and call: service goes down, real personal data appears, signs of a real attacker
Contacts:      system owner and a technical contact, with phone numbers
```

If you find a path that leads outside the scope, stop at the edge, write it down and ask. A change to the scope is also made in writing.

?> During a test you find a password that would open a server outside the scope. What is right?
- Log in once to prove the impact, then report it
- Delete the file that held it so nobody else can use it
+ Do not use it there; record where you found it and tell your contact
hint: Holding a key and being allowed to use it are different things.
why: Using it would be access without authorization. The exposed password is already a finding, and the owner decides what happens next.

## Rating risk

A report has to say what to fix first. Risk combines how **likely** a problem is to be exploited with how much **damage** it would do to this organisation.

| | Low impact | Medium impact | High impact |
|---|---|---|---|
| **High likelihood** | Medium | High | Critical |
| **Medium likelihood** | Low | Medium | High |
| **Low likelihood** | Low | Low | Medium |

This table is an example. Agree on the one you use before testing, and write the reason next to each rating.

You will also meet [CVSS](https://www.first.org/cvss/v4-0/), a score from 0.0 to 10.0 for how severe a vulnerability is. In version 4.0, 9.0 and up is Critical and 7.0 to 8.9 is High. A severity score alone does not know how much your system matters, so add that yourself.

?> The same flaw exists on a public payment server and on a lab machine with test data. How should the ratings compare?
+ The payment server is usually the higher risk, since both exposure and damage are greater
- They must be identical, since the flaw is identical
- The lab machine is higher, since it is easier to test
hint: Look at both axes of the table for each machine.
why: Risk depends on who can reach the flaw and what is lost if they do.

## Writing the report

The report is what the owner is paying for. Start with a short summary in plain language: what was tested, the worst problems and what to do about them. Then state scope, dates and what you could not test, and give one entry per finding.

```text
Title:     Any logged-in user can read other users' orders
Risk:      High (likely: needs only an account; impact: names and addresses)
Where:     GET /api/orders/{id} on shop.lab.test
Steps:     1. Log in as test user A
           2. Request an order that belongs to test user B
           3. The server returns it with status 200
Evidence:  request and response, personal data blacked out
Fix:       check on the server that the order belongs to the logged-in user
```

Someone else should be able to repeat the steps. Show only as much sensitive data as needed to prove the point, and store and send the report securely. It is a map of the weaknesses.

?> Which sentence belongs in a good finding?
- "The security of the API is very bad"
+ "Logged in as user A, requesting order 1002, which belongs to user B, returned B's address"
- "I hacked the orders"
hint: Which one could a developer reproduce?
why: A finding states what you did and what happened, so the reader can check it and fix it.

## Retesting

A finding is not closed because a developer says it is fixed. Run the original steps again, in an environment and time window you are still authorized for. Then try nearby variants: other methods on the same resource, other endpoints with the same pattern.

Record a status for each finding, such as fixed, partly fixed, not fixed or risk accepted. Accepting a risk is the owner's decision, not the tester's, and it should be written down with a name.

Afterwards, clean up: remove test accounts and files you created, and delete or hand over collected data as agreed.

?> The fix blocks `GET /api/orders/{id}` for other users. What else should the retest check?
- Nothing, the reported request now fails
- Whether the fix made the page load faster
+ Whether updating or deleting another user's order is blocked too
hint: The missing check may have been missing in more than one place.
why: The same mistake often repeats across methods and endpoints. A retest confirms the weakness is gone, not only one request.
