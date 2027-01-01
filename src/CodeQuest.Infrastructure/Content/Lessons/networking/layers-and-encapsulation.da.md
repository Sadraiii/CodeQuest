## Breve inde i breve

Et netværk deler arbejdet op i **lag**. Hvert lag har ét job og stoler på, at laget under det bærer dataene. Internetmodellen tegnes ofte med fire: **applikation** (HTTP, DNS), **transport** (TCP, UDP), **internet** (IP) og **link** (Ethernet, Wi-Fi).

?> Hvilket lag hører IP-adresser til?
- Applikation
- Transport
+ Internet
- Link
hint: Det flytter pakker mellem netværk.
why: IP er internetlaget. Det får pakker fra ét netværk til et andet.

## Pak det ind

På vej ud sætter hvert lag sin egen **header** foran det, det fik fra laget over. Det hedder **indkapsling**. TCP's stykke kaldes et **segment**, IP's en **pakke** og Ethernets en **frame**.

```python
message = "GET /"
segment = "TCP|" + message
packet = "IP|" + segment
frame = "ETH|" + packet
print(frame)   # ETH|IP|TCP|GET /
```

?> Hvilken header ender yderst, når man sender?
- TCP-headeren
+ Ethernet-headeren
- HTTP-headeren
hint: Det sidste lag, der sætter en på.
why: Linklaget pakker sidst, så dets header kommer først ud på kablet.

## Pak det ud

Modtageren gør det omvendte. Hvert lag læser sin egen header, piller den af og sender resten opad. En router behøver kun at kigge så langt som IP-headeren for at afgøre, hvor pakken skal hen.

```python
frame = "ETH|IP|TCP|GET /"
layers = frame.split("|")
print(layers[-1])   # GET /
```

?> Hvad gør et lag med dataene inden i dets header?
+ Sender dem opad uden at skulle forstå dem
- Skriver dem om i sit eget format
- Smider dem væk
hint: Hvert lag har ét job.
why: Et lag behandler det, det bærer, som almindelig last.
