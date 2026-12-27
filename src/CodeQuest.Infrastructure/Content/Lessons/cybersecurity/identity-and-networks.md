## Who are you, and what does the domain say?

Most company networks on Windows use **Active Directory** (AD). A server called a **domain controller** holds the accounts, groups and computers of the **domain**, and answers the question "is this really that user?", usually with the Kerberos protocol. Group Policy pushes settings from there to the machines.

One account then works everywhere it has been given access. That is convenient, and it means that a stolen account travels too. The groups to watch are the powerful ones, above all `Domain Admins`.

Three habits limit the damage:

- Administrators use a separate admin account, and only on machines meant for administration. An admin who signs in to an ordinary PC can leave credentials there for malware to take.
- [Windows LAPS](https://learn.microsoft.com/en-us/windows-server/identity/laps/laps-overview) gives each machine its own rotating local administrator password.
- Membership of powerful groups is short, listed and reviewed.

?> Why should a domain administrator not use that account to read email on a laptop?
- Email programs cannot run under administrator accounts
+ A compromised laptop could then capture an account that controls the whole domain
- The domain controller can only be signed in to once a day
hint: Ask what an attacker on that laptop would gain.
why: Credentials used on a machine can be stolen from it. Keep the most powerful accounts off machines that handle untrusted content.

## Service accounts

Programs need accounts too. In AD, a service account often has a **Service Principal Name** (SPN), and any domain user may ask for a Kerberos ticket to that service. Part of the ticket is encrypted with a key made from the service account's password. An attacker who requests it can try passwords against it offline, with no failed logins to notice. This is called **Kerberoasting**.

The defences are about the password and the rights, as [Microsoft's guidance](https://www.microsoft.com/security/blog/2024/10/11/microsofts-guidance-to-help-mitigate-kerberoasting) describes:

- Use group Managed Service Accounts (gMSA), where Windows creates and rotates a long random password.
- Where that is impossible, use a long random password of at least 14 characters.
- Use AES encryption, not the older RC4.
- Remove SPNs and rights the account does not need.

?> A service account has the password `Summer2024!`, an SPN and membership of Domain Admins. Which change reduces the risk the most?
- Hide the account's name from the user list
- Raise the account lockout threshold
+ Take it out of Domain Admins and replace the password with a long random, managed one
hint: Think about both how easy the password is to guess and what it unlocks.
why: A managed random password makes offline guessing impractical, and removing admin rights limits the harm if the account is taken anyway.

## Segmentation

A flat network lets every machine talk to every other machine. **Segmentation** splits it into zones, for example office PCs, servers, guests and management, with a firewall between them that allows only the traffic you can name.

```text
office PCs  -> web server      TCP 443    allow
office PCs  -> database        TCP 1433   deny
web server  -> database        TCP 1433   allow
guests      -> anything inside            deny
```

End with "deny everything else". Then a break-in on one office PC does not give a direct line to the database.

A segment is only as real as its rules, so test from each side that the blocked connections fail.

?> With the rules above, an office PC is taken over. Can it connect to the database on TCP 1433 directly?
+ No, that path is denied
- Yes, because the web server is allowed to
- Yes, if it uses HTTPS
hint: Find the line that starts where the attacker is and ends where they want to go.
why: The rules are about source and destination. The web server's permission does not pass to the office PC, although the web application itself still needs protection.

## Cloud basics

In the cloud, the provider secures the buildings and hardware. How much more it handles depends on the service, but your data, your accounts and who may access them remain your job. This split is called **shared responsibility**.

The common mistakes are identity mistakes:

- A storage container that anyone on the internet can read.
- A role or key with far more rights than the program uses.
- Long-lived access keys in source code. Prefer the platform's managed identities or roles, which hand out short-lived credentials.
- Admin accounts without multi-factor authentication.

?> Your team stores files with a cloud provider and accidentally makes the storage public. Whose mistake is it under shared responsibility?
- The provider's, since it runs the servers
- Nobody's, since public is a valid setting
+ The customer's, since access settings on the data are yours to control
hint: Separate the machines from the settings you chose.
why: The provider runs the service. Who can read your data is configured by you.

## Logging and detection

Prevention fails sometimes, so you need to see what happened. Collect logs in a central place that an attacker on one machine cannot edit, keep clocks in sync, and decide which events wake someone up. Do not log passwords or tokens.

Some Windows Security event IDs worth knowing:

| ID | Meaning |
|---|---|
| 4624 | An account signed in |
| 4625 | A sign-in failed |
| 4720 | A user account was created |
| 4732 | A member was added to a local security group |
| 4740 | An account was locked out |
| 1102 | The audit log was cleared |

One failed sign-in is normal. One source failing once against many different accounts looks like **password spraying**: trying a few common passwords on everyone, slowly enough to avoid lockout.

?> Which log entry deserves the quickest look?
- One 4625 for a user on a Monday morning
+ A 1102 on a server that nobody planned to work on
- A 4624 for a user at their usual desk
hint: Which event removes your ability to see the others?
why: Clearing the audit log is rare and can be an attempt to hide activity. It should always have a known reason.
