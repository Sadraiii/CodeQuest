## The slash

`192.168.1.20/24` means the first **24 bits** name the network and the other 8 name a host inside it. This is **CIDR** notation. The same mask written as an address is `255.255.255.0`.

?> How many bits are left for hosts in a `/20`?
+ 12
- 20
- 4
hint: An address has 32 bits.
why: 32 − 20 = 12 host bits.

## Masking

The **mask** has ones for the network bits and zeros for the host bits. AND the address with the mask to get the **network address**.

```python
prefix = 24
mask = (0xFFFFFFFF << (32 - prefix)) & 0xFFFFFFFF
address = (192 << 24) | (168 << 16) | (1 << 8) | 20
network = address & mask
print(network & 255)   # 0
```

?> Finish the code that finds the network part of an address.
```fill
mask = (0xFFFFFFFF «<<» (32 - prefix)) & 0xFFFFFFFF
network = address «&» «mask»
```
decoy: >>
decoy: |
decoy: prefix
hint: The mask has ones over the network bits and zeros over the host bits.
why: Shifting left leaves zeros in the host bits, and `&` with the mask keeps only the network bits.

## Ends of the block

With all host bits set to 1 you get the **broadcast address**, which reaches everyone on the subnet. In an ordinary IPv4 subnet, neither end is given to a host, so a `/24` has 254 usable addresses.

The standard library can check your work:

```python
import ipaddress

net = ipaddress.ip_network("192.168.1.0/24")
print(net.broadcast_address)   # 192.168.1.255
print(net.num_addresses)       # 256
print(ipaddress.ip_address("192.168.1.20") in net)   # True
```

?> How many addresses can hosts use in a `/29`?
- 8
+ 6
- 29
hint: 3 host bits, minus the two ends.
why: 2³ = 8 addresses, and the network and broadcast addresses are taken.
