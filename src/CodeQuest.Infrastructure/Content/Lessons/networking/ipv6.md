## 128 bits

IPv4 has about 4.3 billion addresses, and they ran out. **IPv6** uses **128 bits**, written as eight groups of four hexadecimal digits:

`2001:0db8:0000:0000:0000:ff00:0042:8329`

The `2001:db8::/32` block is reserved for examples like this one.

?> How many bits are in one group of an IPv6 address?
+ 16
- 8
- 32
hint: 128 bits in 8 groups.
why: Each group is 4 hex digits, and each digit is 4 bits.

## Writing it shorter

Two rules make addresses shorter. Drop the **leading zeros** in each group. Then replace one run of all-zero groups with `::`. Only one `::` is allowed, or nobody could tell how many zeros each one stands for. The recommended form picks the longest run, the first one if two are equally long, and never shortens a single zero group.

```python
import ipaddress

full = "2001:0db8:0000:0000:0000:ff00:0042:8329"
print(ipaddress.ip_address(full))   # 2001:db8::ff00:42:8329
```

?> How is `fe80:0000:0000:0000:0000:0000:0000:0001` written short?
+ fe80::1
- fe80:0:1
- fe8::1
hint: All the zero groups in the middle become `::`.
why: Six zero groups collapse to `::`, and `0001` becomes `1`.

## Kinds of address

`::1` is your own computer. Addresses starting `fe80:` are **link-local** and only work on the local network. Addresses starting `2` or `3` are, today, the **global** ones. IPv6 has no broadcast; it uses **multicast** (`ff00::/8`) instead.

?> Which address means "this computer" in IPv6?
+ ::1
- 127.0.0.1
- fe80::
hint: It is all zeros but the last bit.
why: `::1` is the IPv6 loopback address.
