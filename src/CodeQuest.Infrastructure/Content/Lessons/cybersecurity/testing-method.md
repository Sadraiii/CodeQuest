## Permission and scope first

A test starts on paper. Before you send a single packet you need written permission from someone who can give it, naming the systems, the dates and the allowed methods. Working for a company does not give you that. For practice, use only your own machines and lab VMs.

Then follow the same order every time, and write down each command with its time:

1. Reconnaissance: what exists?
2. Scanning: what is listening?
3. Looking closer: how does it behave?
4. Proving: is the weakness real?
5. Reporting: what should be fixed?

Reconnaissance means collecting facts: names, addresses, technologies, login pages, documentation. Some of it is **passive** (reading public DNS records or the organisation's own pages) and some is **active** (contacting the target). On a host-only lab network you can find your machines like this:

```bash
nmap -sn 192.168.56.0/24    # which hosts answer? no port scan
```

?> During a test you find a second server that is not listed in your permission. What do you do?
- Scan it, since it belongs to the same company
- Scan it gently and leave it out of the report
+ Leave it alone and ask the owner of the engagement
- Test it at night when nobody uses it
hint: Compare what you want to do with what you were actually allowed to do.
why: Scope is the list in writing. Anything else needs a new written agreement before you touch it, even if it belongs to the same organisation.

## Scanning with Nmap

Nmap asks a host which ports answer. By default it checks the 1,000 most common TCP ports.

```bash
nmap -sV -p- -oN scan.txt 192.168.56.101
```

`-p-` scans all TCP ports, `-sV` asks each open port what service and version it runs, and `-oN` saves the output to a file.

- **open**: a program is accepting connections.
- **closed**: the host answers, but nothing listens there.
- **filtered**: something such as a firewall blocks the probe, so Nmap can't tell.

A version number is a lead. The banner may be wrong, or the fix may have been applied without changing the number. Scans also create traffic and can upset fragile systems, which is one reason the dates and methods are agreed in advance.

?> Nmap says port 8080 is `filtered`. What does that tell you?
- A web server is running there
- Nothing is listening there
+ Something stops the probes, so the state is unknown
- The port is vulnerable
hint: The word describes what happened to Nmap's probe.
why: No usable answer came back, so Nmap can't say whether a program is listening behind the filter.

## Looking closer by hand

Scanners find known problems. Flaws in your application's own rules are found by using it and changing what it sends.

With **Burp Suite Community Edition** as a proxy, your browser's requests pass through Burp, where you can read them. Send one to **Repeater**, change one thing, send it again and compare the answers:

```text
GET /api/orders/1041 HTTP/1.1
Host: 192.168.56.101
Cookie: session=<your own test user>
```

Try another user's order number (with two test accounts of your own), a negative quantity, a missing field, an admin path as a normal user. **Wireshark** shows the traffic underneath, for example whether a login crosses the network unencrypted. The filter `ip.addr == 192.168.56.101` keeps only your lab target.

The PortSwigger Web Security Academy has free labs that are built for this kind of practice.

?> Why is manual testing needed after an automated scan?
- Scanners can't send HTTP requests
+ A scanner doesn't know the rules of your application, such as who owns which order
- Manual testing is faster
- Burp Community scans everything by itself
hint: Think about what a tool would need to know to call a `200 OK` answer wrong.
why: A response can be perfectly normal HTTP and still give one user another user's data. Only someone who knows the intended rule sees that.

## Metasploit against a lab target

Metasploit is a framework of ready-made modules for checking and exploiting known flaws. Practise on **Metasploitable 2**, a Linux VM that is vulnerable on purpose. Give it and your Kali VM a **host-only** network and nothing else. Never connect it to your home or work network or to the internet.

```text
msfconsole
search vsftpd
use exploit/unix/ftp/vsftpd_234_backdoor
show options
set RHOSTS 192.168.56.101
run
```

`search` finds a module, `use` selects it, `show options` lists what it needs and `run` starts it. Set whatever `show options` marks as required. `RHOSTS` is the target. If it also lists `LHOST`, that is your Kali VM's own address on the host-only network, where the target connects back to.

Read a module's description with `info` before you run it. Running an exploit changes the target and can crash it, so in a real engagement it needs explicit permission. Often a version number and a safe check are enough to report.

?> Which network setup is right for a Metasploitable VM?
- Bridged, so it gets an address from your router
- Port forwarding from the internet, so you can practise from anywhere
+ Host-only, shared with your attacking VM
- The guest network at work
hint: This machine is easy to break into. Who should be able to reach it?
why: A host-only network is reachable from your computer and its VMs, and not from the outside.

## Writing a finding

A flaw that nobody can reproduce rarely gets fixed. Write each finding so that a developer who wasn't there can follow it:

```text
Title:    Any logged-in user can read other users' orders
Where:    GET /api/orders/{id}
Steps:    1. Log in as test user A
          2. Request order 1041, which belongs to test user B
          3. The response is 200 with B's name and address
Impact:   Customer names and addresses can be collected
Severity: High
Fix:      Check on the server that the order belongs to the caller
```

State what you observed, and keep guesses apart from it. Use test accounts, take as little data as you need to prove the point, and mask it in screenshots. After the fix, repeat the same steps to confirm that it works.

?> Which sentence belongs in a finding?
- "The developers clearly don't care about security."
- "The server is probably hacked."
+ "Logged in as user A, a request for order 1041 returned user B's address."
- "Everything about the API is insecure."
hint: Which one could another person check?
why: It says who, what and the result, so it can be reproduced and retested.
