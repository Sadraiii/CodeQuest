## Renting computers

**Cloud** computing means renting computing, storage and services from a provider such as Azure, AWS or Google Cloud, and paying for what you use.

- **IaaS**: virtual machines and networks. You look after the operating system and everything above it.
- **PaaS**: you bring code, the platform runs it and keeps the operating system updated.
- **SaaS**: finished software you just use, such as web email.

**Serverless** is a way of running code where the provider starts and scales it for you. There are still servers; you don't manage them.

?> On which model do you patch the operating system yourself?
+ IaaS
- PaaS
- SaaS
hint: It is the one that hands you a whole machine.
why: With a virtual machine, the provider runs the hardware and you run the rest.

## Shared responsibility

The provider secures the buildings and hardware. Your share depends on the model, but your **data**, your **accounts** and who has **access** are always yours to protect.

?> Which is your responsibility even with SaaS?
- Replacing broken disks
+ Who can sign in and what they can see
- Guarding the data centre
hint: Think about your users.
why: The provider can't know who should have access to your data.

## Regions and zones

A **region** is a geographic area with data centres. Many regions have several **availability zones**, separate locations with their own power and cooling. Running in more than one zone keeps an app up if one fails.

A region near your users means shorter delays, and it can matter for where data may legally be stored.

?> What protects an app against one data centre losing power?
+ Running it in more than one availability zone
- A longer password
- A larger virtual machine in one zone
hint: Don't put everything in one place.
why: Another zone has its own power, so a copy there keeps serving.
