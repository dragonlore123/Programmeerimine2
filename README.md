# Programmeerimine2

Georg Volov, KTA-25

KooliProjekt, teema: **E-Pood**

- Klasside dokumentatsioon: [docs/Klassid.md](docs/Klassid.md)
- Klassiskeem: [docs/klassiskeem.png](docs/klassiskeem.png) ([diagrams.net fail](docs/klassiskeem.drawio))

## Struktuur

- `KooliProjekt.Application` – andmeklassid (`Data`), DTO-d, CQRS päringud ja käsud (`Features`), validaatorid, failid
- `KooliProjekt.WebAPI` – Web API kontrollerid ja Swagger

## Käivitamine

1. Ava `KooliProjekt.sln`, start-up projekt on `KooliProjekt.WebAPI`
2. Andmebaasi nimi on `appsettings.json` failis (`aspnet-KooliProjekt-GeorgVolov`)
3. Käivita – andmebaas luuakse migratsioonidest automaatselt ja täidetakse algandmetega (Debug režiimis)
4. Swagger: http://localhost:5086/swagger

## Kasutajad ja JWT

Algandmetes on kaks testkasutajat:

| Kasutaja | Parool | Roll |
|---|---|---|
| `admin` | `Admin123!` | Admin – kõik admini API-d |
| `kasutaja` | `Kasutaja123!` | tavakasutaja – ainult `api/Public` |

Lisaks on 36 klienti (nt `mari.tamm`) parooliga `Klient123!`.

1. `POST api/Auth/Authenticate` kasutajanime ja parooliga, vastuse `value` on token
2. Edasised päringud päisega `Authorization: Bearer <token>`
3. Päringud on failis `KooliProjekt.WebAPI/KooliProjekt.WebAPI.http` ja Postmani kogus `docs/KooliProjekt.postman_collection.json` (logimine salvestab tokeni muutujasse)

Avalik API (`api/Public`): registreerimine, profiil, parooli muutmine, kategooriad, toodete otsing ja fotod, ostukorv (lisa, muuda kogust, tühjenda), tellimuse vormistamine, tellimuste ajalugu.

Toodete fotod salvestatakse kausta `KooliProjekt.WebAPI/uploads/photos/{toote id}`.
