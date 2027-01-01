## Four bytes

An **IPv4 address** is 32 bits. We write it as four numbers from 0 to 255, one for each group of 8 bits (an **octet**): `192.168.1.20`.

```python
print(format(192, "08b"))   # 11000000
print(format(20, "08b"))    # 00010100
print(int("11000000", 2))   # 192
```

?> What is the largest number one octet can hold?
- 128
+ 255
- 256
- 999
hint: It is 8 bits, all set to 1.
why: 8 bits give 256 values, 0 to 255.

## One big number

The four octets are really one number. **Shift** each one into place with `<<` and combine them with `|`.

```python
n = (10 << 24) | (0 << 16) | (1 << 8) | 5
print(n)   # 167772421
```

?> Why shift the first octet by 24 bits?
+ Three other octets of 8 bits come after it
- An address has 24 bits
- Shifting by 24 multiplies by 24
hint: Count the bits to its right.
why: The first octet is the highest, with 3 × 8 = 24 bits below it.

## And back again

To get an octet back, shift it down and keep the lowest 8 bits with `& 255`.

```python
n = 167772421
print((n >> 24) & 255)   # 10
print(n & 255)           # 5
```

?> What does `x & 255` keep?
+ The lowest 8 bits
- The highest 8 bits
- Nothing above 24 bits
hint: 255 is `11111111`.
why: AND with eight ones keeps exactly the last eight bits.
