## Ready before it happens

An **incident** is something that harms, or is about to harm, your systems or data. NIST SP 800-61 treats response as part of everyday risk management: prepare, detect, respond, recover, and learn.

Preparing means knowing who decides, how to reach them, where the logs are and that a backup can really be restored.

?> When should you first try restoring a backup?
- During the incident
+ Before you need it, as a test
- After the report is written
hint: What if the backup turns out to be empty?
why: A backup you have never restored is a guess.

## Build a timeline

Start with facts and times, from more than one log if you can. Use one time zone, usually UTC.

```text
09:02 login_failed anna 203.0.113.7
09:03 login_ok     anna 203.0.113.7
09:05 export       anna 203.0.113.7
```

?> Why write all times in UTC?
+ So events from different machines can be put in the right order
- UTC logs cannot be changed
- It makes the files smaller
hint: Two servers in two countries.
why: Mixed local times make a later event look earlier.

## Contain, keep evidence, recover

**Containment** stops the damage from growing: disable the account, end its sessions, cut the machine off the network. Keep the logs and, when you can, a copy of the machine before you rebuild it. Then remove the cause, restore and watch closely.

?> An intruder is using an account. Put the response in order.
```order
Contain: block the account and end its sessions
Keep evidence: save logs and copies of what was touched
Remove the way in
Recover and watch closely
```
hint: First stop the harm, and don't destroy what explains it.
why: Containing stops the damage, evidence is saved before cleaning up, the hole is closed, and only then is it safe to restore.

## Learn without blame

Afterwards, write what happened, what helped and what slowed you down, and give each fix an owner. Ask how the system allowed it, not who to blame. People who fear blame report late. Some incidents must also be reported to authorities or to the people affected, so know your rules.

?> Which review finding leads to a better system?
- "Anna should be more careful"
+ "One password was enough to export all data, so we add a second factor"
- "Nothing could have been done"
hint: Which one names a change?
why: A fix to the system protects every user, including the next careless one.
