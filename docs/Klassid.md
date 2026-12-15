# E-poe modelleerimine

Georg Volov, KTA-25

## Sisend

Soovime luua e-poe oma toodete müügiks. E-pood koosneb toodete kategooriatest (üks tase), toodetest ja tellimustest. Toodete kategooriate jaoks on piisav kui on kategooria nimetus. Toote kohta soovime hoida nimetust, kirjeldust, toote fotot ja hinda. Tellimus koosneb alati toodetest. Tellimusega koos salvestame ka toodete hetkehinnad, sest hinnad võivad muutuda (sooduskampaaniad jne).

Lihtsuse huvides algul arveid ja makseid süsteemis eraldi ei hoia, sest tellimuse eest peab klient maksma koheselt. Tellimuse viime makstud staatusesse kui klient on makse teinud ja seejärel võib ladu talle kauba välja saata ning määrata tellimuse tarnitud staatusesse.

## Klassid

![Klassiskeem](klassiskeem.png)

diagrams.net fail: [klassiskeem.drawio](klassiskeem.drawio)

## Omadused

| Omadus | Tüüp | Pikkus | Kohustuslik | Unikaalne |
|---|---|---|---|---|
| **Category** | | | | |
| Id | int | | + | + |
| Name | string | 100 | + | + |
| **Product** | | | | |
| Id | int | | + | + |
| Name | string | 200 | + | |
| Description | string | 2000 | | |
| Price | decimal | | + | |
| CategoryId | int | | + | |
| **Order** | | | | |
| Id | int | | + | + |
| OrderDate | DateTime | | + | |
| CustomerName | string | 100 | + | |
| CustomerEmail | string | 100 | + | |
| ShippingAddress | string | 300 | + | |
| Status | OrderStatus | | + | |
| UserId | int | | | |
| **OrderItem** | | | | |
| Id | int | | + | + |
| OrderId | int | | + | |
| ProductId | int | | + | |
| Quantity | int | | + | |
| UnitPrice | decimal | | + | |
| **User** | | | | |
| Id | int | | + | + |
| UserName | string | 25 | + | + |
| PasswordHash | string | 100 | + | |
| IsAdmin | bool | | + | |

OrderStatus väärtused: New (uus), Paid (makstud), Shipped (tarnitud).

Arvutatavad väärtused (andmebaasis ei hoita):

- OrderItem.GetLineTotal() = Quantity × UnitPrice
- Order.GetTotal() = kõigi ridade GetLineTotal() summa

## Reeglid

- Kategooria nimi peab olema unikaalne
- Kategooriat, millel on tooteid, ei saa kustutada
- Toote hind peab olema suurem kui 0, kuni 2 komakohta
- Toode peab kuuluma olemasolevasse kategooriasse
- Toodet, mis on mõnes tellimuses, ei saa kustutada
- Toote fotod hoitakse failidena kaustas photos/{toote id}; lubatud on .jpg, .jpeg, .png, .webp kuni 5 MB
- Tellimuse rea UnitPrice võetakse toote hetkehinnast rea lisamisel; hilisem toote hinna muutus ei muuda vanu tellimusi
- Kogus peab olema vahemikus 1–1000
- Sama toode on ühes tellimuses ainult ühel real
- Tellimus koosneb alati toodetest: viimast rida ei saa kustutada (kustuta siis kogu tellimus)
- Uus tellimus on alati staatuses New, tellimuse kuupäev pannakse loomisel automaatselt
- Staatus muutub ainult edasi ja ühe sammu kaupa: New → Paid → Shipped
- Tellimust ilma toodeteta ei saa märkida makstuks
- Tellimuse ridu saab muuta ja tellimust kustutada ainult staatuses New
- Kliendi e-post peab olema korrektne e-posti aadress

### Kasutajad ja avalik API (lisatud 28.11 tunni järel)

- Kasutajanimi on unikaalne, 3–25 märki (tähed, numbrid, punkt, kriips, alakriips); parool vähemalt 8 märki
- Parooli ei salvestata, andmebaasis on ainult PBKDF2 räsi koos soolaga
- Sisselogimine annab JWT tokeni; admini tokenis on roll `Admin`
- Admini API (kategooriad, tooted, tellimused, read, kasutajad) on ainult admini rolliga kasutajale
- Avaliku registreerimisega ei saa admini õigusi; vähemalt üks admin peab alati alles jääma ja admin ei saa iseennast kustutada
- Tellimus võib kuuluda kasutajale (UserId). Kasutaja kustutamisel jäävad tema tellimused alles ilma kasutajata
- Kasutaja ostukorv on tema kõige uuem tellimus staatusega New
- Kui lisad korvi toote, mis on seal juba olemas, siis suureneb kogus (uut rida ei teki); ühe toote kogus kokku kuni 1000
- Kogus 0 eemaldab toote korvist
- Tühja korvi ei saa vormistada; vormistamisel on nimi, korrektne e-post ja aadress kohustuslikud ning tellimus läheb staatusesse Paid (makse on simuleeritud)
- Kasutaja näeb ja muudab ainult oma ostukorvi, oma tellimusi ja oma profiili; teise kasutaja tellimus annab vastuseks 404
- Tellimuste ajaloos on ainult vormistatud tellimused (Paid, Shipped), ostukorv mitte

### Loendite filtrid (lisatud 12.12 tunni järel)

Kõik loendipäringud võtavad filtrid query stringist, nt `GET /api/Orders/List/1/10?status=Shipped&minTotal=100`. Filtrid kehtivad koos (AND).

| Loend | Kindel väärtus | Otsing teksti osa järgi | Vahemik | Erijuht |
|---|---|---|---|---|
| Kategooriad | | `name` | `minProductCount`, `maxProductCount` | `isEmpty` (pole ühtegi toodet) |
| Tooted | `categoryId` | `name` | `minPrice`, `maxPrice` | `isOrdered` (toodet on tellitud) |
| Tellimused | `status`, `userId` | `customer` (nimi või e-post) | `dateFrom`, `dateTo`, `minTotal`, `maxTotal` | `isEmpty` (ridadeta), `hasUser` (admini loodud on ilma kasutajata) |
| Tellimuse read | `orderId`, `productId` | `productName` | `minQuantity`, `maxQuantity`, `minUnitPrice`, `maxUnitPrice` | |
| Kasutajad | `isAdmin` | `userName` | `minOrderCount`, `maxOrderCount` | `hasOrders` |
| Pood (avalik) | `categoryId` | `search` (nimi või kirjeldus) | `minPrice`, `maxPrice` | |
| Minu tellimused (avalik) | `status` | | `dateFrom`, `dateTo` | |

Reeglid:
- `dateTo` on kaasa arvatud: `dateTo=2026-12-31` annab ka 31.12 tehtud tellimused
- Negatiivne hind, kogus või arv annab valideerimisvea (400)
- Kui filtrite järgi ei saa ükski rida sobida, tagastab handler kohe tühja `PagedResult`-i ilma andmebaasi päringuta. Sellised juhud: vahemiku algus on suurem kui lõpp; `isEmpty=true` koos `minProductCount` või `minTotal` > 0; `isEmpty=false` koos `maxProductCount=0`; `hasOrders=false` koos `minOrderCount` > 0; `hasOrders=true` koos `maxOrderCount=0`; `userId` koos `hasUser=false`; minu tellimustes `status=New` (ostukorv ei ole ajaloos)
