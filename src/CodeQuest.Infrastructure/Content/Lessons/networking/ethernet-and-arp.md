## The local hop

On Ethernet and Wi-Fi, a **MAC address** such as `3c:22:fb:10:9a:01` says which network card a frame is for. It only matters on the local network. An IP address says where the packet is going in the end.

?> Which address changes at every router on the way?
+ The MAC address in the frame
- The destination IP address
- The port number
hint: Each hop is a new local network.
why: A router builds a new frame for the next link. The destination IP stays the same, unless NAT rewrites it.

## How a switch learns

A **switch** remembers which port each MAC address was last seen on, by reading the **source** of every frame. To deliver a frame, it looks up the **destination**. If it does not know it, it **floods** the frame out of every other port.

```python
table = {}
table["aa"] = 1           # aa sent a frame in on port 1
print(table.get("bb"))    # None, so flood
```

?> What does a switch do with a frame for an address it has never seen?
+ Sends it out of every port except the one it came in on
- Drops it
- Sends it to the router only
hint: It cannot know where the target is yet.
why: Flooding reaches the target, and its reply teaches the switch the port.

## ARP

A computer that knows an IP address on its own network but not the MAC address asks everyone: "Who has `192.168.1.1`?" The owner answers with its MAC address. This is **ARP**. The answer is kept for a while in the **ARP cache**.

?> Where is an ARP request sent?
+ To every device on the local network
- To the DNS server
- Across the whole internet
hint: The sender does not know the MAC address yet.
why: ARP requests are broadcast on the local link only.
