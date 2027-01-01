## Borrowing bits

To split a network, move some host bits to the network side. Each borrowed bit **doubles** the number of subnets and **halves** their size. A `/24` split in four gives four `/26` blocks.

```python
import ipaddress

net = ipaddress.ip_network("192.168.1.0/24")
for part in net.subnets(new_prefix=26):
    print(part)
```

?> How many `/27` subnets fit in a `/24`?
+ 8
- 3
- 27
hint: You borrow 27 − 24 bits.
why: 3 borrowed bits give 2³ = 8 subnets.

## Sizing to fit

A block of 2ⁿ addresses has 2ⁿ − 2 usable ones. For 50 hosts you need at least 52 addresses, so take 64: a `/26`.

```python
hosts = 50
bits = 0
while 2 ** bits < hosts + 2:
    bits += 1
print(32 - bits)   # 26
```

?> Which prefix is the smallest block for 30 hosts?
+ /27
- /28
- /26
hint: You need 32 addresses.
why: A /27 has 32 addresses, 30 of them usable.

## Biggest first

A block must start on a multiple of its own size. If you hand out the **largest** blocks first, every later block starts in the right place and nothing is wasted in between. This is often called **VLSM**, variable-length subnet masking.

?> Can a `/26` block start at `192.168.1.32`?
- Yes, anywhere is fine
+ No, it must start at a multiple of 64
- Only on a router
hint: A /26 holds 64 addresses.
why: A block's first address has all its host bits at 0.
