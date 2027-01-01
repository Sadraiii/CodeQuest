## From the bottom up

When "the internet is down", test one step at a time: is there a link, do you have an address, can you reach the gateway, can you reach a server by address, does the name resolve, does the service answer? The first step that fails tells you where to look.

?> You can reach a server by its IP address but not by its name. Where do you look?
+ DNS
- The cable
- The gateway
hint: Only the name fails.
why: The network path works, so the lookup is the problem.

## Ping and traceroute

`ping` sends an ICMP echo request and times the reply. `traceroute` (`tracert` on Windows) sends packets with TTL 1, 2, 3 and so on, so each router along the way reports itself. A `*` means no answer came back for that step.

Some hosts and firewalls ignore these, so no answer does not always mean the host is down.

?> How does traceroute find the routers on the way?
+ By sending packets whose TTL runs out one hop further each time
- By asking DNS for them
- By reading your routing table
hint: A router reports a packet it has to throw away.
why: Each expired TTL draws a "time exceeded" reply from the next router.

## Reading the symptom

**Connection refused** means a machine answered that nothing listens on that port. A **timeout** means no answer at all: a firewall, a wrong address or a broken path. An address starting `169.254.` usually means the device gave itself one because no DHCP server answered.

?> Your laptop has the address `169.254.10.7`. What most likely went wrong?
+ It got no answer from a DHCP server
- The DNS server is slow
- The website is down
hint: This is a link-local address.
why: The device picked its own address when DHCP failed.
