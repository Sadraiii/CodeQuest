## Fire bytes

En **IPv4-adresse** er 32 bit. Vi skriver den som fire tal fra 0 til 255, ét for hver gruppe på 8 bit (en **oktet**): `192.168.1.20`.

```python
print(format(192, "08b"))   # 11000000
print(format(20, "08b"))    # 00010100
print(int("11000000", 2))   # 192
```

?> Hvad er det største tal, én oktet kan rumme?
- 128
+ 255
- 256
- 999
hint: Det er 8 bit, alle sat til 1.
why: 8 bit giver 256 værdier, 0 til 255.

## Ét stort tal

De fire oktetter er i virkeligheden ét tal. **Skub** hver af dem på plads med `<<`, og saml dem med `|`.

```python
n = (10 << 24) | (0 << 16) | (1 << 8) | 5
print(n)   # 167772421
```

?> Hvorfor skubbes den første oktet 24 bit?
+ Der kommer tre andre oktetter på 8 bit efter den
- En adresse har 24 bit
- At skubbe 24 ganger med 24
hint: Tæl bittene til højre for den.
why: Den første oktet er den højeste med 3 × 8 = 24 bit under sig.

## Og tilbage igen

For at få en oktet tilbage skubber du den ned og beholder de laveste 8 bit med `& 255`.

```python
n = 167772421
print((n >> 24) & 255)   # 10
print(n & 255)           # 5
```

?> Hvad beholder `x & 255`?
+ De laveste 8 bit
- De højeste 8 bit
- Intet over 24 bit
hint: 255 er `11111111`.
why: AND med otte ettaller beholder præcis de sidste otte bit.
