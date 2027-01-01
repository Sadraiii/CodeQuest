## Skråstregen

`192.168.1.20/24` betyder, at de første **24 bit** navngiver netværket, og de sidste 8 navngiver en vært på det. Det er **CIDR**-notation. Den samme maske skrevet som en adresse er `255.255.255.0`.

?> Hvor mange bit er der til værter i et `/20`?
+ 12
- 20
- 4
hint: En adresse har 32 bit.
why: 32 − 20 = 12 værtsbit.

## Maskering

**Masken** har ettaller ved netværksbittene og nuller ved værtsbittene. AND adressen med masken, så får du **netværksadressen**.

```python
prefix = 24
mask = (0xFFFFFFFF << (32 - prefix)) & 0xFFFFFFFF
address = (192 << 24) | (168 << 16) | (1 << 8) | 20
network = address & mask
print(network & 255)   # 0
```

?> Gør koden færdig, der finder netværksdelen af en adresse.
```fill
mask = (0xFFFFFFFF «<<» (32 - prefix)) & 0xFFFFFFFF
network = address «&» «mask»
```
decoy: >>
decoy: |
decoy: prefix
hint: Masken har et-taller over netværksbittene og nuller over værtsbittene.
why: Et skift til venstre efterlader nuller i værtsbittene, og `&` med masken beholder kun netværksbittene.

## Blokkens to ender

Sætter du alle værtsbit til 1, får du **broadcastadressen**, som når alle på subnettet. I et almindeligt IPv4-subnet gives ingen af enderne til en vært, så et `/24` har 254 adresser, der kan bruges.

Standardbiblioteket kan tjekke dit arbejde:

```python
import ipaddress

net = ipaddress.ip_network("192.168.1.0/24")
print(net.broadcast_address)   # 192.168.1.255
print(net.num_addresses)       # 256
print(ipaddress.ip_address("192.168.1.20") in net)   # True
```

?> Hvor mange adresser kan værter bruge i et `/29`?
- 8
+ 6
- 29
hint: 3 værtsbit minus de to ender.
why: 2³ = 8 adresser, og netværks- og broadcastadressen er taget.
