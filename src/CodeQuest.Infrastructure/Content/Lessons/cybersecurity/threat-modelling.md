## What are you protecting?

**Threat modelling** is thinking through how a system could be misused before someone does it. A widely used frame is four questions: what are we working on, what can go wrong, what are we going to do about it, and did we do a good enough job?

For the first one, write down three things:

- **Assets:** what would hurt to lose or have changed. Customer records, money, the ability to take orders.
- **Entry points:** where input gets in. Forms, APIs, file uploads, admin pages, the people who answer the phone.
- **Trust boundaries:** where data moves from less trusted to more trusted.

A small drawing with boxes and arrows is enough:

```text
[browser] --HTTPS-->| [web app] --> [database]
[admin]   --VPN---->|     |
                          +--> [payment provider]
```

The `|` marks a trust boundary. Every arrow that crosses it needs checks on the receiving side.

?> Which of these is an asset?
- The login form
- The firewall
+ The list of customers and their orders
- The HTTPS port
hint: An asset is the thing someone would want to steal, change or destroy, not the way in.
why: The customer data is what you protect. The form and the port are entry points, and the firewall is a protection.

## What can go wrong?

**STRIDE** is a checklist of six kinds of threat. Walk each arrow and box in your drawing past it:

| Threat | Question |
|---|---|
| Spoofing | Can someone pretend to be another user or system? |
| Tampering | Can data be changed that should not be? |
| Repudiation | Can someone deny an action because nothing recorded it? |
| Information disclosure | Can someone read what they should not? |
| Denial of service | Can someone stop others from using it? |
| Elevation of privilege | Can someone gain rights they were not given? |

Write each threat as a sentence with an actor, an action and a result: "A logged-in customer changes the order number in the address and reads another customer's invoice."

?> A shop keeps no record of who changed a product's price. Which STRIDE category does that mainly open up?
- Spoofing
+ Repudiation
- Denial of service
- Elevation of privilege
hint: Think about the conversation after the wrong price is discovered.
why: Without a record, whoever made the change can deny it, and nobody can show otherwise.

## Decide what to do first

You will find more threats than you can fix at once. Give each a rough **likelihood** and **impact**, say 1 to 3, and start with the highest product.

For each threat, choose one of four responses:

- **Mitigate:** add a control, such as an ownership check.
- **Eliminate:** remove the feature that causes it.
- **Transfer:** let someone better placed carry it, such as a payment provider handling card numbers.
- **Accept:** write down who decided to live with it, and why.

Then check your work: is there a test showing that each mitigation holds? Update the model when the system changes.

?> A product team stores card numbers only to show the last four digits. Which response removes the most risk?
- Accept it, since the database has a password
- Add a warning to the privacy page
+ Stop storing full card numbers
- Log every read of the table
hint: Data you never hold cannot leak from you.
why: Removing the full numbers eliminates the threat. Logging only records it after the fact.

## Build an isolated lab

To practise attacks you need targets that are yours and that nothing else can reach.

1. Install **VirtualBox** on your computer.
2. Add a **Kali Linux** VM, the attacking machine. Kali publishes ready-made VirtualBox images.
3. Add a deliberately vulnerable target, such as **Metasploitable 2**.
4. Put the target on a **Host-only** or **Internal** network, and nothing else.

| VirtualBox adapter mode | The VM can reach |
|---|---|
| NAT | The internet, through your computer |
| Bridged | Your real network, as another machine on it |
| Host-only | Your computer and other VMs on that host-only network |
| Internal | Only VMs on the same internal network |

A vulnerable target must never be on **Bridged**: anyone on your home or work network could break into it. Leave NAT off it too. Kali may have a second adapter with NAT for updates. **Internal** is the strictest choice, but it needs addresses set up by hand or your own DHCP server.

Before you attack anything, check from the target that it cannot reach the internet, and take a **snapshot** of each VM so you can roll back.

A home lab is yours. A company network is not, even the one you work on: testing it needs written permission that names the systems, dates and methods.

?> Your target VM has one Host-only adapter. Which of these can reach it?
- Any laptop on the same Wi-Fi
+ Your computer and the other VMs on that host-only network
- Anyone on the internet who knows its address
- Nothing at all, not even Kali
hint: Read the host-only row of the table.
why: Host-only connects the host and the VMs attached to it, with no path to the outside network.
